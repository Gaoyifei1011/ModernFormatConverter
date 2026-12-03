using ModernFormatConverter.Extensions.DataType.Enums;
using System.ComponentModel;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 硬件加速测试数据模型
    /// </summary>
    internal class HATestModel : INotifyPropertyChanged
    {
        /// <summary>
        /// 硬件加速测试名称
        /// </summary>
        internal string HATestName { get; set; }

        /// <summary>
        /// 硬件加速测试类型
        /// </summary>
        internal HATestKind HATestKind
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HATestKind)));
                }
            }
        }

        /// <summary>
        /// 硬件加速测试结果类型
        /// </summary>
        internal HATestResultKind HATestResultKind
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HATestResultKind)));
                }
            }
        }

        /// <summary>
        /// 硬件加速测试失败原因
        /// </summary>
        internal string HATestFailedReason
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HATestFailedReason)));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
