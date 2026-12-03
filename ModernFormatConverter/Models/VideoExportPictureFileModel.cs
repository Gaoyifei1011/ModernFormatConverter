using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频导出图片数据模型
    /// </summary>
    internal class VideoExportPictureFileModel : INotifyPropertyChanged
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
        /// 视频持续时间
        /// </summary>
        internal TimeSpan Duration { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        internal string FilePath { get; set; }

        /// <summary>
        /// 屏幕高度
        /// </summary>
        internal string ScreenSizeHeight { get; set; }

        /// <summary>
        /// 屏幕宽度
        /// </summary>
        internal string ScreenSizeWidth { get; set; }

        /// <summary>
        /// 视频导出图片输出配置
        /// </summary>
        internal VideoExportPictureOutputConfigurationModel VideoExportPictureOutputConfiguration { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
