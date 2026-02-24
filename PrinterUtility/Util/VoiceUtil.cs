using System.Threading.Tasks;
using log4net;
using NAudio.Wave;

namespace PrinterUtility.Util;

/// <summary>
///     声音工具
/// </summary>
public static class VoiceUtil
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(VoiceUtil));
    private static WaveOutEvent _outputDevice;
    private static AudioFileReader _audioFile;


    public static async Task Play(string voiceUri)
    {
        try
        {
            Log.Info($"音频文件路径--->{voiceUri}");
            var filePath = UriUtil.UriToLocalPath(voiceUri);
            Log.Info($"音频文件完整路径 {filePath}");

            // 如果当前有音频在播放，先停止它
            StopCurrentAudio();

            // 初始化新的音频文件和输出设备
            _audioFile = new AudioFileReader(filePath);
            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_audioFile);
            _outputDevice.Play();

            // 等待播放完成
            while (_outputDevice is { PlaybackState: PlaybackState.Playing }) await Task.Delay(1000);

            // 播放结束后释放资源
            StopCurrentAudio();
        }
        catch (System.Exception ex)
        {
            Log.Error(ex);
        }

    }

    private static void StopCurrentAudio()
    {
        try
        {
            if (_outputDevice != null)
            {
                // 停止当前播放
                if (_outputDevice.PlaybackState == PlaybackState.Playing) _outputDevice.Stop();

                // 释放资源
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            if (_audioFile == null) return;
            _audioFile.Dispose();
            _audioFile = null;
        }
        catch (System.Exception ex)
        {
            Log.Error(ex);
        }

    }

    public static void Stop()
    {
        StopCurrentAudio();
    }
}