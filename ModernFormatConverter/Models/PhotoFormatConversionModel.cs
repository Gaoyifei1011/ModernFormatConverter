using ModernFormatConverter.Extensions.DataType.Class;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 图片格式转换数据模型
    /// </summary>
    internal class PhotoFormatConversionModel
    {
        internal WinRTObservableCollection<PhotoFormatConversionFileModel> PhotoFormatConversionFileCollection { get; } = [];
    }
}
