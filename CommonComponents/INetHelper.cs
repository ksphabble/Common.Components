using System.Threading.Tasks;

namespace Common.Components
{
    public interface INetHelper
    {
        string connectToShare(string remoteUNC);
        string connectToShare(string remoteUNC, string username, string password);
        string disconnectRemote(string remoteUNC);
        Task<bool> DownloadFile(string url, string destinationFullPathWithName, Common_Constants.DownloadMethod downloadMethod = Common_Constants.DownloadMethod.DOWNLOADHTTPClient, string strHost = "", string strToken = "");
        string GetHTMLFromHttpWebRequest(string strURL);
        string[] GetMagnetLinksFromString(string str_Input, out int MagnetLinkCount);
        string GetTagValueFromJSON(string str_JSON, Common_Constants.GithubJSONTags g_TagName, string str_ProgramTitle = "", string str_ProgramVersion = "");
        bool IsLocalPath(string str_Path);
        bool PathIsNetworkPath(string pszPath);
        bool PathIsUNC(string pszPath);
        string RecombinateURL(string strURL);
    }
}