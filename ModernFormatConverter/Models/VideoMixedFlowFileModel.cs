using Microsoft.UI.Xaml.Media.Imaging;
using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频混流文件数据模型
    /// </summary>
    internal class VideoMixedFlowFileModel : INotifyPropertyChanged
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
        internal string FileSize { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        internal string FilePath { get; set; }

        #region 视频，音频部分

        /// <summary>
        /// 视频持续时间
        /// </summary>
        internal string Duration { get; set; }

        #endregion 视频，音频部分

        #region 视频部分

        /// <summary>
        /// 屏幕高度
        /// </summary>
        internal string ScreenSizeHeight { get; set; }

        /// <summary>
        /// 屏幕宽度
        /// </summary>
        internal string ScreenSizeWidth { get; set; }

        #endregion 视频部分

        #region 音频部分

        /// <summary>
        /// 通道
        /// </summary>
        internal string Channel { get; set; }

        /// <summary>
        /// 采样率
        /// </summary>
        internal string SamplingRate { get; set; }

        /// <summary>
        /// 比特率
        /// </summary>
        internal string BitRate { get; set; }

        #endregion 音频部分

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
