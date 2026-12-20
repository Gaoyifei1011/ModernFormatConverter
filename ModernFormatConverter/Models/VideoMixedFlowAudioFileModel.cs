using Microsoft.UI.Xaml.Media;
using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频混流文件音频部分——文件数据模型
    /// </summary>
    internal class VideoMixedFlowAudioPartModel : INotifyPropertyChanged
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

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
