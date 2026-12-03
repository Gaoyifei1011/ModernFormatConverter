using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 图片转换导航参数
    /// </summary>
    internal class PhotoConversionNavigationParameter
    {
        /// <summary>
        /// 图片转换类型
        /// </summary>
        internal PhotoConversionTypeKind PhotoConversionTypeKind { get; set; }

        /// <summary>
        /// 是否修改全部数据
        /// </summary>
        internal bool IsGlobalSettings { get; set; }

        /// <summary>
        /// 图片转换数据
        /// </summary>
        internal object PhotoConversionData { get; set; }
    }
}
