using System;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 音频合并文件数据模型
    /// </summary>
    internal class AudioConcatFileModel
    {
        /// <summary>
        /// 文件名称
        /// </summary>
        internal string FileName { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        internal long FileSize { get; set; }

        /// <summary>
        /// 视频持续时间
        /// </summary>
        internal TimeSpan Duration { get; set; }

        /// <summary>
        /// 通道
        /// </summary>
        internal string Channel { get; set; }

        /// <summary>
        /// 采样率
        /// </summary>
        internal string SamplingRate { get; set; }

        /// <summary>
        /// 比特率
        /// </summary>
        internal string BitRate { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        internal string FilePath { get; set; }

        /// <summary>
        /// 视频转换输出配置
        /// </summary>
        internal AudioConversionOutputConfigurationModel AudioConversionOutputConfiguration { get; set; }
    }
}
