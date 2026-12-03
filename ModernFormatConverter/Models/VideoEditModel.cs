using System;
using System.Collections.Generic;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频编辑数据模型
    /// </summary>
    internal class VideoEditModel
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
        /// 选中区域操作类型
        /// </summary>
        internal string SelectRegionOperation { get; set; }

        internal List<SelectRegionOperationModel> SelectRegionOperationList { get; } = [];

        /// <summary>
        /// 视频封面文件路径
        /// </summary>
        internal string VideoCoverFilePath { get; set; }
    }
}
