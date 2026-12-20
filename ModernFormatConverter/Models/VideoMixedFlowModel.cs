using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频混流所有数据模型（包含视频、音频、字幕部分）
    /// </summary>
    internal class VideoMixedFlowModel : INotifyPropertyChanged
    {
        internal bool IsVideoPartFileExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(IsVideoPartFileExisted)));
                }
            }
        }

        /// <summary>
        /// 视频文件部分
        /// </summary>
        internal VideoMixedFlowVideoPartModel VideoPartFile
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(VideoPartFile)));
                }
            }
        }

        internal bool IsAudioPartFileExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(IsAudioPartFileExisted)));
                }
            }
        }

        /// <summary>
        /// 音频文件部分
        /// </summary>
        internal VideoMixedFlowAudioPartModel AudioPartFile
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(AudioPartFile)));
                }
            }
        }

        internal bool IsSubtitlePartFileExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(IsSubtitlePartFileExisted)));
                }
            }
        }

        /// <summary>
        /// 字幕文件部分
        /// </summary>
        internal VideoMixedFlowSubtitlePartModel SubtitlePartFile
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new(nameof(SubtitlePartFile)));
                }
            }
        }

        /// <summary>
        /// 视频转换输出配置
        /// </summary>
        internal VideoConversionOutputConfigurationModel VideoConversionOutputConfiguration { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
