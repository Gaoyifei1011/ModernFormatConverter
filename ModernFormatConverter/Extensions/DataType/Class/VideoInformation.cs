using ModernFormatConverter.Models;
using System.Collections.Generic;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 视频信息类型
    /// </summary>
    internal class VideoInformation
    {
        internal List<FileInformationInfoModel> BasicPartList { get; } = [];

        internal List<List<FileInformationInfoModel>> VideoPartPageList { get; } = [];

        internal List<List<FileInformationInfoModel>> AudioPartPageList { get; } = [];

        internal List<List<FileInformationInfoModel>> TextPartPageList { get; } = [];

        internal string OverviewInformation { get; set; }
    }
}
