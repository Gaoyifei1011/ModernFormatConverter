using System.Speech.Synthesis;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 语音类型数据模型
    /// </summary>
    internal class VoiceTypeModel
    {
        /// <summary>
        /// 选中值
        /// </summary>
        internal object SelectedValue { get; set; }

        /// <summary>
        /// 显示值
        /// </summary>
        internal string DisplayMember { get; set; }

        /// <summary>
        /// 语音信息
        /// </summary>
        internal VoiceInfo VoiceInfo { get; set; }
    }
}
