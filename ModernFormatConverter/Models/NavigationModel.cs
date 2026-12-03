using Microsoft.UI.Xaml.Controls;
using System;

namespace ModernFormatConverter.Models
{
    /// <summary>
    /// 页面导航数据模型
    /// </summary>
    internal sealed class NavigationModel
    {
        /// <summary>
        /// 页面导航标签
        /// </summary>
        internal string NavigationTag { get; set; }

        /// <summary>
        /// 页面导航子标签中对应的父标签
        /// </summary>
        internal string ParentTag { get; set; }

        /// <summary>
        /// 页面导航控件中项的容器
        /// </summary>
        internal NavigationViewItem NavigationItem { get; set; }

        /// <summary>
        /// 页面导航类型
        /// </summary>
        internal Type NavigationPage { get; set; }
    }
}
