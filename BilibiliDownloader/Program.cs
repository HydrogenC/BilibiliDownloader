using System.Web.Script.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;

namespace BilibiliDownloader
{
    class Program
    {
        static void Main(string[] args)
        {
            string bv = Console.ReadLine();
            Video vd = Video.NewFromBV(bv);
            string[] strs = vd.GetPageNames();

            int index = 1;
            foreach (string i in strs)
            {
                Console.WriteLine("{0}. {1}", index, i);
                index += 1;
            }
            Console.Write("Select a page: ");
            index = int.Parse(Console.ReadLine());

            VideoFile[] vfs = vd.GetVideoSources(index-1);

            index = 1;
            foreach (var i in vfs)
            {
                Console.WriteLine("{0}. {1}", index, i);
                index += 1;
            }
            Console.Write("Select a resolution: ");
            index = int.Parse(Console.ReadLine());

            HttpWebRequest videoRequest = (HttpWebRequest)WebRequest.Create(vfs[index-1].VideoUrl+"?p=1");
            videoRequest.UserAgent = Video.UA;
            videoRequest.Referer = vd.URL;
            videoRequest.Headers.Add(Video.Origin);
            DownloadTask downloadTask = new DownloadTask(videoRequest, Directory.GetCurrentDirectory()+"\\video.mp4");
            downloadTask.Start();
            while (downloadTask.Status == DownloadStatus.Downloading)
            {
                Console.WriteLine("\r{0}%", downloadTask.Percent);

            }
            Console.ReadKey();
        }
    }
}
