using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 音频转换导航参数
    /// </summary>
    internal class AudioConversionNavigationParameter
    {
        /// <summary>
        /// 音频转换类型
        /// </summary>
        internal AudioConversionTypeKind AudioConversionTypeKind { get; set; }

        /// <summary>
        /// 是否修改全部数据
        /// </summary>
        internal bool IsGlobalSettings { get; set; }

        /// <summary>
        /// 音频转换数据
        /// </summary>
        internal object AudioConversionData { get; set; }
    }
}
