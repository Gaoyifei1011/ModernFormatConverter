using ModernFormatConverter.Models;
using System.Collections.Generic;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 图片信息
    /// </summary>
    internal class ImageInformation
    {
        internal List<FileInformationInfoModel> BasicPartList { get; } = [];

        internal List<List<FileInformationInfoModel>> ImagePartPageList { get; } = [];

        internal List<FileInformationInfoGroupModel> ExifPartList { get; } = [];

        internal string OverviewInformation { get; set; }
    }
}
