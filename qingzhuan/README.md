<img src="logo.png" alt="轻转图标" width="80">

# 轻转

Windows 中文视频转换工具，支持拖入多个 TS、MTS、MKV、MOV 等视频，输出 MP4、MKV 或 MOV。视频处理在本机完成。

## 下载 Windows 免安装版

**[下载轻转 v1.0.0（Windows 64 位 ZIP）](https://github.com/M1lyON/qingzhuan/releases/download/v1.0.0/QingZhuan-Windows.zip)** · [所有版本](https://github.com/M1lyON/qingzhuan/releases)

完整解压压缩包，打开文件夹，双击 **轻转.exe**。请保留同目录的 ffmpeg.exe。新版 Windows 通常已包含所需的 .NET Framework 4.8。

在 Releases 页面请选择 **QingZhuan-Windows.zip**。GitHub 自动提供的 Source code 压缩包供开发者使用。

## 从源码构建

使用 64 位 Windows、.NET Framework 4.8 和 PowerShell。准备含 libx264 和 AAC 编码器的 [FFmpeg](https://ffmpeg.org/download.html) Windows 版本，已测试 7.1。在项目根目录运行以下命令，将路径替换为本机的 ffmpeg.exe 路径。

```powershell
.\build.ps1 -FFmpegPath 'C:\ffmpeg\bin\ffmpeg.exe'
.\dist\轻转.exe
```

## TS 转 MP4

1. 拖入 TS 文件，目标格式选 MP4。
2. 选择保存目录，默认保存在原视频旁边。同名文件自动编号。
3. 点击「开始转换」。双击已完成的行可查看转换前后的参数。

默认的「强制无损」直接复制首个视频流和首条音轨（若有），不保留额外音轨与字幕。程序会检查视频编码、分辨率、帧率、帧数和逐帧画面哈希。允许起始时间变化，逐帧相对时间偏差最多 1 毫秒。校验需要完整解码两个文件，未通过时不保存输出。音频不做逐帧校验。

如果目标容器或播放设备不支持原编码，可手动选择「兼容模式」重新编码为 H.264 和 AAC，画质可能有损。

## 项目文件

- Flow.cs 包含 Windows Forms 界面、转换及校验逻辑。
- Logo.cs 用于生成 Flow.ico 和 logo.png。构建软件时直接使用现有图标。
- 使用说明.txt 随程序一起复制到 dist 目录。

源码树不包含 FFmpeg。Windows 免安装包内含独立的 FFmpeg 7.1 essentials，详见包内使用说明和 FFmpeg 许可文件。
