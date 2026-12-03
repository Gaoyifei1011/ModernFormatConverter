using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频分离数据模型
    /// </summary>
    internal class VideoSeparationModel
    {
        internal WinRTObservableCollection<VideoSeparationFileModel> VideoSeparationFileCollection { get; } = [];
    }
}
