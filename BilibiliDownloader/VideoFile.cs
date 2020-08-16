using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BilibiliDownloader
{
    struct VideoFile
    {
#nullable enable
        public VideoFile(string? audio, string video, int width = 0, int height = 0, string frameRate = "")
        {
            AudioUrl = audio;
            VideoUrl = video;
            Width = width;
            Height = height;
            FrameRate = frameRate;
        }

        public int Width
        {
            get;
            private set;
        }

        public int Height
        {
            get;
            private set;
        }

        public string FrameRate
        {
            get;
            private set;
        }

        public string? AudioUrl
        {
            get;
            private set;
        }
#nullable disable

        public string VideoUrl
        {
            get;
            private set;
        }

        public override string ToString()
        {
            return AudioUrl == null ? "Unknown resolution" : $"{Width}x{Height} {FrameRate}fps";
        }
    }
}
