using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Common.Components
{
    /// <summary>
    /// 提供文件和目录相关的静态方法
    /// </summary>
    public static class FileHelper
    {
        #region API Copy
        private const int FO_COPY = 0x0002;
        private const int FOF_ALLOWUNDO = 0x00044;
        //显示进度条  0x00044  不显示一个进度对话框 0x0100 显示进度对话框单不显示进度条  0x0002显示进度条和对话框  
        private const int FOF_SILENT = 0x0002;//0x0100;  
        //  
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 0)]
        public struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            [MarshalAs(UnmanagedType.U4)]
            public int wFunc;
            public string pFrom;
            public string pTo;
            public short fFlags;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }
        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        static extern int SHFileOperation(ref SHFILEOPSTRUCT FileOp);
        public static bool DoCopy(string strSource, string strTarget)
        {
            SHFILEOPSTRUCT fileop = new SHFILEOPSTRUCT();
            fileop.wFunc = FO_COPY;
            fileop.pFrom = strSource;
            fileop.lpszProgressTitle = "复制大文件";
            fileop.pTo = strTarget;
            //fileop.fFlags = FOF_ALLOWUNDO;  
            fileop.fFlags = FOF_SILENT;
            return SHFileOperation(ref fileop) == 0;
        }
        public const string c_ExtMaxDirLengthPrefix_Str = @"\\?\";
        public const string c_TempUpdFileExt_Str = @".tmp";
        const string c_VideoExtensions = @".mp4|.avi|.mkv|.iso|.mpg|.mpeg|.wmv|.ts|.m2ts";
        const string FileSizeFormat = @"0.00";
        #endregion

        #region Normal Copy
        /// <summary>
        /// 复制或者移动一个目录，如果目标目录不存在则自动创建，如果目标目录下有源目录中的同名文件，将会被覆盖或被重命名为原文件名+"_"+序号（序号从2开始）
        /// </summary>
        /// <param name="sFromPath">源目录绝对路径</param>
        /// <param name="sToPath">目标目录绝对路径</param>
        /// <param name="bDeleteSrc">在动作结束后是否删除源目录，此项如果是True则视为移动目录</param>
        /// <param name="bOverride">如果目标目录下有源目录中的同名文件，是否覆盖，若不覆盖，则被重命名为原文件名+"_"+序号（序号从2开始）</param>
        public static void xCopyDirectory(string sFromPath, string sToPath, bool bDeleteSrc = true, bool bOverride = false)
        {
            if (sFromPath.Equals(sToPath)) return;
            if (!Directory.Exists(sFromPath)) return;

            string _fromDrive = Path.GetPathRoot(sFromPath);
            string _toDrive = Path.GetPathRoot(sToPath);
            string _parentPath = Directory.GetParent(sToPath).FullName;

            try
            {
                //在动作结束后是否删除源目录，此项如果是True则视为移动目录
                if (bDeleteSrc)
                {
                    if (Directory.Exists(sToPath))
                    {
                        Directory.Delete(sToPath, true);
                    }
                    if (!Directory.Exists(_parentPath))
                    {
                        Directory.CreateDirectory(_parentPath);
                    }
                    Directory.Move(sFromPath, sToPath);
                    return;
                }
                //在动作结束后不删除源目录，视为复制目录，遍历所有文件复制过去
                else
                {
                    if (!Directory.Exists(sToPath))
                    {
                        Directory.CreateDirectory(sToPath);
                    }

                    //创建数组保存源文件夹下的文件名
                    string[] strFiles = Directory.GetFiles(sFromPath);

                    //并行同时拷贝文件
                    Parallel.ForEach(strFiles, new ParallelOptions { MaxDegreeOfParallelism = strFiles.Length }, (item) =>
                    {
                        var task = Task.Factory.StartNew(() =>
                        {
                            string str_NewFileName = Path.Combine(sToPath, new FileInfo(item).Name);
                            xCopyFile(item, str_NewFileName, bDeleteSrc, bOverride);
                        });
                    });

                    //循环拷贝文件
                    //for (int i = 0; i < strFiles.Length; i++)
                    //{
                    //    string str_NewFileName = Path.Combine(sToPath, new FileInfo(strFiles[i]).Name);
                    //    xCopyFile(strFiles[i], str_NewFileName, bDeleteSrc, bOverride);
                    //}
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        /// <summary>
        /// 复制或者移动一个文件，如果目标目录不存在则自动创建，如果目标文件已存在，将会被覆盖或被重命名为原文件名+"_"+序号（序号从2开始）
        /// </summary>
        /// <param name="sFromPath">源文件绝对路径</param>
        /// <param name="sToPath">目标文件绝对路径</param>
        /// <param name="bDeleteSrc">在动作结束后是否删除源文件，此项如果是True则视为移动文件</param>
        /// <param name="bOverride">如果目标文件已存在，是否覆盖，若不覆盖，则被重命名为原文件名+"_"+序号（序号从2开始）</param>
        /// <returns>返回动作是否成功完成</returns>
        public static bool xCopyFile(string sFromPath, string sToPath, bool bDeleteSrc = true, bool bOverride = false)
        {
            if (!File.Exists(sFromPath)) return false;
            if (sFromPath.Equals(sToPath)) return false;

            try
            {
                string str_ToPathDir = Path.GetDirectoryName(sToPath);
                //如果目标目录不存在则先创建
                if (!Directory.Exists(str_ToPathDir))
                {
                    Directory.CreateDirectory(str_ToPathDir);
                }

                int i_Idx = 1;
                while (File.Exists(sToPath) && !bOverride)
                {
                    i_Idx++;
                    string s_FileName = Path.GetFileNameWithoutExtension(sToPath);
                    string s_FileExt = Path.GetExtension(sToPath);
                    sToPath = Path.Combine(str_ToPathDir, s_FileName + "_" + i_Idx.ToString() + s_FileExt);
                }
                //在目标文件的所在目录定义一个带有“.tmp”后缀的临时文件以免直接覆盖过程发生的问题
                string str_ToFileNameTemp = sToPath + c_TempUpdFileExt_Str;

                //这样做的目的是提高效率，这样当需要删除源文件和覆盖的时候可以减少操作时间
                if (bDeleteSrc)
                {
                    //先将源文件移动至目标文件夹内的临时文件
                    File.Move(sFromPath, str_ToFileNameTemp);
                }
                else
                {
                    //先将源文件复制至目标文件夹内的临时文件
                    File.Copy(sFromPath, str_ToFileNameTemp, true);
                }

                //如果需要覆盖，则先删除目标文件
                if (bOverride && File.Exists(sToPath))
                {
                    File.Delete(sToPath);
                }
                //最后将目标文件夹内的临时文件移动至目标文件
                File.Move(str_ToFileNameTemp, sToPath);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 复制或者移动一个文件并输出进度至输入的进度条，如果目标目录不存在则自动创建，如果目标文件已存在，将会被覆盖或被重命名为原文件名+"_"+序号（序号从2开始）
        /// </summary>
        /// <param name="progressBar">输入的进度条</param>
        /// <param name="fromFile">源文件绝对路径</param>
        /// <param name="toFile">目标文件绝对路径</param>
        /// <param name="isDeleteSrc">在动作结束后是否删除源文件</param>
        /// <param name="isOverride">如果目标文件已存在，是否覆盖，若不覆盖，则被重命名为原文件名+"_"+序号（序号从2开始）</param>
        /// <returns>返回动作是否成功完成</returns>
        public static bool xCopyFileWithProgress(ProgressBar progressBar, string fromFile, string toFile, bool isDeleteSrc = true, bool isOverride = false)
        {
            if (!File.Exists(fromFile)) return false;
            if (fromFile.Equals(toFile)) return false;

            try
            {
                string str_ToPath = Path.GetDirectoryName(toFile);
                //如果目标目录不存在则先创建
                if (!Directory.Exists(str_ToPath))
                {
                    Directory.CreateDirectory(str_ToPath);
                }

                int i_Idx = 1;
                while (File.Exists(toFile) && !isOverride)
                {
                    i_Idx++;
                    string s_FileName = Path.GetFileNameWithoutExtension(toFile);
                    string s_FileExt = Path.GetExtension(toFile);
                    toFile = Path.Combine(str_ToPath, s_FileName + "_" + i_Idx.ToString() + s_FileExt);
                }
                //在目标文件的所在目录定义一个带有“.tmp”后缀的临时文件以免直接覆盖过程发生的问题
                string str_ToFileNameTemp = toFile + c_TempUpdFileExt_Str;

                if (File.Exists(str_ToFileNameTemp))
                {
                    File.Delete(str_ToFileNameTemp);
                }

                //先将源文件复制至目标文件夹内的临时文件
                using (FileStream sourceStream = new FileStream(fromFile, FileMode.Open, FileAccess.Read))
                using (FileStream destinationStream = new FileStream(str_ToFileNameTemp, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[(Math.Max(sourceStream.Length / 50, 1024))];
                    int bytesRead;
                    long totalBytesRead = 0;
                    progressBar.Invoke(new Action(() => progressBar.Minimum = 0));
                    progressBar.Invoke(new Action(() => progressBar.Maximum = (int)sourceStream.Length));
                    progressBar.Invoke(new Action(() => progressBar.Value = 0));

                    while ((bytesRead = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        destinationStream.Write(buffer, 0, bytesRead);
                        totalBytesRead += bytesRead;
                        progressBar.Invoke(new Action(() => progressBar.Value = (int)totalBytesRead));
                    }
                    progressBar.Invoke(new Action(() => progressBar.Value = 0));
                }

                File.SetAttributes(str_ToFileNameTemp, File.GetAttributes(fromFile));
                File.SetCreationTime(str_ToFileNameTemp, File.GetCreationTime(fromFile));
                File.SetLastAccessTime(str_ToFileNameTemp, File.GetLastAccessTime(fromFile));
                File.SetLastWriteTime(str_ToFileNameTemp, File.GetLastWriteTime(fromFile));

                if (isDeleteSrc)
                {
                    //如果在动作结束后需要删除源文件则将源文件删除
                    File.Delete(fromFile);
                }

                //如果需要覆盖，则先删除目标文件
                if (isOverride && File.Exists(toFile))
                {
                    File.Delete(toFile);
                }
                //最后将目标文件夹内的临时文件移动至目标文件
                File.Move(str_ToFileNameTemp, toFile);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 删除一个文件或文件夹
        /// </summary>
        /// <param name="sFullPath">文件或文件夹的绝对路径</param>
        /// <param name="bRecursive">是否删除文件夹下面的所有子文件夹和文件（仅针对文件夹）</param>
        public static void xDelete(string sFullPath, bool bRecursive = true)
        {
            //路径类型，0是文件夹，1是文件
            int i_Type = PathIsDirOrFile(sFullPath);

            string str_fullPathLong = GetLongPathIfLocal(sFullPath, true);

            if (i_Type == 0)
            {
                if (Directory.Exists(str_fullPathLong))
                {
                    Directory.Delete(str_fullPathLong, bRecursive);
                }
            }
            else if (i_Type == 1)
            {
                if (File.Exists(str_fullPathLong))
                {
                    File.Delete(str_fullPathLong);
                }
            }
        }
        #endregion

        #region Media Methods
        /// <summary>
        /// 使用指定的播放器播放多媒体文件
        /// </summary>
        /// <param name="playerPathName">播放器可执行文件的绝对路径</param>
        /// <param name="videoFileFullName">多媒体文件的绝对路径</param>
        public static void PlayVideo(string playerPathName, string videoFileFullName)
        {
            Process process = new Process();
            process.StartInfo.FileName = playerPathName; //"PotPlayerMini.exe";
            process.StartInfo.WorkingDirectory = playerPathName;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.Arguments = videoFileFullName;
            process.Start();
        }

        /// <summary>
        /// 打开一个图片文件，默认先使用系统自带方法，失败的时候再使用系统默认的图片查看器打开图片，再失败就使用文件浏览器选中该文件
        /// </summary>
        /// <param name="imageFileFullName">图片文件的绝对路径</param>
        public static void OpenImage(string imageFileFullName)
        {
            try
            {
                Process.Start(imageFileFullName);
            }
            catch (Exception)
            {
                try
                {
                    string arg =
                        string.Format(
                            "\"{0}\\Windows Photo Viewer\\PhotoViewer.dll\", ImageView_Fullscreen  {1} ",
                            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
                            , imageFileFullName);
                    var dllExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                        "rundll32.exe");
                    System.Diagnostics.Process.Start(dllExe, arg);
                }
                catch (Exception)
                {
                    //打开文件夹并选中文件
                    var argment = string.Format(@"/select,""{0}""", imageFileFullName);
                    System.Diagnostics.Process.Start("Explorer", argment);
                }
            }
        }

        /// <summary>
        /// 使用一个过滤字符串检查一个文件是否为多媒体文件
        /// </summary>
        /// <param name="fileInfo">文件的FileInfo对象</param>
        /// <param name="filterKeywords">过滤字符串，如果需要多个过滤字符串，则使用'/'号分割</param>
        /// <returns>如果文件是一个多媒体文件并且带有过滤字符串中所含信息时返回true，否则返回false</returns>
        public static bool CheckFileIsVideo(FileInfo fileInfo, string filterKeywords = "")
        {
            if (!fileInfo.Exists) return false;

            string str_FileName = fileInfo.Name;
            string str_FileExt = fileInfo.Extension.ToLower();
            if (c_VideoExtensions.Contains(str_FileExt))
            {
                if (!string.IsNullOrEmpty(filterKeywords))
                {
                    string[] arr_Keywords = filterKeywords.Split('/');
                    bool bl_KeywordHit = false;
                    for (int i = 0; i < arr_Keywords.Length; i++)
                    {
                        if (str_FileName.Contains(arr_Keywords[i]))
                        {
                            bl_KeywordHit = true;
                            break;
                        }
                    }
                    return bl_KeywordHit;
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
        #endregion

        #region File & Dir methods
        [DllImport("kernel32.dll")]
        public static extern IntPtr _lopen(string lpPathName, int iReadWrite);

        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr hObject);

        public const int OF_READWRITE = 2;
        public const int OF_SHARE_DENY_NONE = 0x40;
        public static readonly IntPtr HFILE_ERROR = new IntPtr(-1);

        /// <summary>
        /// 检查一个目录是否为下载完成状态（通过检查里面的文件是否带有特定的后缀名或者是否被占用）
        /// </summary>
        /// <param name="str_DirectoryPath">目录的绝对路径</param>
        /// <returns>目录状态正常则返回true，否则返回false</returns>
        public static bool CheckDownloadComplated(string str_DirectoryPath)
        {
            DirectoryInfo directory = new DirectoryInfo(str_DirectoryPath);
            int _btCount = 0;
            foreach (FileInfo _item in directory.GetFiles("*", SearchOption.AllDirectories))
            {
                string str_iExt = _item.Extension.ToLower();
                if (str_iExt.Contains("td") || str_iExt.Contains("!ut") || str_iExt.Contains("xltd") ||
                    str_iExt.Contains("dat") || str_iExt.Contains("bc!"))
                {
                    _btCount++;
                    break;
                }
                else
                {
                    try
                    {
                        string _parentFolder = _item.FullName + "_bk";
                        string _currentFolder = _item.FullName;
                        _item.MoveTo(_parentFolder);
                        _item.MoveTo(_currentFolder);
                    }
                    catch (Exception)
                    {
                        _btCount++;
                        break;
                    }
                }
            }
            return _btCount == 0;
        }

        /// <summary>
        /// 根据可以计算的最大单位计算一个文件的大小并返回对应字符串
        /// </summary>
        /// <param name="str_FilePath">文件绝对路径</param>
        /// <returns>文件大小的字符串</returns>
        public static string CalcFileSizeStr(string str_FilePath)
        {
            if (!File.Exists(str_FilePath))
            {
                return FileSizeFormat + "B";
            }
            else
            {
                double lng_FileSize = new FileInfo(str_FilePath).Length;
                int int_KLevel = 0;
                while (lng_FileSize > 1024)
                {
                    lng_FileSize = Math.Round(lng_FileSize / 1024, 2);
                    int_KLevel++;
                }
                return lng_FileSize.ToString(FileSizeFormat) + CheckStorageUnit(int_KLevel);
            }
        }

        /// <summary>
        /// 根据可以计算的最大单位计算一个目录的大小并返回对应字符串
        /// </summary>
        /// <param name="str_DirectoryPath">目录绝对路径</param>
        /// <returns>目录大小的字符串</returns>
        public static string CalcDirSizeStr(string str_DirectoryPath)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(str_DirectoryPath);
            double lng_DirSpace = 0;
            if (!directoryInfo.Exists)
            {
                return FileSizeFormat + "B";
            }
            else
            {
                foreach (var item in directoryInfo.GetFiles("*", SearchOption.AllDirectories))
                {
                    lng_DirSpace += item.Length;
                }
                int int_KLevel = 0;
                while (lng_DirSpace > 1024)
                {
                    lng_DirSpace = Math.Round(lng_DirSpace / 1024, 2);
                    int_KLevel++;
                }

                return lng_DirSpace.ToString(FileSizeFormat) + CheckStorageUnit(int_KLevel);
            }
        }

        private static string CheckStorageUnit(int int_UnitLevel)
        {
            string str_ReturnStr = string.Empty;
            switch (int_UnitLevel)
            {
                case 0: str_ReturnStr = "B"; break;
                case 1: str_ReturnStr = "KB"; break;
                case 2: str_ReturnStr = "MB"; break;
                case 3: str_ReturnStr = "GB"; break;
                case 4: str_ReturnStr = "TB"; break;
                case 5: str_ReturnStr = "PB"; break;
                case 6: str_ReturnStr = "EB"; break;
                case 7: str_ReturnStr = "ZB"; break;
                case 8: str_ReturnStr = "YB"; break;
                default: break;
            }
            return str_ReturnStr;
        }

        /// <summary>
        /// 检查文件是否被占用
        /// </summary>
        /// <param name="str_FileName">文件绝对路径</param>
        /// <returns></returns>
        public static bool IsFileOpen(string str_FileName)
        {
            if (!File.Exists(str_FileName))
            {
                return false;
            }

            IntPtr vHandle = _lopen(str_FileName, OF_READWRITE | OF_SHARE_DENY_NONE);
            if (vHandle == HFILE_ERROR)
            {
                return true;
            }
            else
            {
                CloseHandle(vHandle);
                return false;
            }
        }

        /// <summary>
        /// 检查文件是否被占用(FileStream方法)
        /// </summary>
        /// <param name="str_FileName">文件绝对路径</param>
        /// <returns></returns>
        public static bool IsFileOpenFS(string str_FileName)
        {
            bool inUse = true;

            if (!File.Exists(str_FileName))
            {
                return false;
            }

            FileStream fs = null;
            try
            {
                fs = new FileStream(str_FileName, FileMode.Open, FileAccess.Read, FileShare.None);
                inUse = false;
            }
            catch
            {
            }
            finally
            {
                if (fs != null)
                    fs.Close();
            }
            return inUse;//true表示正在使用,false没有使用
        }

        /// <summary>
        /// 从文件中读取字符串
        /// </summary>
        /// <param name="str_FileName">文件的完整路径</param>
        /// <returns></returns>
        public static string ReadStringFromFile(string str_FileName)
        {
            if (String.IsNullOrEmpty(str_FileName)) return String.Empty;
            if (!File.Exists(str_FileName)) return String.Empty;

            // 使用StreamReader逐行读取
            StreamReader sr = File.OpenText(str_FileName);
            string nextLine = sr.ReadToEnd();
            sr.Close();
            return nextLine;
        }

        /// <summary>
        /// 对比新旧两个目录中的所有文件并获取一个需要升级的文件列表
        /// </summary>
        /// <param name="str_NewFileDirectory">新目录的完整路径，此方法将以这个目录为基准</param>
        /// <param name="str_OldFileDirectory">旧目录的完整路径</param>
        /// <returns></returns>
        public static FileInfo[] GetNewFileList(string str_NewFileDirectory, string str_OldFileDirectory)
        {
            //新旧两个目录任意一个不存在，无效，返回一个null数组
            if (!Directory.Exists(str_NewFileDirectory) || !Directory.Exists(str_OldFileDirectory))
            {
                return null;
            }

            DirectoryInfo NewDir = new DirectoryInfo(str_NewFileDirectory);
            FileInfo[] filesInNewDir = NewDir.GetFiles("*", SearchOption.AllDirectories);
            List<FileInfo> files = new List<FileInfo>();
            string str_ErrorMsg = String.Empty;

            foreach (FileInfo item in filesInNewDir)
            {
                string str_NewFileFullName = item.FullName;
                string str_OldFileFullName = str_NewFileFullName.Replace(str_NewFileDirectory, str_OldFileDirectory);

                if (!File.Exists(str_OldFileFullName))
                {
                    files.Add(item);
                }
                else
                {
                    string str_NewFileMD5 = CommonFunctions.MD5Encrypt(str_NewFileFullName, out str_ErrorMsg);
                    string str_OldFileMD5 = CommonFunctions.MD5Encrypt(str_OldFileFullName, out str_ErrorMsg);
                    DateTime dt_NewFileUpdateTime = item.LastWriteTime;
                    DateTime dt_OldFileUpdateTime = new FileInfo(str_OldFileFullName).LastWriteTime;

                    //if (!str_NewFileMD5.Equals(str_OldFileMD5))
                    if (!str_NewFileMD5.Equals(str_OldFileMD5) && dt_NewFileUpdateTime > dt_OldFileUpdateTime)
                    {
                        files.Add(item);
                    }
                }
            }

            return files.ToArray();
        }

        /// <summary>
        /// 检查输入路径是否过长，如果是并且是本地路径，则添加"\\?\"以提供超长路径支持
        /// </summary>
        /// <param name="str_FullPathName">输入路径</param>
        /// <returns>输出路径</returns>
        public static string GetLongPathIfLocal(string str_FullPathName, bool bl_IgnoreNetPath)
        {
            bool IsFileInLocal = NetHelper.IsLocalPath(str_FullPathName);
            if ((IsFileInLocal || bl_IgnoreNetPath) && str_FullPathName.Length > 260)
            {
                string sLongPath = str_FullPathName.StartsWith(c_ExtMaxDirLengthPrefix_Str) ? str_FullPathName : c_ExtMaxDirLengthPrefix_Str + str_FullPathName;
                return sLongPath;
            }
            else
            {
                return str_FullPathName;
            }
        }

        /// <summary>
        /// 返回一个路径的对象是文件夹还是文件
        /// </summary>
        /// <param name="str_FullPathName">对象的绝对路径</param>
        /// <returns>0是文件夹，1是文件，-1表示对象实体不存在</returns>
        public static int PathIsDirOrFile(string str_FullPathName)
        {
            if (Directory.Exists(str_FullPathName))
            {
                return 0;
            }
            else if (File.Exists(str_FullPathName))
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// 根据一个路径是文件夹还是文件返回对应的对象
        /// </summary>
        /// <param name="str_FullPathName">绝对路径</param>
        /// <returns>如果对象是文件夹则返回一个DirectoryInfo，如果对象是文件则返回一个FileInfo</returns>
        public static object ObjFromFullPath(string str_FullPathName, out int int_Type)
        {
            int_Type = PathIsDirOrFile(str_FullPathName);
            switch (int_Type)
            {
                case 0: return new DirectoryInfo(str_FullPathName);
                case 1: return new FileInfo(str_FullPathName);
                default: return null;
            }
        }

        /// <summary>
        /// 返回两个完整路径的文件对象是否为相同的文件
        /// </summary>
        /// <param name="str_FullPathName1">文件1的完整路径</param>
        /// <param name="str_FullPathName2">文件2的完整路径</param>
        /// <returns></returns>
        public static bool CheckTwoFilesSame(string str_FullPathName1, string str_FullPathName2)
        {
            if (!File.Exists(str_FullPathName1) || !File.Exists(str_FullPathName2)) return false;

            FileInfo fileInfo1 = new FileInfo(str_FullPathName1);
            FileInfo fileInfo2 = new FileInfo(str_FullPathName2);

            long iFileSize1 = fileInfo1.Length;
            long iFileSize2 = fileInfo2.Length;
            string sFileLastModDate1 = fileInfo1.LastWriteTime.ToString();
            string sFileLastModDate2 = fileInfo2.LastWriteTime.ToString();

            return (iFileSize1 == iFileSize2 && sFileLastModDate1 == sFileLastModDate2);
        }

        /// <summary>
        /// 返回一个完整路径的对象的名字，如果对象是文件则返回该文件名，如果对象是文件夹则返回该文件夹名
        /// </summary>
        /// <param name="str_FullPathName">完整路径的对象</param>
        /// <returns></returns>
        public static string GetObjectNameFromPath(string str_FullPathName)
        {
            int iType;
            string sObjectName = String.Empty;

            var vObject = ObjFromFullPath(str_FullPathName, out iType);
            if (iType.Equals(0))
            {
                return ((DirectoryInfo)vObject).Name;
            }
            else if (iType.Equals(1))
            {
                return ((FileInfo)vObject).Name;
            }

            return sObjectName;
        }
        #endregion

        #region ZIP File methods
        /// <summary>
        /// 解压缩 .zip 文件到指定目录
        /// </summary>
        /// <param name="str_ZipFileName">.zip 文件的完整路径</param>
        /// <param name="str_ExtractPath">解压至的目标目录</param>
        /// <returns></returns>
        public static bool UnzipFile(string str_ZipFileName, string str_ExtractPath)
        {
            if (!File.Exists(str_ZipFileName)) return false;

            if (!Directory.Exists(str_ExtractPath))
            {
                Directory.CreateDirectory(str_ExtractPath);
            }

            try
            {
                ZipFile.ExtractToDirectory(str_ZipFileName, str_ExtractPath);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion
    }
}
