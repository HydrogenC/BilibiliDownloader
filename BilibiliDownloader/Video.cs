using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;

using JDict = System.Collections.Generic.Dictionary<string, object>;

namespace BilibiliDownloader
{
    enum VideoType
    {
        AV,
        BV
    }

    class Video
    {
        public Video() { }

        public VideoType type
        {
            get;
            private set;
        }

        public string ID
        {
            get;
            private set;
        }

        public string URL
        {
            get => type == VideoType.AV ? "https://www.bilibili.com/video/av" + ID : "https://www.bilibili.com/video/BV" + ID;
        }

        public int VideoCount
        {
            get
            {
                if (videoCount == 0)
                {
                    videoCount = (int)apiJson["videos"];
                }
                return videoCount;
            }
        }

        public static string UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:78.0) Gecko/20100101 Firefox/78.0";
        public static string Origin = "Origin:https://www.bilibili.com";

        private static JavaScriptSerializer json = new JavaScriptSerializer();
        private JDict apiJson;
        private int videoCount = 0;

        public static Video NewFromAV(string av)
        {
            Video video = new Video
            {
                type = VideoType.AV,
                ID = av
            };
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://api.bilibili.com/x/web-interface/view?aid=" + av);
            webRequest.UserAgent = UA;
            using (StreamReader reader = new StreamReader(webRequest.GetResponse().GetResponseStream(), Encoding.UTF8))
            {
                video.apiJson = (JDict)json.DeserializeObject(reader.ReadToEnd());
                video.apiJson = (JDict)video.apiJson["data"];
            }
            return video;
        }

        public static Video NewFromBV(string bv)
        {
            Video video = new Video
            {
                type = VideoType.BV,
                ID = bv
            };
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://api.bilibili.com/x/web-interface/view?bvid=" + bv);
            webRequest.UserAgent = UA;
            using (StreamReader reader = new StreamReader(webRequest.GetResponse().GetResponseStream(), Encoding.UTF8))
            {
                video.apiJson = (JDict)json.DeserializeObject(reader.ReadToEnd());
                video.apiJson = (JDict)video.apiJson["data"];
            }
            return video;
        }

        public string[] GetPageNames()
        {
            string[] strs = new string[VideoCount];
            object[] jsons = (object[])apiJson["pages"];
            for(int i = 0; i < jsons.Length; i += 1)
            {
                strs[i] = (string)((JDict)jsons[i])["part"];
            }
            return strs;
        }
     
        public VideoFile[] GetVideoSources(int index)
        {
            string targetUrl = apiJson.ContainsKey("redirect_url") ? (string)apiJson["redirect_url"] : $"{URL}?p={index + 1}";

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(targetUrl);
            webRequest.UserAgent = UA;
            webRequest.Referer = targetUrl;
            webRequest.Headers.Add(Origin);
            WebResponse response = webRequest.GetResponse();
            GZipStream gz = new GZipStream(response.GetResponseStream(), CompressionMode.Decompress);
            string rawHtml = "";
            using (StreamReader reader = new StreamReader(gz, Encoding.UTF8))
            {
                rawHtml = reader.ReadToEnd();
            }
            gz.Close();

            Regex rgx = new Regex(@"<script.*?>\s*window.__playinfo__\s*=\s*(.*?)\s*;?</script>");
            Match match = rgx.Match(rawHtml);
            string rawSpiderJson = "";
            if (match.Groups.Count != 2)
            {
                object[] dicts = (object[])apiJson["pages"];
                JDict dict = (JDict)dicts[index];
                HttpWebRequest jsonRequest = (HttpWebRequest)WebRequest.Create($"https://api.bilibili.com/x/player/playurl?cid={dict["cid"]}&bvid=BV{ID}&fnval=16");
                jsonRequest.UserAgent = UA;
                jsonRequest.Referer = targetUrl;
                jsonRequest.Headers.Add(Origin);
                using (StreamReader reader = new StreamReader(jsonRequest.GetResponse().GetResponseStream(), Encoding.UTF8))
                {
                    rawSpiderJson = reader.ReadToEnd();
                }
            }
            else
            {
                rawSpiderJson = match.Groups[1].Value;
            }

            JDict spiderDict = (JDict)json.DeserializeObject(rawSpiderJson);
            spiderDict = (JDict)spiderDict["data"];
            List<VideoFile> vf = new List<VideoFile>();

            if (spiderDict.ContainsKey("dash"))
            {
                spiderDict = (JDict)spiderDict["dash"];
                JDict aSource = (JDict)((object[])spiderDict["audio"])[0];
                object[] vSource = (object[])spiderDict["video"];
                foreach (JDict i in vSource)
                {
                    vf.Add(new VideoFile((string)aSource["base_url"], (string)i["base_url"], (int)i["width"], (int)i["height"], (string)i["frame_rate"]));
                }
            }
            else
            {
                object[] vSource = (object[])spiderDict["durl"];
                foreach (JDict i in vSource)
                {
                    vf.Add(new VideoFile(null, (string)i["url"]));
                }
            }

            return vf.ToArray();
        }
    }
}
