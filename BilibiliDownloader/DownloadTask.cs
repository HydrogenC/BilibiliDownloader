using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BilibiliDownloader
{
    enum DownloadStatus
    {
        Unstarted,
        Downloading,
        Failed,
        Succeeded
    }

    class DownloadTask
    {
        private string localFile;
        private long remoteFileLength = 0, currPosition = 0;
        private HttpWebRequest myRequest;

        public DownloadTask()
        {
            localFile = "";
        }

        public DownloadTask(string url, string localFile)
        {
            myRequest = (HttpWebRequest)WebRequest.Create(url);
            this.localFile = localFile;
            remoteFileLength = GetHttpLength(url);
        }

        public DownloadTask(HttpWebRequest webRequest, string localFile)
        {
            myRequest = webRequest;
            this.localFile = localFile;
            remoteFileLength = GetHttpLength(myRequest.RequestUri.ToString());
        }

        public void Start()
        {
            Status = DownloadStatus.Downloading;
            FileStream writeStream;

            string dir = Path.GetDirectoryName(localFile);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            writeStream = new FileStream(localFile, FileMode.Create);

            try
            {
                Stream readStream = myRequest.GetResponse().GetResponseStream();

                byte[] btArray = new byte[256];
                int contentSize = readStream.Read(btArray, 0, btArray.Length);

                currPosition = 0;

                while (contentSize > 0)
                {
                    currPosition += contentSize;
                    Percent = currPosition == 0 ? 0 : (int)(currPosition * 100 / remoteFileLength);

                    writeStream.Write(btArray, 0, contentSize);
                    contentSize = readStream.Read(btArray, 0, btArray.Length);
                }

                writeStream.Close();
                readStream.Close();

                Status = DownloadStatus.Succeeded;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                writeStream.Close();
                Status = DownloadStatus.Failed;
                File.Delete(localFile);
            }
        }

        public DownloadStatus Status { get; private set; } = DownloadStatus.Unstarted;

        public long RemoteFileLength
        {
            get => remoteFileLength;
        }

        public long CurrentPosition
        {
            get => currPosition;
        }

        public int Percent { get; private set; } = 0;

        private static long GetHttpLength(string url)
        {
            long length = 0;

            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                HttpWebResponse rsp = (HttpWebResponse)req.GetResponse();

                if (rsp.StatusCode == HttpStatusCode.OK)
                {
                    length = rsp.ContentLength;
                }

                rsp.Close();
                return length;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return length;
            }
        }
    }
}
