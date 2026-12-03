using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 音频格式转换数据模型
    /// </summary>
    internal class AudioFormatConversionModel
    {
        internal WinRTObservableCollection<AudioFormatConversionFileModel> AudioFormatConversionFileCollection { get; } = [];
    }
}
