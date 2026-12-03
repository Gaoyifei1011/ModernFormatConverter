using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 视频转换导航参数
    /// </summary>
    internal class VideoConversionNavigationParameter
    {
        /// <summary>
        /// 视频转换类型
        /// </summary>
        internal VideoConversionTypeKind VideoConversionTypeKind { get; set; }

        /// <summary>
        /// 是否修改全部数据
        /// </summary>
        internal bool IsGlobalSettings { get; set; }

        /// <summary>
        /// 视频转换数据
        /// </summary>
        internal object VideoConversionData { get; set; }
    }
}
