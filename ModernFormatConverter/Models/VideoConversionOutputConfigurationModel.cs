using System.Windows.Media.Imaging;
using Windows.UI;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频转换输出配置数据类型
    /// </summary>
    internal class VideoConversionOutputConfigurationModel
    {
        #region 视频参数部分

        /// <summary>
        /// 格式转换类型
        /// </summary>
        internal string FormatConversionType { get; set; }

        /// <summary>
        /// 大小限制
        /// </summary>
        internal string SizeLimitation { get; set; }

        /// <summary>
        /// 视频编码
        /// </summary>
        internal string VideoEncoding { get; set; }

        /// <summary>
        /// 屏幕大小
        /// </summary>
        internal string ScreenSize { get; set; }

        /// <summary>
        /// 比特率
        /// </summary>
        internal string VideoBitRate { get; set; }

        /// <summary>
        /// 固定速率系数
        /// </summary>
        internal int CRF { get; set; }

        /// <summary>
        /// 编码选用的 GPU 类型
        /// </summary>
        internal string GPU { get; set; }

        /// <summary>
        /// 每秒帧数
        /// </summary>
        internal string FramePerSecond { get; set; }

        /// <summary>
        /// 宽高比
        /// </summary>
        internal string AspectRatio { get; set; }

        /// <summary>
        /// 二次编码
        /// </summary>
        internal bool SecondaryEncoding { get; set; }

        /// <summary>
        /// 关键帧间隔
        /// </summary>
        internal string KeyFrameInterval { get; set; }

        /// <summary>
        /// 反交错
        /// </summary>
        internal bool DeInterlace { get; set; }

        /// <summary>
        /// 倍速播放速度
        /// </summary>
        internal double SpeedPlayback { get; set; }

        /// <summary>
        /// 倒放视频
        /// </summary>
        internal bool ReverseVideo { get; set; }

        /// <summary>
        /// 旋转角度
        /// </summary>
        internal Rotation Rotation { get; set; }

        /// <summary>
        /// 镜像反转
        /// </summary>
        internal bool MirrorReversal { get; set; }

        /// <summary>
        /// 淡入效果
        /// </summary>
        internal string VideoFadeInEffect { get; set; }

        /// <summary>
        /// 淡出效果
        /// </summary>
        internal string VideoFadeOutEffect { get; set; }

        /// <summary>
        /// 输出文件夹
        /// </summary>
        internal string OutputFolder { get; set; }

        #endregion 视频参数部分

        #region 音频参数部分

        /// <summary>
        /// 音频编码
        /// </summary>
        internal string AudioEncoding { get; set; }

        /// <summary>
        /// 采样率
        /// </summary>
        internal string SamplingRate { get; set; }

        /// <summary>
        /// 比特率
        /// </summary>
        internal string AudioBitRate { get; set; }

        /// <summary>
        /// 声道
        /// </summary>
        internal string SoundTrack { get; set; }

        /// <summary>
        /// 关闭音效
        /// </summary>
        internal bool CloseSoundEffect { get; set; }

        /// <summary>
        /// 音量
        /// </summary>
        internal string Volume { get; set; }

        /// <summary>
        /// 保留所有源输入流
        /// </summary>
        internal bool PreserveAllSourceInputAudioStream { get; set; }

        /// <summary>
        /// 淡入效果
        /// </summary>
        internal string AudioFadeInEffect { get; set; }

        /// <summary>
        /// 淡出效果
        /// </summary>
        internal string AudioFadeOutEffect { get; set; }

        /// <summary>
        /// 回声
        /// </summary>
        internal bool Echo { get; set; }

        /// <summary>
        /// 降噪
        /// </summary>
        internal bool DeNoise { get; set; }

        /// <summary>
        /// 反向
        /// </summary>
        internal bool Reverse { get; set; }

        #endregion 音频参数部分

        #region 字幕参数部分

        /// <summary>
        /// 保留所有源输入流
        /// </summary>
        internal bool PreserveAllSourceInputSubtitleStream { get; set; }

        /// <summary>
        /// 附加字幕路径
        /// </summary>
        internal string AdditionalSubtitlePath { get; set; }

        /// <summary>
        /// 字幕嵌入类型
        /// </summary>
        internal string SubtitleNestType { get; set; }

        /// <summary>
        /// 字体名称
        /// </summary>
        internal string FontName { get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        internal int FontSize { get; set; }

        /// <summary>
        /// 字体颜色
        /// </summary>
        internal Color? FontColor { get; set; }

        /// <summary>
        /// 字体边框风格
        /// </summary>
        internal string FontBorderStyle { get; set; }

        /// <summary>
        /// 轮廓线大小
        /// </summary>
        internal int CounterLineSize { get; set; }

        /// <summary>
        /// 轮廓线颜色
        /// </summary>
        internal Color? CounterLineColor { get; set; }

        /// <summary>
        /// 阴影大小
        /// </summary>
        internal int ShadowSize { get; set; }

        #endregion 字幕参数部分
    }
}
