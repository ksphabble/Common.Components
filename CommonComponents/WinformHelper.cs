using System;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Common.Components
{
    /// <summary>
    /// 提供一些Winform窗体通用的的静态方法
    /// </summary>
    public static class WinformHelper
    {
        #region 系统级别的Message ID
        public const int WmDeviceChange = 0x219;//U盘插入后，OS的底层会自动检测到，然后向应用程序发送“硬件设备状态改变“的消息
        public const int DbtDeviceArrival = 0x8000;  //就是用来表示U盘可用的。一个设备或媒体已被插入一块，现在可用。
        public const int DbtConfigChangeCanceled = 0x0019;  //要求更改当前的配置（或取消停靠码头）已被取消。
        public const int DbtConfigchanged = 0x0018;  //当前的配置发生了变化，由于码头或取消固定。
        public const int DbtCustomEvent = 0x8006; //自定义的事件发生。 的Windows NT 4.0和Windows 95：此值不支持。
        public const int DbtDeviceQueryRemove = 0x8001;  //审批要求删除一个设备或媒体作品。任何应用程序也不能否认这一要求，并取消删除。
        public const int DbtDeviceQueryRemoveFailed = 0x8002;  //请求删除一个设备或媒体片已被取消。
        public const int DbtDeviceRemoveComplete = 0x8004;  //一个设备或媒体片已被删除。
        public const int DbtDeviceRemovePending = 0x8003;  //一个设备或媒体一块即将被删除。不能否认的。
        public const int DbtDeviceTypeSpecific = 0x8005;  //一个设备特定事件发生。
        public const int DbtDevNodesChanged = 0x0007;  //一种设备已被添加到或从系统中删除。
        public const int DbtQueryChangeConfig = 0x0017;  //许可是要求改变目前的配置（码头或取消固定）。
        public const int DbtUserDefined = 0xFFFF;  //此消息的含义是用户定义的
        #endregion

        #region 此静态类的全局变量
        private static string[] g_driveList;

        public static string[] DriveList { get => g_driveList; }
        #endregion

        #region 系统硬件更改通知的处理
        public static void LoadDriveList()
        {
            g_driveList = GetAllDrives();
        }

        /// <summary>
        /// 获取当前系统的所有分区列表
        /// </summary>
        /// <returns></returns>
        public static string[] GetAllDrives()
        {
            var driveInfos = DriveInfo.GetDrives();

            var driveList = from driveInfo in driveInfos
                             select driveInfo.Name;

            return driveList.ToArray();
        }

        /// <summary>
        /// 当监测到系统可移动硬件更改通知时获取并返回可移动硬件的分区列表
        /// </summary>
        /// <param name="m">系统更改通知事件</param>
        /// <param name="OutMsg">返回错误消息</param>
        /// <returns>可移动硬件的分区列表</returns>
        public static string[] GetRemovableDrivesAfterChanged(Message m, out string OutMsg)
        {
            OutMsg = String.Empty;
            try
            {
                if (m.Msg != WmDeviceChange) return null;

                OutMsg = "WinformHelper - Windows Devices Change Detected";
                switch (m.WParam.ToInt32())
                {
                    case WmDeviceChange:
                        break;
                    case DbtDeviceArrival://检测到U盘插入
                    case DbtDeviceRemoveComplete: //检测到U盘拔出
                        var driveInfos = DriveInfo.GetDrives();

                        var flashDisks = from driveInfo in driveInfos
                                         where driveInfo.DriveType == DriveType.Removable
                                         select driveInfo.Name;
                        return flashDisks.ToArray();
                    case DbtConfigChangeCanceled:
                        break;
                    case DbtConfigchanged:
                        break;
                    case DbtCustomEvent:
                        break;
                    case DbtDeviceQueryRemove:
                        break;
                    case DbtDeviceQueryRemoveFailed:
                        break;
                    case DbtDeviceRemovePending:
                        break;
                    case DbtDeviceTypeSpecific:
                        break;
                    case DbtQueryChangeConfig:
                        break;
                    case DbtUserDefined:
                        break;
                }
            }

            catch (Exception ex)
            {
                OutMsg = OutMsg + Environment.NewLine + ex.Message;
            }
            return null;
        }

        /// <summary>
        /// 检查输入的盘符是否存在
        /// </summary>
        /// <param name="DriveLetter">需要检查的盘符</param>
        /// <returns></returns>
        public static bool CheckDriveExists(string DriveLetter)
        {
            var driveInfos = DriveInfo.GetDrives();
            var flashDisks = from driveInfo in driveInfos
                             where driveInfo.Name == DriveLetter
                             select driveInfo.Name;

            return flashDisks.Count() > 0;
        }

        /// <summary>
        /// 检查输入的盘符是否可移动设备
        /// </summary>
        /// <param name="DriveLetter">需要检查的盘符</param>
        public static bool CheckRemovableDrive(string DriveLetter)
        {
            var driveInfos = DriveInfo.GetDrives();
            var flashDisks = from driveInfo in driveInfos
                             where driveInfo.Name == DriveLetter && driveInfo.DriveType == DriveType.Removable
                             select driveInfo.Name;

            return flashDisks.Count() > 0;
        }

        /// <summary>
        /// 当监测到系统可移动硬件更改通知时获取被更改的分区盘符
        /// </summary>
        /// <param name="OriginalDriveList">硬件更改前的分区列表以作比较</param>
        /// <param name="m">系统更改通知事件</param>
        /// <param name="ChangeType">返回更改事件类型，0为添加（插入），1为移除（拔出），当此值为-1的时候获取失败</param>
        /// <returns>被更改的分区盘符</returns>
        public static string GetChangedDriveLetter(Message m, out int ChangeType)
        {
            ChangeType = -1;
            if (m.Msg != WmDeviceChange) return String.Empty;
            if (g_driveList == null) return String.Empty;

            string changedDriveLetter = String.Empty;
            string[] tmpDriveInfos = GetAllDrives();
            int iWParam = m.WParam.ToInt32();

            //当检测到U盘插入
            if (iWParam.Equals(DbtDeviceArrival) || (iWParam.Equals(DbtDevNodesChanged) && tmpDriveInfos.Length > g_driveList.Length))
            {
                string[] arrExcept1 = tmpDriveInfos.Except(g_driveList).ToArray();
                changedDriveLetter = arrExcept1.Length > 0 ? arrExcept1[0] : String.Empty;
                ChangeType = 0;
            }
            //当检测到U盘拔出
            else if (iWParam.Equals(DbtDeviceRemoveComplete) || (iWParam.Equals(DbtDevNodesChanged) && tmpDriveInfos.Length < g_driveList.Length))
            {
                string[] arrExcept2 = g_driveList.Except(tmpDriveInfos).ToArray();
                changedDriveLetter = arrExcept2.Length > 0 ? arrExcept2[0] : String.Empty;
                ChangeType = 1;
            }
            else
            {
                changedDriveLetter = String.Empty;
                ChangeType = -1;
            }

            g_driveList = tmpDriveInfos;

            return changedDriveLetter;
        }
        #endregion
    }
}
