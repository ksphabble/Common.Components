using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Common.Components
{
    public class NetAPIHelper
    {
        #region 全局变量
        const string sBearer = "Bearer";
        HttpClient client = new HttpClient();
        string gAPIBaseEndpointUrl = @"https://api.example.com/"; // API base URL
        object gAPIRequestClass;
        string gAPIToken = ""; // API token for authentication

        string gTorrentName;
        string gTorrentDownloadInfoHash;

        public string TorrentName { get => gTorrentName; }
        public string TorrentDownloadInfoHash { get => gTorrentDownloadInfoHash; }
        #endregion

        #region 构造函数
        public NetAPIHelper(string APIBaseUrl, object APIRequestClass)
        {
            gAPIBaseEndpointUrl = APIBaseUrl;
            gAPIRequestClass = APIRequestClass;
            ConfigureHttpClient();
        }

        public NetAPIHelper(string APIBaseUrl, object APIRequestClass, string APIToken)
        {
            gAPIBaseEndpointUrl = APIBaseUrl;
            gAPIRequestClass = APIRequestClass;
            gAPIToken = APIToken;
            ConfigureHttpClient();
        }
        #endregion

        #region 私有方法
        private void ConfigureHttpClient()
        {
            // 强制启用 TLS1.2（并保留常用向下兼容项）
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            // 可在调试时关闭 Expect: 100-Continue 行为
            ServicePointManager.Expect100Continue = false;

            // 通过 handler 启用自动解压并可设置证书回调（仅调试使用）
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                // 如果需要绕过证书验证（仅用于调试），取消注释下面一行
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };

            client = new HttpClient(handler)
            {
                BaseAddress = new Uri(gAPIBaseEndpointUrl),
                Timeout = TimeSpan.FromSeconds(100)
            };

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.ExpectContinue = false; // 再次确保客户端层面关闭
            client.DefaultRequestHeaders.ConnectionClose = true; // 可改为 true 以避免连接复用导致的问题

            if (!string.IsNullOrWhiteSpace(gAPIToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(sBearer, gAPIToken);
            }
        }

        private StringContent CreateJsonContent(object obj)
        {
            string json = JsonConvert.SerializeObject(obj);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }
        #endregion

        #region 公共方法
        public async Task<T> PostJsonAsync<T>(string relativeUrl, object payload)
        {
            using (var content = CreateJsonContent(payload))
            {
                var resp = await client.PostAsync(relativeUrl, content).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();
                string s = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonConvert.DeserializeObject<T>(s);
            }
        }

        public async Task<byte[]> DownloadFileAsync(string relativeOrAbsoluteUrl)
        {
            // 支持相对地址或完整地址
            HttpResponseMessage resp;
            if (Uri.IsWellFormedUriString(relativeOrAbsoluteUrl, UriKind.Absolute))
                resp = await client.GetAsync(relativeOrAbsoluteUrl).ConfigureAwait(false);
            else
                resp = await client.GetAsync(new Uri(client.BaseAddress, relativeOrAbsoluteUrl)).ConfigureAwait(false);

            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        }

        /// <summary>
        /// 调用 API（POST）将磁力链接转换为 .torrent 文件并返回字节数组。
        /// API 可能直接返回 .torrent 二进制，也可能返回 JSON（base64 或 fileUrl）。
        /// relativeApiEndpoint 示例: "/magnet/convert" 或 "api/convert"
        /// </summary>
        public async Task<byte[]> DownloadTorrentFromMagnetAsync(string relativeApiEndpoint, string magnetLink)
        {
            var payload = new { magnet = magnetLink };
            using (var content = CreateJsonContent(payload))
            {
                var resp = await client.PostAsync(relativeApiEndpoint, content).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();

                // 1) 若响应 Content-Type 是 torrent 或 octet-stream -> 直接读取 bytes
                var ct = resp.Content.Headers.ContentType?.MediaType ?? "";
                if (ct.Equals("application/x-bittorrent", StringComparison.OrdinalIgnoreCase) ||
                    ct.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
                {
                    return await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                }

                // 2) 否则尝试读取文本并解析 JSON 里可能的字段
                string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(text))
                    return null;

                // 尝试解析为 JSON
                try
                {
                    var j = JObject.Parse(text);

                    // 常见返回字段： torrentBase64 / torrent / fileUrl
                    if (j.TryGetValue("torrentBase64", out var b64Token) && b64Token.Type == JTokenType.String)
                    {
                        string b64 = b64Token.ToString();
                        return Convert.FromBase64String(b64);
                    }

                    if (j.TryGetValue("torrent", out var torrentToken) && torrentToken.Type == JTokenType.String)
                    {
                        // 有些 API 返回 base64 字符串在字段名为 torrent
                        string maybeBase64 = torrentToken.ToString();
                        try
                        {
                            return Convert.FromBase64String(maybeBase64);
                        }
                        catch
                        {
                            // 不是 base64，继续尝试其他字段
                        }
                    }

                    if (j.TryGetValue("fileUrl", out var fileUrlToken) && fileUrlToken.Type == JTokenType.String)
                    {
                        string fileUrl = fileUrlToken.ToString();
                        return await DownloadFileAsync(fileUrl).ConfigureAwait(false);
                    }
                }
                catch (JsonException)
                {
                    // 非 JSON 返回，则可能是纯 base64 字符串
                    try
                    {
                        return Convert.FromBase64String(text.Trim());
                    }
                    catch
                    {
                        // 无法解析
                        return null;
                    }
                }

                return null;
            }
        }

        public async Task<bool> GetTorrentDownloadURLAsync()
        {
            using (var content = CreateJsonContent(gAPIRequestClass))
            {
                var resp = await client.PostAsync(gAPIBaseEndpointUrl, content).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();

                // 尝试读取文本并解析 JSON 里可能的字段
                string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(text))
                { 
                    return false;
                }

                // 尝试解析为 JSON
                try
                {
                    var j = JObject.Parse(text);

                    // 返回字段： name
                    if (j.TryGetValue("name", out var TorrentName) && TorrentName.Type == JTokenType.String)
                    {
                        gTorrentName = TorrentName.ToString();
                    }

                    // 返回字段： infoHash
                    if (j.TryGetValue("infoHash", out var TorrentInfoHash) && TorrentInfoHash.Type == JTokenType.String)
                    {
                        gTorrentDownloadInfoHash = TorrentInfoHash.ToString();
                    }
                    return true;
                }
                catch (JsonException)
                {
                    return false;
                }
            }
        }
        #endregion
    }
}
