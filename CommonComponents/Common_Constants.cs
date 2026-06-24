using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Components
{
    public static class Common_Constants
    {
        public enum ProgramUpdateSource
        {
            URL = 0, GITHUB = 1
        }

        public enum DownloadMethod
        {
            DOWNLOADAPI = 0, DOWNLOADHTTP = 1, DOWNLOADASYNC = 2, DOWNLOADBUILDER = 3, DownloadWithWebClient = 4, DownloadWithWebClientAsync = 5, DOWNLOADHTTPClient = 6
        }

        public enum GithubJSONTags
        {
            JSON_TAG_NAME = 0, JSON_REPO_URL = 1, JSON_DOWNLOAD_URL = 2, JSON_BODY = 3
        }
    }
}
