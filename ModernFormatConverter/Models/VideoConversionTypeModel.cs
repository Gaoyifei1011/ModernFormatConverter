using Microsoft.UI.Xaml.Controls;
using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频转换类型数据模型
    /// </summary>
    internal class VideoConversionTypeModel
    {
        /// <summary>
        /// 视频转换类型名称
        /// </summary>
        internal string VideoConversionType { get; set; }

        /// <summary>
        /// 视频转换类型图标
        /// </summary>
        internal IconSource VideoConversionIcon { get; set; }

        /// <summary>
        /// 视频转换类型
        /// </summary>
        internal VideoConversionTypeKind VideoConversionTypeKind { get; set; }

        /// <summary>
        /// 视频格式转换数据模型（仅用于视频格式转换）
        /// </summary>
        internal VideoFormatConversionModel VideoFormatConversion { get; set; }

        /// <summary>
        /// 视频合并数据模型（仅用于视频合并）
        /// </summary>
        internal VideoConcatModel VideoConcat { get; set; }

        /// <summary>
        /// 视频混流数据模型（仅用于视频混流）
        /// </summary>
        internal VideoMixedFlowModel VideoMixedFlow { get; set; }

        /// <summary>
        /// 视频分离数据模型（仅用于视频分离）
        /// </summary>
        internal VideoSeparationModel VideoSeparation { get; set; }

        /// <summary>
        /// 视频导出图片数据模型（仅用于视频导出图片）
        /// </summary>
        internal VideoExportPictureModel VideoExportPicture { get; set; }
    }
}
