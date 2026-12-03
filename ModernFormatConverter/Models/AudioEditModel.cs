using System;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 音频编辑数据模型
    /// </summary>
    internal class AudioEditModel
    {
        /// <summary>
        /// 起始时间
        /// </summary>
        internal TimeSpan StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        internal TimeSpan EndTime { get; set; }

        /// <summary>
        /// 视频封面文件路径
        /// </summary>
        internal string AudioCoverFilePath { get; set; }
    }
}
