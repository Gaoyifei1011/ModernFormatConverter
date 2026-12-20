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
    }
}
