using Downloader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Common.Components.Common_Constants;

namespace Common.Components
{
    /// <summary>
    /// 提供网络相关的静态方法
    /// </summary>
    public static class NetHelper
    {
        #region Download Methods
        private const string str_UserAgent = @"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/112.0.0.0 Safari/537.36 Edg/112.0.1722.58";
        private static DownloadMethod g_DownloadMethod;

        /// <summary>
        /// Download a file from the webpage and save it to the destination without promting the user
        /// </summary>
        /// <param name="url">the url with the file</param>
        /// <param name="destinationFullPathWithName">the absolut full path with the filename as destination</param>
        /// <param name="downloadMethod">0-Call download from internal; 1-Call download from HttpWebRequest; 2/3-Call download from external Downloader.DLL</param>
        /// <returns></returns>
        public static async Task<bool> DownloadFile(string url, string destinationFullPathWithName, DownloadMethod downloadMethod = DownloadMethod.DOWNLOADHTTPClient, string strHost = "", string strToken = "")
        {
            if (File.Exists(destinationFullPathWithName))
            {
                File.Delete(destinationFullPathWithName);
            }

            g_DownloadMethod = downloadMethod;

            if (g_DownloadMethod == DownloadMethod.DOWNLOADHTTPClient)
            {
                return await DownloadWithHttpClient(url, destinationFullPathWithName);
            }
            else if (g_DownloadMethod == DownloadMethod.DOWNLOADAPI)
            {
                int i_DlResult = URLDownloadToFile(null, url, destinationFullPathWithName, 0, IntPtr.Zero);
            }
            else if (g_DownloadMethod == DownloadMethod.DOWNLOADHTTP)
            {
                return DownloadfromHTTP(url, destinationFullPathWithName, strHost, strToken);
            }
            else if(g_DownloadMethod == DownloadMethod.DOWNLOADASYNC)
            {
                var downloadOpt = CreateDownloadConfiguration();
                var downloader = new DownloadService(downloadOpt);
                await downloader.DownloadFileTaskAsync(url, destinationFullPathWithName);
            }
            else if(g_DownloadMethod == DownloadMethod.DOWNLOADBUILDER)
            {
                await DownloadBuilder.New().WithUrl(url).WithFileLocation(destinationFullPathWithName).Build().StartAsync();
            }
            else if (g_DownloadMethod == DownloadMethod.DownloadWithWebClient)
            {
                return DownloadWithWebClient(url, destinationFullPathWithName);
            }
            else if (g_DownloadMethod == DownloadMethod.DownloadWithWebClientAsync)
            {
                return await DownloadfromClientAsync(url, destinationFullPathWithName);
            }

            return File.Exists(destinationFullPathWithName);
        }

        private static bool DownloadfromHTTP(string str_URL, string str_LocalFileName, string str_StrHost = "", string strToken = "", string sParam = "")
        {
            try
            {
                // 设置参数
                HttpWebRequest request = WebRequest.Create(str_URL) as HttpWebRequest;
                request.Method = @"get";
                request.ContentType = @"application/octet-stream";

                if (str_URL.StartsWith("https", StringComparison.OrdinalIgnoreCase))
                {
                    //定义安全传输协议（TLS1.2=3702, TLS1.1=765, TLS1.0=192, SSL3=48）
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;//TLS1.2=3702
                    //ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback((a, b, c, d) => { return true; });
                    //X509Certificate cert = new X509Certificate(Directory.GetCurrentDirectory() + @"\Edge_Personal_Cert.pfx", @"Habble");
                    //request.ProtocolVersion = HttpVersion.Version11;
                    //request.Credentials = CredentialCache.DefaultCredentials;
                    request.UserAgent = str_UserAgent;
                    request.Host = string.IsNullOrEmpty(str_StrHost) ? new Uri(str_URL).Host : str_StrHost;
                    if (!String.IsNullOrEmpty(strToken))
                    {
                        request.Headers.Add("Authorization", "token " + strToken);
                    }
                    //request.Headers.Add("Cookie", "__utma=118494749.1443180522.1624117746.1624117746.1624117746.1; _ga=GA1.3.1443180522.1624117746; __bvr_s1d=zePuCEA8M5k71EOwPTVLShb07CqzmZ; __sna_s1d=zePuCEA8M5k71EOwPTVLShb07CqzmZ; PHPSESSID=74e737fad59574d202264d0c98c73876");
                    //request.Headers.Add("Accept-Encoding", "gzip, deflate, br");
                    //request.ClientCertificates.Add(cert);
                    request.CookieContainer = new CookieContainer();
                    request.AllowAutoRedirect = true;

                    byte[] postData = Encoding.GetEncoding("UTF-8").GetBytes(sParam);
                    if (postData.Length > 0)
                    {
                        request.ContentLength = postData.Length;
                        request.Timeout = 15000;
                        Stream outputStream = request.GetRequestStream();
                        outputStream.Write(postData, 0, postData.Length);
                        outputStream.Flush();
                        outputStream.Close();
                    }

                    //向服务器请求,获得服务器的回应数据流
                    Stream myStream = request.GetResponse().GetResponseStream();
                    Encoding encoding = Encoding.GetEncoding("UTF-8");
                    StreamReader streamReader = new StreamReader(myStream, encoding);
                    string str = streamReader.ReadToEnd();
                    List<string> streamList = new List<string>() { str };
                    File.WriteAllLines(str_LocalFileName, streamList);
                    streamReader.Close();
                }
                else
                {
                    //发送请求并获取相应回应数据
                    HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                    //直到request.GetResponse()程序才开始向目标网页发送Post请求
                    Stream responseStream = response.GetResponseStream();
                    //创建本地文件写入流
                    Stream stream = new FileStream(str_LocalFileName, FileMode.Create);

                    byte[] bArr = new byte[2048];
                    int size = responseStream.Read(bArr, 0, (int)bArr.Length);
                    while (size > 0)
                    {
                        stream.Write(bArr, 0, size);
                        size = responseStream.Read(bArr, 0, (int)bArr.Length);
                    }
                    stream.Close();
                    responseStream.Close();

                }
                return File.Exists(str_LocalFileName);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static async Task<bool> DownloadfromClientAsync(string str_URL, string str_LocalFileName)
        {
            if (File.Exists(str_LocalFileName))
            {
                File.Delete(str_LocalFileName);
            }

            WebClient webClient = new WebClient();
            await webClient.DownloadFileTaskAsync(str_URL, str_LocalFileName);
            return File.Exists(str_LocalFileName);
        }

        private static bool DownloadWithWebClient(string str_URL, string str_LocalFileName)
        {
            using (var client = new WebClient())
            {
                client.DownloadFile(str_URL, str_LocalFileName);
            }
            return File.Exists(str_LocalFileName);
        }

        private static async Task<bool> DownloadWithHttpClient(string str_URL, string str_LocalFileName)
        {
            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetAsync(str_URL);
                if (response.IsSuccessStatusCode)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(str_LocalFileName));
                    using (var fs = new FileStream(str_LocalFileName, FileMode.Create, FileAccess.Write))
                    using (var stream = await response.Content.ReadAsStreamAsync())
                    {
                        await stream.CopyToAsync(fs);
                    }
                }
            }
            return File.Exists(str_LocalFileName);
        }

        private static string DownloadFromJS(string str_URL, string str_LocalFileName)
        {
            string str_DownloadStr = @"fetch('" + str_URL + @"').then(res => res.blob().then(blob => {
    var a = document.createElement('a');
    var url = window.URL.createObjectURL(blob);
    var filename = '" + str_LocalFileName + @"';
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
}))";
            return str_DownloadStr;
        }

        private static DownloadConfiguration CreateDownloadConfiguration()
        {
            var downloadOpt = new DownloadConfiguration()
            {
                //BufferBlockSize = 10240, // 通常，主机最大支持8000字节，默认值为8000。
                ChunkCount = 8, // 要下载的文件分片数量，默认值为1
                MaximumBytesPerSecond = 1024 * 1024, // 下载速度限制为1MB/s，默认值为零或无限制
                MaxTryAgainOnFailover = 5, // 失败的最大次数
                //OnTheFlyDownload = false, // 是否在内存中进行缓存？ 默认值是true
                ParallelDownload = true, // 下载文件是否为并行的。默认值为false
                //TempDirectory = "C:\\temp", // 设置用于缓冲大块文件的临时路径，默认路径为Path.GetTempPath()。
                Timeout = 1000, // 每个 stream reader  的超时（毫秒），默认值是1000
                // 定制请求头文件
                RequestConfiguration =
                {
                    Accept = "*/*",
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    CookieContainer =  new CookieContainer(), // Add your cookies
                    Headers = new WebHeaderCollection(), // Add your custom headers
                    KeepAlive = true,
                    ProtocolVersion = HttpVersion.Version11, // Default value is HTTP 1.1
                    UseDefaultCredentials = false,
                    UserAgent = str_UserAgent
                }
            };

            return downloadOpt;
        }

        /// <summary>
        /// The URLMON library contains this function, URLDownloadToFile, which is a way
        /// to download files without user prompts.  The ExecWB( _SAVEAS ) function always
        /// prompts the user, even if _DONTPROMPTUSER parameter is specified, for "internet
        /// security reasons".  This function gets around those reasons.
        /// </summary>
        /// <param name="callerPointer">Pointer to caller object (AX).</param>
        /// <param name="url">String of the URL.</param>
        /// <param name="filePathWithName">String of the destination filename/path.</param>
        /// <param name="reserved">[reserved].</param>
        /// <param name="callBack">A callback function to monitor progress or abort.</param>
        /// <returns>0 for okay.</returns>
        /// source: http://www.pinvoke.net/default.aspx/urlmon/URLDownloadToFile%20.html
        [DllImport("urlmon.dll", CharSet = CharSet.Auto, SetLastError = true)]
        static extern Int32 URLDownloadToFile(
            [MarshalAs(UnmanagedType.IUnknown)] object callerPointer,
            [MarshalAs(UnmanagedType.LPWStr)] string url,
            [MarshalAs(UnmanagedType.LPWStr)] string filePathWithName,
            Int32 reserved,
            IntPtr callBack);
        #endregion

        #region LAN methods
        #region WNetUseConnection枚举参数
        //dwScope
        const int RESOURCE_CONNECTED = 0x00000001;
        const int RESOURCE_GLOBALNET = 0x00000002;
        const int RESOURCE_REMEMBERED = 0x00000003;

        //dwType
        const int RESOURCETYPE_ANY = 0x00000000;
        const int RESOURCETYPE_DISK = 0x00000001;
        const int RESOURCETYPE_PRINT = 0x00000002;

        //dwDisplayType
        const int RESOURCEDISPLAYTYPE_GENERIC = 0x00000000;
        const int RESOURCEDISPLAYTYPE_DOMAIN = 0x00000001;
        const int RESOURCEDISPLAYTYPE_SERVER = 0x00000002;
        const int RESOURCEDISPLAYTYPE_SHARE = 0x00000003;
        const int RESOURCEDISPLAYTYPE_FILE = 0x00000004;
        const int RESOURCEDISPLAYTYPE_GROUP = 0x00000005;

        //dwUsage
        const int RESOURCEUSAGE_CONNECTABLE = 0x00000001;
        const int RESOURCEUSAGE_CONTAINER = 0x00000002;

        //dwFlags
        const int CONNECT_INTERACTIVE = 0x00000008;
        const int CONNECT_PROMPT = 0x00000010;
        const int CONNECT_REDIRECT = 0x00000080;
        const int CONNECT_UPDATE_PROFILE = 0x00000001;
        const int CONNECT_COMMANDLINE = 0x00000800;
        const int CONNECT_CMD_SAVECRED = 0x00001000;

        const int CONNECT_LOCALDRIVE = 0x00000100;
        #endregion

        #region Errors参数
        const int NO_ERROR = 0;

        const int ERROR_ACCESS_DENIED = 5;
        const int ERROR_ALREADY_ASSIGNED = 85;
        const int ERROR_BAD_DEVICE = 1200;
        const int ERROR_BAD_NET_NAME = 67;
        const int ERROR_BAD_PROVIDER = 1204;
        const int ERROR_CANCELLED = 1223;
        const int ERROR_EXTENDED_ERROR = 1208;
        const int ERROR_INVALID_ADDRESS = 487;
        const int ERROR_INVALID_PARAMETER = 87;
        const int ERROR_INVALID_PASSWORD = 1216;
        const int ERROR_MORE_DATA = 234;
        const int ERROR_NO_MORE_ITEMS = 259;
        const int ERROR_NO_NET_OR_BAD_PATH = 1203;
        const int ERROR_NO_NETWORK = 1222;

        const int ERROR_BAD_PROFILE = 1206;
        const int ERROR_CANNOT_OPEN_PROFILE = 1205;
        const int ERROR_DEVICE_IN_USE = 2404;
        const int ERROR_NOT_CONNECTED = 2250;
        const int ERROR_OPEN_FILES = 2401;

        private struct ErrorClass
        {
            //定义错误类结构体
            public int num;
            public string message;
            public ErrorClass(int num, string message)
            {
                this.num = num;
                this.message = message;
            }
        }


        //连接失败信息汇总
        private static ErrorClass[] ERROR_LIST = new ErrorClass[] {
            new ErrorClass(ERROR_ACCESS_DENIED, "Error: Access Denied"),
            new ErrorClass(ERROR_ALREADY_ASSIGNED, "Error: Already Assigned"),
            new ErrorClass(ERROR_BAD_DEVICE, "Error: Bad Device"),
            new ErrorClass(ERROR_BAD_NET_NAME, "Error: Bad Net Name"),
            new ErrorClass(ERROR_BAD_PROVIDER, "Error: Bad Provider"),
            new ErrorClass(ERROR_CANCELLED, "Error: Cancelled"),
            new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"),
            new ErrorClass(ERROR_INVALID_ADDRESS, "Error: Invalid Address"),
            new ErrorClass(ERROR_INVALID_PARAMETER, "Error: Invalid Parameter"),
            new ErrorClass(ERROR_INVALID_PASSWORD, "Error: Invalid Password"),
            new ErrorClass(ERROR_MORE_DATA, "Error: More Data"),
            new ErrorClass(ERROR_NO_MORE_ITEMS, "Error: No More Items"),
            new ErrorClass(ERROR_NO_NET_OR_BAD_PATH, "Error: No Net Or Bad Path"),
            new ErrorClass(ERROR_NO_NETWORK, "Error: No Network"),
            new ErrorClass(ERROR_BAD_PROFILE, "Error: Bad Profile"),
            new ErrorClass(ERROR_CANNOT_OPEN_PROFILE, "Error: Cannot Open Profile"),
            new ErrorClass(ERROR_DEVICE_IN_USE, "Error: Device In Use"),
            new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"),
            new ErrorClass(ERROR_NOT_CONNECTED, "Error: Not Connected"),
            new ErrorClass(ERROR_OPEN_FILES, "Error: Open Files"),
        };

        private static string getErrorForNumber(int errNum)
        {
            //遍历获得错误代码
            foreach (ErrorClass er in ERROR_LIST)
            {
                if (er.num == errNum) return er.message;
            }
            return "Error: Unknown, " + errNum;
        }
        #endregion

        //调用系统函数WNetUseConnection
        //用于连接共享
        [DllImport("Mpr.dll")]
        private static extern int WNetUseConnection(
            IntPtr hwndOwner,
            NETRESOURCE lpNetResource,
            string lpPassword,
            string lpUserID,
            int dwFlags,
            string lpAccessName,
            string lpBufferSize,
            string lpResult
            );
        //用于删除连接
        [DllImport("Mpr.dll")]
        private static extern int WNetCancelConnection2(
            string lpName,
            int dwFlags,
            bool fForce
            );

        [StructLayout(LayoutKind.Sequential)]
        private class NETRESOURCE
        {
            public int dwScope = 0;
            public int dwType = 0;
            public int dwDisplayType = 0;
            public int dwUsage = 0;
            public string lpLocalName = "";//映射到本地的盘符，如"Z:"。不做驱动器映射，可为空
            public string lpRemoteName = "";//共享的网络路径
            public string lpComment = "";
            public string lpProvider = "";
        }

        [DllImport("Shlwapi.dll")]
        public static extern bool PathIsNetworkPath(string pszPath);

        [DllImport("Shlwapi.dll")]
        public static extern bool PathIsUNC(string pszPath);

        /// <summary>
        /// 连接共享（有登录用户名和密码）
        /// </summary>
        /// <param name="remoteUNC">共享网络路径</param>
        /// <param name="username">登录用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        public static string connectToShare(string remoteUNC, string username, string password)
        {
            return connectToRemote(remoteUNC, username, password, false);
        }

        /// <summary>
        /// 连接共享（没用户密码连接）
        /// </summary>
        /// <param name="remoteUNC">共享网络路径</param>
        /// <returns></returns>
        public static string connectToShare(string remoteUNC)
        {
            return connectToRemote(remoteUNC, "", "", true);
        }

        private static string connectToRemote(string remoteUNC, string username, string password, bool promptUser)
        {
            NETRESOURCE nr = new NETRESOURCE
            {
                dwType = RESOURCETYPE_DISK,
                lpRemoteName = remoteUNC
            };

            int ret;
            if (promptUser)
                ret = WNetUseConnection(IntPtr.Zero, nr, "", "", CONNECT_INTERACTIVE | CONNECT_PROMPT, null, null, null);
            else
                ret = WNetUseConnection(IntPtr.Zero, nr, password, username, 0, null, null, null);

            if (ret == NO_ERROR) return null;
            return getErrorForNumber(ret);
        }

        /// <summary>
        /// 断开连接共享
        /// </summary>
        /// <param name="remoteUNC">共享网络路径</param>
        /// <returns></returns>
        public static string disconnectRemote(string remoteUNC)
        {
            int ret = WNetCancelConnection2(remoteUNC, CONNECT_UPDATE_PROFILE, false);
            if (ret == NO_ERROR) return null;
            return getErrorForNumber(ret);
        }

        /// <summary>
        /// 返回指定路径是否为网络路径
        /// </summary>
        /// <param name="str_Path">绝对路径</param>
        /// <returns></returns>
        public static bool IsLocalPath(string str_Path)
        {
            if (!PathIsUNC(str_Path))
            {
                return !PathIsNetworkPath(str_Path);
            }

            return !(new Uri(str_Path).IsUnc);
        }
        #endregion

        #region Other Net Methods
        /// <summary>
        /// 格式化一个网址URL（例如把&amp;改回&）
        /// </summary>
        /// <param name="strURL">网址URL</param>
        /// <returns>格式化之后的URL</returns>
        public static string RecombinateURL(string strURL)
        {
            //定义URL的转义字符列表，两个列表的元素必须能够一一对应
            List<string> lst_OrigURLChar = new List<string> { "&amp;" };
            List<string> lst_TargURLChar = new List<string> { "&" };

            for (int i = 0; i < lst_OrigURLChar.Count; i++)
            {
                if (strURL.Contains(lst_OrigURLChar[i]))
                {
                    strURL = strURL.Replace(lst_OrigURLChar[i], lst_TargURLChar[i]);
                }
            }

            return strURL;
        }

        /// <summary>
        /// 使用HttpWebRequest从一个URL获取其对应的页面HTML源码
        /// </summary>
        /// <param name="strURL">一个网址URL</param>
        /// <returns>HTML源码</returns>
        public static string GetHTMLFromHttpWebRequest(string strURL)
        {
            Uri uri = new Uri(strURL);
            HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(uri);
            myReq.UserAgent = "User-Agent:Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705";
            myReq.Accept = "*/*";
            myReq.KeepAlive = true;
            myReq.Headers.Add("Accept-Language", "zh-cn,en-us;q=0.5");
            HttpWebResponse result = (HttpWebResponse)myReq.GetResponse();
            Stream receviceStream = result.GetResponseStream();
            StreamReader readerOfStream = new StreamReader(receviceStream, System.Text.Encoding.GetEncoding("utf-8"));
            string strHTML = readerOfStream.ReadToEnd();
            readerOfStream.Close();
            receviceStream.Close();
            result.Close();
            return strHTML;
        }
        #endregion

        #region Magnet Link Methods
        private const string BwsrMagnetHeader = @"magnet:?xt=urn:btih:";
        private const string RegMagnetPattern = @"magnet:\?xt=urn:btih:[0-9a-fA-F]{40,}";
        private const string RegAnyCharWithEnd = @"[\S ]*(?="")";
        /// <summary>
        /// 从一个字符串中获取所有磁力链
        /// </summary>
        /// <param name="str_Input">输入字符串</param>
        /// <param name="MagnetLinkCount">获取到的磁力链数量</param>
        /// <returns></returns>
        public static string[] GetMagnetLinksFromString(string str_Input, out int MagnetLinkCount)
        {
            MagnetLinkCount = 0;
            List<string> lst_MagnetLinks = new List<string>();
            //首先尝试从正则表达式获取磁力链
            MatchCollection match_RegMagnetPatterns = Regex.Matches(str_Input, RegMagnetPattern + RegAnyCharWithEnd, RegexOptions.IgnoreCase);
            if (match_RegMagnetPatterns.Count > 0)
            {
                foreach (var match in match_RegMagnetPatterns)
                {
                    lst_MagnetLinks.Add(match.ToString());
                }
            }
            //如果正则表达式获取失败，则使用传统的字符串截取
            else
            {
                int i_idx = 0;
                while (i_idx <= str_Input.Length - BwsrMagnetHeader.Length)
                {
                    string str_TempStr = str_Input.Substring(i_idx, BwsrMagnetHeader.Length);
                    if (str_TempStr.Equals(BwsrMagnetHeader))
                    {
                        string str_MagnetStr = str_Input.Substring(i_idx, 60).Trim();
                        lst_MagnetLinks.Add(str_MagnetStr);
                        i_idx += str_MagnetStr.Length;
                    }
                    else
                    {
                        i_idx++;
                    }
                }
            }
            MagnetLinkCount = lst_MagnetLinks.Count;
            return lst_MagnetLinks.ToArray();
        }
        #endregion

        #region JSON Methods
        private const string JSON_TAG_NAME_Str = @"""tag_name"": """;
        private const string JSON_REPO_URL_Str = @"""html_url"": """;
        private const string JSON_DOWNLOAD_URL_Str = @"""browser_download_url"": """;
        private const string JSON_BODY_Str = @"""body"": """;
        public static string GetTagValueFromJSON(string str_JSON, GithubJSONTags g_TagName, string str_ProgramTitle = "", string str_ProgramVersion = "")
        {
            string str_RegMatchPattern = String.Empty;
            string str_RegMatchPatternPre = String.Empty;
            switch (g_TagName)
            {
                case GithubJSONTags.JSON_TAG_NAME:
                    str_RegMatchPattern = JSON_TAG_NAME_Str + RegAnyCharWithEnd; str_RegMatchPatternPre = JSON_TAG_NAME_Str; break;
                case GithubJSONTags.JSON_REPO_URL:
                    str_RegMatchPattern = JSON_REPO_URL_Str + RegAnyCharWithEnd; str_RegMatchPatternPre = JSON_REPO_URL_Str; break;
                case GithubJSONTags.JSON_DOWNLOAD_URL:
                    {
                        string str_MatchingPattern = String.IsNullOrEmpty(str_ProgramTitle) ? "" : @"\S*" + str_ProgramTitle + @"_" + (String.IsNullOrEmpty(str_ProgramVersion) ? "" : str_ProgramVersion) + @"_Release";
                        str_RegMatchPattern = JSON_DOWNLOAD_URL_Str + str_MatchingPattern + RegAnyCharWithEnd; 
                        str_RegMatchPatternPre = JSON_DOWNLOAD_URL_Str; 
                        break;
                    }
                case GithubJSONTags.JSON_BODY:
                    str_RegMatchPattern = JSON_BODY_Str + RegAnyCharWithEnd; str_RegMatchPatternPre = JSON_BODY_Str; break;
                default:
                    break;
            }

            if (String.IsNullOrEmpty(str_RegMatchPattern)) return String.Empty;

            MatchCollection match_RegMagnetPatterns = Regex.Matches(str_JSON, str_RegMatchPattern, RegexOptions.IgnoreCase);
            if (match_RegMagnetPatterns.Count > 0)
            {
                return match_RegMagnetPatterns[0].Value.Replace(str_RegMatchPatternPre, String.Empty).Trim();
            }
            else
            {
                return String.Empty;
            }
        }
        #endregion
    }
}
