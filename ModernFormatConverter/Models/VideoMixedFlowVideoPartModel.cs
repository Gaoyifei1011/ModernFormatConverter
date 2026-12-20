using Microsoft.UI.Xaml.Media;
using System.ComponentModel;
using System.Drawing;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频混流文件视频部分——文件数据模型
    /// </summary>
    internal class VideoMixedFlowVideoPartModel : INotifyPropertyChanged
    {
        /// <summary>
        /// 文件缩略图
        /// </summary>
        internal ImageSource FileThumbnailSource
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(FileThumbnailSource)));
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

        /// <summary>
        /// 视频持续时间
        /// </summary>
        internal string Duration { get; set; }

        /// <summary>
        /// 屏幕大小
        /// </summary>
        internal Size ScreenSize { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
