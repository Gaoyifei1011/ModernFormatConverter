namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 文本转语音输出配置
    /// </summary>
    internal class TextToAudioOutputConfigurationModel
    {
        /// <summary>
        /// 语音类型
        /// </summary>
        internal string VoiceType { get; set; }

        /// <summary>
        /// 阅读速率
        /// </summary>
        internal int ReadingSpeed { get; set; }

        /// <summary>
        /// 音量
        /// </summary>
        internal int Volume { get; set; }

        /// <summary>
        /// 输出文件夹
        /// </summary>
        internal string OutputFolder { get; set; }
    }
}
