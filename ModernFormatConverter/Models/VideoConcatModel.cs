using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频合并数据模型
    /// </summary>
    internal class VideoConcatModel
    {
        /// <summary>
        /// 视频合并文件列表
        /// </summary>
        internal WinRTObservableCollection<VideoConcatFileInfoModel> VideoConcatFileInfoCollection { get; } = [];

        /// <summary>
        /// 视频转换输出配置
        /// </summary>
        internal VideoConversionOutputConfigurationModel VideoConversionOutputConfiguration { get; set; }
    }
}
