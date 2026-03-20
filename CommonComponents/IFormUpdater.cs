using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static Common.Components.Common_Constants;

namespace Common.Components
{
    public partial class IFormUpdater : Form
    {
        #region 全局变量
        const string c_UpdaterStr = @"_Updater";
        string g_sLogFile;
        string g_sUpdaterDir;
        string g_sProgramTitle;
        string g_sProgramVersion;
        string g_sProgramMainDir;
        string g_sProgramExecuteFileFullName;
        string g_sUpdateURL;
        string g_sNewPackageDownloadURL;
        string g_sNewPackageBody;
        string g_sNewPackageFileName;
        string g_sNewPackageFileFullName;
        string g_sUpdaterBatFileFullName;
        string g_sNewProgramVersion;
        string g_sGithubToken;
        bool g_bDevelopMode;
        ProgramUpdateSource g_pProgramUpdateSource;
        private bool g_bUpdateDone;
        public bool UpdateDone { get => g_bUpdateDone; }
        #endregion

        #region 窗体事件
        public IFormUpdater()
        {
            InitializeComponent();

            g_sProgramTitle = String.Empty;
        }

        public IFormUpdater(string sProgramTitle, string sProgramVersion, string sUpdateURL, ProgramUpdateSource pProgramUpdateSource, bool bDevelopMode = false)
        {
            InitializeComponent();

            g_sProgramTitle = sProgramTitle;
            g_sProgramVersion = sProgramVersion;
            g_sUpdateURL = sUpdateURL;
            g_pProgramUpdateSource = pProgramUpdateSource;
            g_sProgramMainDir = Application.StartupPath;
            g_sUpdaterDir = Path.Combine(g_sProgramMainDir, @"Updater");
            g_sLogFile = Path.Combine(g_sUpdaterDir, sProgramTitle + c_UpdaterStr + ".log");
            g_sUpdaterBatFileFullName = Path.Combine(g_sUpdaterDir, sProgramTitle + c_UpdaterStr + ".bat");
            g_sProgramExecuteFileFullName = Application.ExecutablePath;
            g_bDevelopMode = bDevelopMode;
        }

        private void IFormUpdater_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(g_sProgramTitle))
            {
                this.Close();
            }
            else
            {
                txtMainPgmName.Text = g_sProgramTitle;
                txtMainPgmVer.Text = g_sProgramVersion;
                txtUpdateSource.Text = GetUpdateSourceStr();
                txtUpdateURL.Text = g_sUpdateURL;
                g_bUpdateDone = false;

                DevelopModeControl();
            }
        }

        private void IFormUpdater_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }
        #endregion

        #region 按钮事件
        /// <summary>
        /// 检查更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCheckUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateURL()) return;

            g_sUpdateURL = txtUpdateURL.Text;
            string str_ErrorMessage = String.Empty;
            CheckNewVersion(out str_ErrorMessage);
        }

        /// <summary>
        /// 开始更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStartUpdate_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(g_sNewPackageDownloadURL)) return;
            LogToolMessage("正在升级程序，请稍候……");

            string str_ErrorMessage = String.Empty;
            g_bUpdateDone = UpgradeProgram(out str_ErrorMessage);
            LogToolMessage(str_ErrorMessage);
            if (g_bUpdateDone)
            {
                if (RunUpdateBat())
                {
                    Environment.Exit(0);
                }
            }
        }

        /// <summary>
        /// 测试按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTest_Click(object sender, EventArgs e)
        {
            string str_NewVersionDir = Path.Combine(g_sUpdaterDir, g_sProgramTitle);
            g_sNewPackageFileName = g_sNewPackageDownloadURL.Substring(g_sNewPackageDownloadURL.LastIndexOf('/') + 1);
            g_sNewPackageFileFullName = Path.Combine(g_sUpdaterDir, g_sNewPackageFileName);
            if (File.Exists(g_sNewPackageFileFullName))
            {
                if (FileHelper.UnzipFile(g_sNewPackageFileFullName, g_sUpdaterDir))
                {
                    LogToolMessage("解压升级包成功！");
                    FileInfo[] files = FileHelper.GetNewFileList(str_NewVersionDir, g_sProgramMainDir);
                    if (files.Length > 0)
                    {
                        CreateBatForUpdate(files, str_NewVersionDir, g_sProgramMainDir, g_sProgramExecuteFileFullName);
                        if (RunUpdateBat())
                        {
                            Application.Exit();
                        }
                    }
                    //删除所有临时文件
                    //Directory.Delete(str_NewVersionDir, true);
                    //Directory.Delete(g_sUpdaterDir, true);
                    File.Delete(g_sNewPackageFileFullName);
                    File.Delete(g_sLogFile);
                }
                else
                {
                    LogToolMessage("解压升级包失败！");
                }
            }
        }

        /// <summary>
        /// 清空日志
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtToolLog.Clear();
        }

        /// <summary>
        /// 访问程序发布页面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpenReleasePage_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(@"https://github.com/ksphabble/FileSynchronizer/releases");
        }
        #endregion

        #region 公有方法
        public bool CheckNewVersion(out string str_ErrorMessage)
        {
            string str_AddErrorMessage = @"获取升级信息";
            str_ErrorMessage = str_AddErrorMessage + Environment.NewLine;
            LogToolMessage(str_AddErrorMessage);
            InitUpdaterDir();

            bool bUpdateInforSuccessful = NetHelper.DownloadFile(g_sUpdateURL, g_sLogFile, DownloadMethod.DOWNLOADHTTP, String.Empty, g_sGithubToken).GetAwaiter().GetResult();
            if (bUpdateInforSuccessful)
            {
                string str_JSON = FileHelper.ReadStringFromFile(g_sLogFile);
                bool bIsNewVersionHigher = IsNewVersionHigher(g_sProgramVersion, NetHelper.GetTagValueFromJSON(str_JSON, GithubJSONTags.JSON_TAG_NAME), out g_sNewProgramVersion);
                g_sNewPackageDownloadURL = NetHelper.GetTagValueFromJSON(str_JSON, GithubJSONTags.JSON_DOWNLOAD_URL, g_sProgramTitle, g_sNewProgramVersion);
                g_sNewPackageBody = NetHelper.GetTagValueFromJSON(str_JSON, GithubJSONTags.JSON_BODY);
                txtNewPgmVer.Text = g_sNewProgramVersion;
                DisplayChangeLog(g_sNewPackageBody);
                label6.Visible = bIsNewVersionHigher;
                btnStartUpdate.Enabled = bIsNewVersionHigher;

                str_AddErrorMessage = @"获取升级信息成功" + (!bIsNewVersionHigher ? @"，没有可用更新" : "！");
                str_ErrorMessage += str_AddErrorMessage;
                LogToolMessage(str_AddErrorMessage);
                return bIsNewVersionHigher;
            }
            else
            {
                str_AddErrorMessage = @"获取升级信息失败，请稍后重试！";
                str_ErrorMessage += str_AddErrorMessage;
                LogToolMessage(str_AddErrorMessage);
                return false;
            }
        }

        public bool UpgradeProgram(out string str_ErrorMessage)
        {
            str_ErrorMessage = String.Empty;

            string str_NewVersionDir = Path.Combine(g_sUpdaterDir, g_sProgramTitle);
            g_sNewPackageFileName = g_sNewPackageDownloadURL.Substring(g_sNewPackageDownloadURL.LastIndexOf('/') + 1);
            g_sNewPackageFileFullName = Path.Combine(g_sUpdaterDir, g_sNewPackageFileName);
            bool bDownloadNewPackage = NetHelper.DownloadFile(g_sNewPackageDownloadURL, g_sNewPackageFileFullName, DownloadMethod.DOWNLOADAPI).GetAwaiter().GetResult();

            if (bDownloadNewPackage && File.Exists(g_sNewPackageFileFullName))
            {
                str_ErrorMessage += "下载升级包成功！" + Environment.NewLine;

                if (Directory.Exists(str_NewVersionDir))
                {
                    Directory.Delete(str_NewVersionDir, true);
                }

                if (FileHelper.UnzipFile(g_sNewPackageFileFullName, g_sUpdaterDir))
                {
                    str_ErrorMessage += "解压升级包成功！" + Environment.NewLine;

                    FileInfo[] files = FileHelper.GetNewFileList(str_NewVersionDir, g_sProgramMainDir);
                    if (files.Length > 0)
                    {
                        CreateBatForUpdate(files, str_NewVersionDir, g_sProgramMainDir, g_sProgramExecuteFileFullName);
                        str_ErrorMessage += "批处理已生成！";
                        return true;
                    }
                    else
                    {
                        str_ErrorMessage += "程序文件没有变化，请联系开发人员！";

                        if (!g_bDevelopMode)
                        {
                            //删除所有临时文件
                            Directory.Delete(str_NewVersionDir, true);
                            File.Delete(g_sNewPackageFileFullName);
                            File.Delete(g_sLogFile);
                        }
                        return false;
                    }
                }
                else
                {
                    str_ErrorMessage += "解压升级包失败！";
                    return false;
                }
            }
            else
            {
                str_ErrorMessage += "下载升级包失败，请稍后重试！";
                return false;
            }
        }

        public bool RunUpdateBat()
        {
            if (!File.Exists(g_sUpdaterBatFileFullName))
            {
                return false;
            }

            // 创建一个新的进程
            Process process = new Process();

            // 设置进程启动信息
            process.StartInfo.FileName = g_sUpdaterBatFileFullName;
            process.StartInfo.WorkingDirectory = g_sUpdaterDir;
            process.StartInfo.UseShellExecute = false; // 使用操作系统外壳程序启动进程

            try
            {
                // 启动进程
                process.Start();
                return true;
            }
            catch (Exception ex)
            {
                LogToolMessage(ex.Message);
                return false;
            }
        }

        public void SetDevelopMode(bool bDevelopMode)
        { 
            g_bDevelopMode = bDevelopMode;
            DevelopModeControl();
        }

        public void SetMainPgmVer(string sProgramVersion)
        { 
            g_sProgramVersion = sProgramVersion;
            txtMainPgmVer.Text = g_sProgramVersion;
        }

        public void SetGithubToken(string strToken)
        {
            g_sGithubToken = strToken;
        }
        #endregion

        #region 私有方法
        private bool ValidateURL()
        {
            if (String.IsNullOrEmpty(txtUpdateURL.Text)) return false;

            string str_UpdateURLLower = txtUpdateURL.Text.ToLower();
            if (g_pProgramUpdateSource == ProgramUpdateSource.URL)
            {
                return true;
            }
            else if (g_pProgramUpdateSource == ProgramUpdateSource.GITHUB)
            {
                if (!(str_UpdateURLLower.StartsWith(@"https://api.github.com/repos/") && str_UpdateURLLower.EndsWith(@"/releases/latest")))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }

        private void InitUpdaterDir()
        {
            if (String.IsNullOrEmpty(g_sUpdaterDir)) return;

            if (!Directory.Exists(g_sUpdaterDir))
            {
                Directory.CreateDirectory(g_sUpdaterDir);
            }
        }

        private string GetUpdateSourceStr()
        {
            string str_OutStr = String.Empty;
            switch (g_pProgramUpdateSource)
            {
                case ProgramUpdateSource.URL: str_OutStr = @"URL"; break;
                case ProgramUpdateSource.GITHUB: str_OutStr = @"Github"; break;
                default: break;
            }
            return str_OutStr;
        }

        private bool IsNewVersionHigher(string str_CurrentVersion, string str_NewVersion, out string OutNewVersion)
        {
            OutNewVersion = String.Empty;
            if (str_NewVersion.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                OutNewVersion = str_NewVersion.Substring(1);
            }
            else
            {
                OutNewVersion = str_NewVersion;
            }

            try
            {
                string str_CurrVerWODot = str_CurrentVersion.Replace(".", "");
                int int_CurrentVerWODot = Int32.Parse(str_CurrVerWODot);
                string str_NewVerWODot = OutNewVersion.Replace(".", "");
                int int_NewVerWODot = Int32.Parse(str_NewVerWODot);

                return int_NewVerWODot > int_CurrentVerWODot;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void DisplayChangeLog(string str_LogString)
        {
            txtChangeLog.Clear();
            string str_TempStr = str_LogString.Replace(@"\r\n", Environment.NewLine).Replace(@"\t", "");
            txtChangeLog.AppendText(str_TempStr);
        }

        private void LogToolMessage(string LogMessage)
        {
            txtToolLog.AppendText(LogMessage + Environment.NewLine);
            txtToolLog.ScrollToCaret();
        }

        private void CreateBatForUpdate(FileInfo[] arr_FileList, string str_NewFileDirectory, string str_OldFileDirectory, string str_ExecutablePath)
        {
            if (File.Exists(g_sUpdaterBatFileFullName))
            {
                File.Delete(g_sUpdaterBatFileFullName);
            }

            FileStream fs_NewLogFile = new FileStream(g_sUpdaterBatFileFullName, FileMode.Create, FileAccess.Write);
            fs_NewLogFile.Close();
            fs_NewLogFile.Dispose();

            StreamWriter wr = new StreamWriter(g_sUpdaterBatFileFullName, true, Encoding.Default);
            try
            {
                wr.WriteLine(@"@chcp 65001");
                wr.WriteLine(@"@echo off");
                wr.WriteLine(@"echo 正在升级" + g_sProgramTitle + @"至" + g_sNewProgramVersion + @"，请稍候");
                wr.WriteLine(@"echo --------------------------------------------------------------");
                wr.WriteLine(@"timeout /t 5 /nobreak");
                for (int i = 0; i < arr_FileList.Length; i++)
                {
                    string str_NewFileName = arr_FileList[i].Name;
                    string str_NewFileFullName = arr_FileList[i].FullName;
                    string str_OldFileFullName = str_NewFileFullName.Replace(str_NewFileDirectory, str_OldFileDirectory);
                    //string str_OldFilePath = Path.GetDirectoryName(str_OldFileFullName);
                    //if (!Directory.Exists(str_OldFilePath))
                    //{
                    //    wr.WriteLine(@"echo 正在创建目录" + str_OldFilePath);
                    //    wr.WriteLine(@"md """ + str_OldFilePath + @"""");
                    //}
                    wr.WriteLine(@"echo 正在复制新文件" + str_NewFileName);
                    wr.WriteLine(@"echo F|xcopy /Y """ + str_NewFileFullName + @""" """ + str_OldFileFullName + @"""");
                }
                wr.WriteLine(@"echo 升级完成，正在清理临时文件，程序将在5秒后自动重新启动，请稍候");
                if (!g_bDevelopMode)
                {
                    wr.WriteLine(@"rd /s/q """ + str_NewFileDirectory + @"""");
                    wr.WriteLine(@"del /f/q """ + g_sNewPackageFileFullName + @""" """ + g_sLogFile + @"""");
                }
                wr.WriteLine(@"timeout /t 5 /nobreak");
                wr.WriteLine(@"start """" """ + str_ExecutablePath + @"""");
                //wr.WriteLine(@"pause");
                wr.WriteLine(@"del %0");
                wr.WriteLine(@"exit");
            }
            catch (Exception ex)
            {
                LogToolMessage(ex.Message);
            }
            finally
            {
                wr.Close();
            }
        }

        private void DevelopModeControl()
        {
            btnTest.Visible = g_bDevelopMode;
            txtUpdateURL.ReadOnly = !g_bDevelopMode;
        }
        #endregion
    }
}
