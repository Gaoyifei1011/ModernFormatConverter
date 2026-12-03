using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频导出图片数据模型
    /// </summary>
    internal class VideoExportPictureModel
    {
        /// <summary>
        /// 视频导出图片列表
        /// </summary>
        internal WinRTObservableCollection<VideoExportPictureFileModel> VideoExportPictureFileCollection { get; } = [];
    }
}
