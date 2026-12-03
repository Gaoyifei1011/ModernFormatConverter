using Microsoft.UI.Xaml.Media.Imaging;
using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 图片格式转换文件数据模型
    /// </summary>
    internal class PhotoFormatConversionFileModel : INotifyPropertyChanged
    {
        /// <summary>
        /// 文件缩略图
        /// </summary>
        private BitmapSource _fileThumbnailSource;

        internal BitmapSource FileThumbnailSource
        {
            get { return _fileThumbnailSource; }

            set
            {
                if (!Equals(_fileThumbnailSource, value))
                {
                    _fileThumbnailSource = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileThumbnailSource)));
                }
            }
        }

        /// <summary>
        /// 文件名称
        /// </summary>
        internal string FileName { get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        internal long FileSize { get; set; }

        /// <summary>
        /// 图片高度
        /// </summary>
        internal int ImageHeight { get; set; }

        /// <summary>
        /// 图片宽度
        /// </summary>
        internal int ImageWidth { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        internal string FilePath { get; set; }

        /// <summary>
        /// 图片转换输出配置
        /// </summary>
        internal PhotoConversionOutputConfigurationModel PhotoConversionOutputConfiguration { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
