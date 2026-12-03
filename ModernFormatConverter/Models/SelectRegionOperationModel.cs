namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 选择区域操作数据模型
    /// </summary>
    internal class SelectRegionOperationModel
    {
        /// <summary>
        /// X 坐标
        /// </summary>
        internal int XCoordinate { get; set; }

        /// <summary>
        /// Y 坐标
        /// </summary>
        internal int YCoordinate { get; set; }

        /// <summary>
        /// 截取宽度
        /// </summary>
        internal int ClipWidth { get; set; }

        /// <summary>
        /// 截取高度
        /// </summary>
        internal int ClipHeight { get; set; }
    }
}
