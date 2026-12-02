using ModernFormatConverter.Models;
using System.Collections.Generic;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 音频信息
    /// </summary>
    internal class AudioInformation
    {
        internal List<FileInformationInfoModel> BasicPartList { get; } = [];

        internal List<List<FileInformationInfoModel>> AudioPartPageList { get; } = [];

        internal string OverviewInformation { get; set; }
    }
}
