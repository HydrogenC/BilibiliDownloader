# BilibiliDownloader

BilibiliDownloader 是一个用 C# 编写的 Windows 命令行工具，用于下载哔哩哔哩（B 站）的视频流。

**兼容性说明**：本项目按 2020 年的哔哩哔哩接口编写。随着站点接口和播放机制的变化，现在可能无法获取视频信息或完成下载。

## 使用方法

在 Windows 上用 Visual Studio 打开 `BilibiliDownloader.sln`，使用 .NET Framework 4.8 生成并运行项目。输入视频的 BV 号，再按提示选择分 P 和清晰度。程序将视频流保存为当前工作目录下的 `video.mp4`。
