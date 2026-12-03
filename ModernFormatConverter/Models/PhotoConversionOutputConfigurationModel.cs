using ModernFormatConverter.Extensions.DataType.Enums;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 图片转换输出配置数据类型
    /// </summary>
    internal class PhotoConversionOutputConfigurationModel
    {
        #region 图片参数部分

        /// <summary>
        /// 格式转换类型
        /// </summary>
        internal string FormatConversionType { get; set; }

        /// <summary>
        /// 裁剪图片
        /// </summary>
        internal bool IsImageCropped { get; set; }

        /// <summary>
        /// 图片宽度
        /// </summary>
        internal int ImageWidth { get; set; }

        /// <summary>
        /// 图片高度
        /// </summary>
        internal int ImageHeight { get; set; }

        /// <summary>
        /// 裁剪图片：X 坐标
        /// </summary>
        internal int XCoordinate { get; set; }

        /// <summary>
        /// 裁剪图片：Y 坐标
        /// </summary>
        internal int YCoordinate { get; set; }

        /// <summary>
        /// 裁剪后的宽度
        /// </summary>
        internal int ClipWidth { get; set; }

        /// <summary>
        /// 裁剪后的高度
        /// </summary>
        internal int ClipHeight { get; set; }

        /// <summary>
        /// 调整图片
        /// </summary>
        internal bool AdjustPhoto { get; set; }

        /// <summary>
        /// 对比度
        /// </summary>
        internal double ContrastRatio { get; set; }

        /// <summary>
        /// 亮度
        /// </summary>
        internal double Brightness { get; set; }

        /// <summary>
        /// 饱和度
        /// </summary>
        internal double Saturation { get; set; }

        /// <summary>
        /// 色温
        /// </summary>
        internal double ColorTemperature { get; set; }

        /// <summary>
        /// 色调
        /// </summary>
        internal double Hue { get; set; }

        /// <summary>
        /// 模糊
        /// </summary>
        internal double Blur { get; set; }

        /// <summary>
        /// 灰度
        /// </summary>
        internal bool GrayScale { get; set; }

        /// <summary>
        /// 反相
        /// </summary>
        internal bool Reversal { get; set; }

        /// <summary>
        /// 输出文件夹
        /// </summary>
        internal string OutputFolder { get; set; }

        #endregion 图片参数部分
    }
}
