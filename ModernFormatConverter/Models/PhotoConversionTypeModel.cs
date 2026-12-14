using Microsoft.UI.Xaml.Controls;
using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 图片转换类型数据模型
    /// </summary>
    internal class PhotoConversionTypeModel
    {
        /// <summary>
        /// 图片转换类型名称
        /// </summary>
        internal string PhotoConversionType { get; set; }

        /// <summary>
        /// 图片转换类型图标
        /// </summary>
        internal IconSource PhotoConversionIcon { get; set; }

        /// <summary>
        /// 图片转换类型
        /// </summary>
        internal PhotoConversionTypeKind PhotoConversionTypeKind { get; set; }

        /// <summary>
        /// 图片格式转换数据类型（仅用于图片格式转换）
        /// </summary>
        internal PhotoFormatConversionModel PhotoFormatConversion { get; set; }
    }
}
