using System.Collections.Generic;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 文件详细信息数据分组模型
    /// </summary>
    internal class FileInformationInfoGroupModel
    {
        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 主页面项目数据列表
        /// </summary>
        public List<FileInformationInfoModel> FileInformationInfoList { get; set; }
    }
}
