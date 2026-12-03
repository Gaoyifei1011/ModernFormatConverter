namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 音频转换输出配置数据类型
    /// </summary>
    internal class AudioConversionOutputConfigurationModel
    {
        #region 音频参数部分

        /// <summary>
        /// 格式转换类型
        /// </summary>
        internal string FormatConversionType { get; set; }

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
        /// 音量
        /// </summary>
        internal string Volume { get; set; }

        /// <summary>
        /// 可变采样率
        /// </summary>
        internal string VariableBitRate { get; set; }

        /// <summary>
        /// 采样格式
        /// </summary>
        internal string SamplingFormat { get; set; }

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

        /// <summary>
        /// 输出文件夹
        /// </summary>
        internal string OutputFolder { get; set; }

        #endregion 音频参数部分
    }
}
