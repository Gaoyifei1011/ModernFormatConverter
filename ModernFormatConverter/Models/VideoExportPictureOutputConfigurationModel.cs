using ModernFormatConverter.Extensions.DataType.Enums;
using System;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频导出图片配置数据模型
    /// </summary>
    internal class VideoExportPictureOutputConfigurationModel
    {
        internal VideoConversionTypeKind VideoConversionTypeKind { get; set; }

        /// <summary>
        /// 保存图片格式
        /// </summary>
        internal string SavePictureFormat { get; set; }

        /// <summary>
        /// 视频导出图片方式：时间点，时间段
        /// </summary>
        internal string VideoExportPictureKind { get; set; }

        /// <summary>
        /// 导出图片方式：时间点对应的时间
        /// </summary>
        internal TimeSpan ExportTime { get; set; }

        /// <summary>
        /// 导出图片方式：时间段起始时间
        /// </summary>
        internal TimeSpan StartTime { get; set; }

        /// <summary>
        /// 导出图片方式：时间段结束时间
        /// </summary>
        internal TimeSpan EndTime { get; set; }

        /// <summary>
        /// 每秒导出图片数量（单位：毫秒）
        /// </summary>
        internal int PictureExportPerSecond { get; set; }

        /// <summary>
        /// 输出文件夹
        /// </summary>
        internal string OutputFolder { get; set; }
    }
}
