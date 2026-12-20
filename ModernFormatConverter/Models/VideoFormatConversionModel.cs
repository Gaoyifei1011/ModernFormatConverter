using Microsoft.UI.Xaml.Media;
using System;
using System.ComponentModel;
using System.Drawing;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 视频格式转换数据模型
    /// </summary>
    internal class VideoFormatConversionModel : INotifyPropertyChanged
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
        /// 屏幕大小
        /// </summary>
        internal Size ScreenSize { get; set; }

        /// <summary>
        /// 视频编辑
        /// </summary>
        internal VideoEditModel VideoEdit { get; set; }

        /// <summary>
        /// 视频转换输出配置
        /// </summary>
        internal VideoConversionOutputConfigurationModel VideoConversionOutputConfiguration { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
