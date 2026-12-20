using System;
using System.Drawing;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频合并文件信息数据模型
    /// </summary>
    internal class VideoConcatFileInfoModel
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
        /// 文件路径
        /// </summary>
        internal string FilePath { get; set; }

        /// <summary>
        /// 屏幕大小
        /// </summary>
        internal Size ScreenSize { get; set; }
    }
}
