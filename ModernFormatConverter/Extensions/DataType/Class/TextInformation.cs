using ModernFormatConverter.Models;
using System.Collections.Generic;

namespace ModernFormatConverter.Extensions.DataType.Class
{
    /// <summary>
    /// 文本信息
    /// </summary>
    internal class TextInformation
    {
        internal List<FileInformationInfoModel> TextPartList { get; } = [];

        internal string OverviewInformation { get; set; }
    }
}
