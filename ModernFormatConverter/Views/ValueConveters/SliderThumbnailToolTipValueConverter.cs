using Microsoft.UI.Xaml.Data;
using System;

// 抑制 CA1806 警告
#pragma warning disable CA1806

namespace ModernFormatConverter.Views.ValueConveters
{
    /// <summary>
    /// 滑动条数字格式化显示
    /// </summary>
    internal class SliderThumbnailToolTipValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is double doubleValue ? doubleValue.ToString("0.####") : 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return null;
        }
    }
}
