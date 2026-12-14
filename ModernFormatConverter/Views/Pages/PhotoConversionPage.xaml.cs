using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using ModernFormatConverter.Extensions.DataType.Class;
using ModernFormatConverter.Services.Root;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

// 抑制 CA1806，CA1822，IDE0060 警告
#pragma warning disable CA1806,CA1822,IDE0060

namespace ModernFormatConverter.Views.Pages
{
    /// <summary>
    /// 图片转换页面
    /// </summary>
    internal sealed partial class PhotoConversionPage : Page
    {
        #region 第一部分：常量、资源与状态字段

        private readonly string OutputConfigurationString = ResourceService.PhotoConversionResource.GetString("OutputConfiguration");
        private readonly string PhotoListString = ResourceService.PhotoConversionResource.GetString("PhotoList");

        #endregion 第一部分：常量、资源与状态字段

        #region 第二部分：属性、列表与事件

        internal List<Type> PageList { get; } = [typeof(PhotoListPage), typeof(PhotoConversionOutputConfigurationPage)];

        internal WinRTObservableCollection<DictionaryEntry> BreadcrumbBarCollection { get; } = [];

        #endregion 第二部分：属性、列表与事件

        #region 第三部分：构造函数

        internal PhotoConversionPage()
        {
            InitializeComponent();
        }

        #endregion 第三部分：构造函数

        #region 第四部分：父类虚方法重写

        /// <summary>
        /// 导航到该页面触发的事件
        /// </summary>
        protected override void OnNavigatedTo(NavigationEventArgs args)
        {
            base.OnNavigatedTo(args);
            PhotoConversionFrame.ContentTransitions = SuppressNavigationTransitionCollection;

            // 第一次导航
            if (GetCurrentPageType() is null)
            {
                NavigateTo(PageList[0], null, null);
            }
        }

        #endregion 第四部分：父类虚方法重写

        #region 第五部分：挂载事件处理

        /// <summary>
        /// 单击痕迹栏条目时发生的事件
        /// </summary>
        private void OnItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            if (args.Item is DictionaryEntry breadcrumbBarItem && BreadcrumbBarCollection.Count is 2 && Equals(breadcrumbBarItem.Key, BreadcrumbBarCollection[0].Key))
            {
                NavigateTo(PageList[0], null, false);
            }
        }

        /// <summary>
        /// 导航完成后发生的事件
        /// </summary>
        private void OnNavigated(object sender, NavigationEventArgs args)
        {
            if (BreadcrumbBarCollection.Count is 0 && Equals(GetCurrentPageType(), PageList[0]))
            {
                BreadcrumbBarCollection.Add(new DictionaryEntry
                {
                    Key = "PhotoList",
                    Value = PhotoListString
                });
            }
            else if (BreadcrumbBarCollection.Count is 1 && Equals(GetCurrentPageType(), PageList[1]))
            {
                BreadcrumbBarCollection.Add(new DictionaryEntry()
                {
                    Key = "OutputConfiguration",
                    Value = OutputConfigurationString
                });
            }
            else if (BreadcrumbBarCollection.Count is 2 && Equals(GetCurrentPageType(), PageList[0]))
            {
                BreadcrumbBarCollection.RemoveAt(1);
            }
        }

        /// <summary>
        /// 导航失败后发生的事件
        /// </summary>
        private void OnNavigationFailed(object sender, NavigationFailedEventArgs args)
        {
            args.Handled = true;
        }

        #endregion 第五部分：挂载事件处理

        #region 第六部分：数据操作与业务逻辑

        /// <summary>
        /// 页面向前导航
        /// </summary>
        internal void NavigateTo(Type navigationPageType, object parameter = null, bool? slideDirection = null)
        {
            try
            {
                PhotoConversionFrame.ContentTransitions = slideDirection.HasValue ? slideDirection.Value ? RightSlideNavigationTransitionCollection : LeftSlideNavigationTransitionCollection : SuppressNavigationTransitionCollection;

                // 导航到该项目对应的页面
                PhotoConversionFrame.Navigate(navigationPageType, parameter);
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(PhotoConversionPage), nameof(NavigateTo), 1, e);
            }
        }

        /// <summary>
        /// 获取当前导航到的页
        /// </summary>
        internal Type GetCurrentPageType()
        {
            return PhotoConversionFrame.CurrentSourcePageType;
        }

        /// <summary>
        /// 获取当前导航控件内容对应的页面
        /// </summary>
        internal object GetFrameContent()
        {
            return PhotoConversionFrame.Content;
        }

        #endregion 第六部分：数据操作与业务逻辑
    }
}
