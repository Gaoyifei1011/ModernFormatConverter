using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频格式转换数据模型
    /// </summary>
    internal class VideoFormatConversionModel
    {
        internal WinRTObservableCollection<VideoFormatConversionFileModel> VideoFormatConversionFileCollection { get; } = [];
    }
}
