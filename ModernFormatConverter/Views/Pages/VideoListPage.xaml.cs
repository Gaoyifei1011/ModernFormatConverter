using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using ModernFormatConverter.Extensions.DataType.Class;
using ModernFormatConverter.Extensions.DataType.Enums;
using ModernFormatConverter.Helpers.Root;
using ModernFormatConverter.Models;
using ModernFormatConverter.Services.Root;
using ModernFormatConverter.Views.Windows;
using ModernFormatConverter.WindowsAPI.ComTypes;
using ModernFormatConverter.WindowsAPI.PInvoke.MediaInfo;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

// 抑制 CA1806，CA1822，IDE0060 警告
#pragma warning disable CA1806,CA1822,IDE0060

namespace ModernFormatConverter.Views.Pages
{
    /// <summary>
    /// 视频列表页面
    /// </summary>
    internal sealed partial class VideoListPage : Page, INotifyPropertyChanged
    {
        #region 第一部分：常量、资源与状态字段

        private readonly string NoFolderString = ResourceService.VideoListResource.GetString("NoFolder");
        private readonly string NoMultiFileString = ResourceService.VideoListResource.GetString("NoMultiFile");
        private readonly string NotSupportString = ResourceService.VideoListResource.GetString("NotSupport");
        private readonly string SelectFileString = ResourceService.VideoListResource.GetString("SelectFile");
        private readonly string SelectFolderString = ResourceService.VideoListResource.GetString("SelectFolder");
        private readonly string VideoConcatString = ResourceService.VideoListResource.GetString("VideoConcat");
        private readonly string VideoConcatDragOverContentString = ResourceService.VideoListResource.GetString("VideoConcatDragOverContent");
        private readonly string VideoExportPictureString = ResourceService.VideoListResource.GetString("VideoExportPicture");
        private readonly string VideoExportPictureDragOverContentString = ResourceService.VideoListResource.GetString("VideoExportPictureDragOverContent");
        private readonly string VideoFormatConversionString = ResourceService.VideoListResource.GetString("VideoFormatConversion");
        private readonly string VideoFormatConversionDragOverContentString = ResourceService.VideoListResource.GetString("VideoFormatConversionDragOverContent");
        private readonly string VideoMixedFlowString = ResourceService.VideoListResource.GetString("VideoMixedFlow");
        private readonly string VideoMixedFlowAudioDragOverContentString = ResourceService.VideoListResource.GetString("VideoMixedFlowAudioDragOverContent");
        private readonly string VideoMixedFlowSubtitleDragOverContentString = ResourceService.VideoListResource.GetString("VideoMixedFlowSubtitleDragOverContent");
        private readonly string VideoMixedFlowVideoDragOverContentString = ResourceService.VideoListResource.GetString("VideoMixedFlowVideoDragOverContent");
        private readonly string VideoSeparationString = ResourceService.VideoListResource.GetString("VideoSeparation");
        private readonly string VideoSeparationDragOverContentString = ResourceService.VideoListResource.GetString("VideoSeparationDragOverContent");
        private readonly SynchronizationContext synchronizationContext = SynchronizationContext.Current;
        private readonly global::Windows.UI.Color accentColor = (global::Windows.UI.Color)Microsoft.UI.Xaml.Application.Current.Resources["SystemAccentColor"];
        private VideoConversionOutputConfigurationModel initialVideoConversionOutputConfiguration;
        private VideoExportPictureOutputConfigurationModel initialVideoExportPictureOutputConfiguration;
        private VideoEditModel initialVideoEdit;

        #endregion 第一部分：常量、资源与状态字段

        #region 第二部分：属性、集合与事件

        private VideoConversionTypeModel SelectedConversionType
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedConversionType)));
                }
            }
        }

        private bool IsGettingFileInformation
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsGettingFileInformation)));
                }
            }
        }

        private string SelectedSortRule
        {
            get;

            set
            {
                if (!string.Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedSortRule)));
                }
            }
        }

        private bool SortWay
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SortWay)));
                }
            }
        }

        private VideoConcatModel VideoConcat { get; set; }

        private VideoMixedFlowModel VideoMixedFlow { get; set; }

        private StringCollection SortRuleCollection { get; } = ["NotSort", "SortByFileName", "SortByFileSize", "SortByDuration"];

        private List<VideoConversionTypeModel> VideoConversionTypeTabList { get; } = [];

        private WinRTObservableCollection<VideoFormatConversionModel> VideoFormatConversionCollection { get; } = [];

        private WinRTObservableCollection<VideoSeparationModel> VideoSeparationCollection { get; } = [];

        private WinRTObservableCollection<VideoExportPictureModel> VideoExportPictureCollection { get; } = [];

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion 第二部分：属性、集合与事件

        #region 第三部分：构造函数

        internal VideoListPage()
        {
            InitializeComponent();
            InitializeData();
        }

        #endregion 第三部分：构造函数

        #region 第四部分：命令调用处理

        /// <summary>
        /// 移除选中项
        /// </summary>
        private void OnRemoveExecuteRequested(object sender, ExecuteRequestedEventArgs args)
        {
            if (SelectedConversionType is not null)
            {
                // 视频格式转换
                if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
                {
                    if (args.Parameter is VideoFormatConversionModel videoFormatConversion)
                    {
                        VideoFormatConversionCollection.Remove(videoFormatConversion);
                    }
                }
                // 视频合并
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
                {
                    if (args.Parameter is VideoConcatFileInfoModel videoConcatFileInfo && VideoConcat is not null)
                    {
                        VideoConcat.VideoConcatFileInfoCollection.Remove(videoConcatFileInfo);
                    }
                }
                // 视频分离
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
                {
                    if (args.Parameter is VideoSeparationModel videoSeparation)
                    {
                        VideoSeparationCollection.Remove(videoSeparation);
                    }
                }
                // 视频导出图片
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
                {
                    if (args.Parameter is VideoExportPictureModel videoExportPicture)
                    {
                        VideoExportPictureCollection.Remove(videoExportPicture);
                    }
                }
            }
        }

        /// <summary>
        /// 配置选中项转换参数
        /// </summary>
        private async void OnOutputConfigurationExecuteRequested(object sender, ExecuteRequestedEventArgs args)
        {
            if (MainWindow.Current.GetFrameContent() is VideoConversionPage videoConversionPage)
            {
                // 视频格式转换
                if (args.Parameter is VideoFormatConversionModel videoFormatConversion && videoFormatConversion.VideoConversionOutputConfiguration is not null)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[2], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoFormatConversion,
                        IsGlobalSettings = false,
                        VideoConversionData = videoFormatConversion
                    }, true);
                }
                // 视频导出图片
                else if (args.Parameter is VideoExportPictureModel videoExportPicture && videoExportPicture.VideoExportPictureOutputConfiguration is not null)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[3], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoExportPicture,
                        IsGlobalSettings = false,
                        VideoConversionData = videoExportPicture
                    }, true);
                }
            }
        }

        /// <summary>
        /// 视频编辑
        /// </summary>
        private async void OnVideoEditExecuteRequested(object sender, ExecuteRequestedEventArgs args)
        {
            if (MainWindow.Current.GetFrameContent() is VideoConversionPage videoConversionPage && args.Parameter is VideoFormatConversionModel videoFormatConversion && videoFormatConversion.VideoEdit is not null)
            {
                videoConversionPage.NavigateTo(videoConversionPage.PageCollection[1], videoFormatConversion, true);
            }
        }

        #endregion 第四部分：命令调用处理

        #region 第五部分：挂载事件处理

        /// <summary>
        /// 视频转换选择器栏选中项发生变化时触发的事件
        /// </summary>
        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            if (sender is TabView tabView && !Equals(SelectedConversionType, tabView.SelectedItem))
            {
                SelectedConversionType = tabView.SelectedItem is VideoConversionTypeModel videoConversionType ? videoConversionType : null;
            }
        }

        /// <summary>
        /// 设置拖动的数据的可视表示形式
        /// </summary>
        private async void OnVideoListDragEnter(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();

            try
            {
                if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count > 0)
                {
                    bool containsFolder = fileCollection.Any(Directory.Exists);

                    if (containsFolder)
                    {
                        args.AcceptedOperation = DataPackageOperation.None;
                        args.DragUIOverride.IsCaptionVisible = true;
                        args.DragUIOverride.IsContentVisible = false;
                        args.DragUIOverride.IsGlyphVisible = true;
                        args.DragUIOverride.Caption = NoFolderString;
                    }
                    else
                    {
                        if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoFormatConversionDragOverContentString;
                        }
                        else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoConcatDragOverContentString;
                        }
                        else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoSeparationDragOverContentString;
                        }
                        else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoExportPictureDragOverContentString;
                        }
                        else
                        {
                            args.AcceptedOperation = DataPackageOperation.None;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = NotSupportString;
                        }
                    }
                }
                else
                {
                    args.AcceptedOperation = DataPackageOperation.None;
                    args.DragUIOverride.IsCaptionVisible = true;
                    args.DragUIOverride.IsContentVisible = false;
                    args.DragUIOverride.IsGlyphVisible = true;
                    args.DragUIOverride.Caption = NotSupportString;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(OnVideoListDragEnter), 1, e);
            }
            finally
            {
                args.Handled = true;
                dragOperationDeferral.Complete();
            }
        }

        /// <summary>
        /// 设置拖动的视频混流数据视频部分的可视表示形式
        /// </summary>
        private async void OnVideoMixedFlowVideoPartDragEnter(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();

            try
            {
                if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count > 0)
                {
                    bool containsFolder = fileCollection.Any(Directory.Exists);

                    if (containsFolder)
                    {
                        args.AcceptedOperation = DataPackageOperation.None;
                        args.DragUIOverride.IsCaptionVisible = true;
                        args.DragUIOverride.IsContentVisible = false;
                        args.DragUIOverride.IsGlyphVisible = true;
                        args.DragUIOverride.Caption = NoFolderString;
                    }
                    else
                    {
                        if (fileCollection.Count is 1)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoMixedFlowVideoDragOverContentString;
                        }
                        else
                        {
                            args.AcceptedOperation = DataPackageOperation.None;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = NoMultiFileString;
                        }
                    }
                }
                else
                {
                    args.AcceptedOperation = DataPackageOperation.None;
                    args.DragUIOverride.IsCaptionVisible = true;
                    args.DragUIOverride.IsContentVisible = false;
                    args.DragUIOverride.IsGlyphVisible = true;
                    args.DragUIOverride.Caption = NotSupportString;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(OnVideoMixedFlowVideoPartDragEnter), 1, e);
            }
            finally
            {
                args.Handled = true;
                dragOperationDeferral.Complete();
            }
        }

        /// <summary>
        /// 设置拖动的视频混流数据音频部分的可视表示形式
        /// </summary>
        private async void OnVideoMixedFlowAudioPartDragEnter(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();

            try
            {
                if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count > 0)
                {
                    bool containsFolder = fileCollection.Any(Directory.Exists);

                    if (containsFolder)
                    {
                        args.AcceptedOperation = DataPackageOperation.None;
                        args.DragUIOverride.IsCaptionVisible = true;
                        args.DragUIOverride.IsContentVisible = false;
                        args.DragUIOverride.IsGlyphVisible = true;
                        args.DragUIOverride.Caption = NoFolderString;
                    }
                    else
                    {
                        if (fileCollection.Count is 1)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoMixedFlowAudioDragOverContentString;
                        }
                        else
                        {
                            args.AcceptedOperation = DataPackageOperation.None;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = NoMultiFileString;
                        }
                    }
                }
                else
                {
                    args.AcceptedOperation = DataPackageOperation.None;
                    args.DragUIOverride.IsCaptionVisible = true;
                    args.DragUIOverride.IsContentVisible = false;
                    args.DragUIOverride.IsGlyphVisible = true;
                    args.DragUIOverride.Caption = NotSupportString;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(OnVideoMixedFlowAudioPartDragEnter), 1, e);
            }
            finally
            {
                args.Handled = true;
                dragOperationDeferral.Complete();
            }
        }

        /// <summary>
        /// 设置拖动的视频混流数据字幕部分的可视表示形式
        /// </summary>
        private async void OnVideoMixedFlowSubtitlePartDragEnter(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();

            try
            {
                if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count > 0)
                {
                    bool containsFolder = fileCollection.Any(Directory.Exists);

                    if (containsFolder)
                    {
                        args.AcceptedOperation = DataPackageOperation.None;
                        args.DragUIOverride.IsCaptionVisible = true;
                        args.DragUIOverride.IsContentVisible = false;
                        args.DragUIOverride.IsGlyphVisible = true;
                        args.DragUIOverride.Caption = NoFolderString;
                    }
                    else
                    {
                        if (fileCollection.Count is 1)
                        {
                            args.AcceptedOperation = DataPackageOperation.Copy;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = VideoMixedFlowSubtitleDragOverContentString;
                        }
                        else
                        {
                            args.AcceptedOperation = DataPackageOperation.None;
                            args.DragUIOverride.IsCaptionVisible = true;
                            args.DragUIOverride.IsContentVisible = false;
                            args.DragUIOverride.IsGlyphVisible = true;
                            args.DragUIOverride.Caption = NoMultiFileString;
                        }
                    }
                }
                else
                {
                    args.AcceptedOperation = DataPackageOperation.None;
                    args.DragUIOverride.IsCaptionVisible = true;
                    args.DragUIOverride.IsContentVisible = false;
                    args.DragUIOverride.IsGlyphVisible = true;
                    args.DragUIOverride.Caption = NotSupportString;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(OnVideoMixedFlowSubtitlePartDragEnter), 1, e);
            }
            finally
            {
                args.Handled = true;
                dragOperationDeferral.Complete();
            }
        }

        /// <summary>
        /// 拖动文件完成后获取文件信息
        /// </summary>
        private async void OnVideoListDrop(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            if (!IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                DragOperationDeferral dragOperationDeferral = args.GetDeferral();
                ReadOnlyCollection<string> fileCollection = await GetDragDropSelectedFileCollectionAsync(args.DataView);
                args.Handled = true;
                dragOperationDeferral.Complete();
                if (fileCollection is not null && fileCollection.Count > 0)
                {
                    await AddVideoDataAsync(SelectedConversionType.VideoConversionTypeKind, fileCollection);
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
        }

        /// <summary>
        /// 拖动文件完成后获取视频混流——视频部分文件信息
        /// </summary>
        private async void OnVideoMixedFlowVideoPartDrop(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            if (!IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                DragOperationDeferral dragOperationDeferral = args.GetDeferral();
                string filePath = string.Empty;
                ReadOnlyCollection<string> fileCollection = await GetDragDropSelectedFileCollectionAsync(args.DataView);
                args.Handled = true;
                dragOperationDeferral.Complete();
                if (fileCollection is not null && fileCollection.Count is 1)
                {
                    filePath = fileCollection[0];
                }

                if (File.Exists(filePath))
                {
                    if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, filePath, VideoMixedFlowKind.Video) is VideoMixedFlowVideoPartModel videoMixedFlowVideoPartFile)
                    {
                        VideoMixedFlow.VideoPartFile = videoMixedFlowVideoPartFile;
                        VideoMixedFlow.IsVideoPartFileExisted = true;
                    }
                    if (Equals(SelectedConversionType.VideoConversionTypeKind, VideoConversionTypeKind.VideoMixedFlow) && VideoMixedFlow.VideoPartFile.FileThumbnailSource is null)
                    {
                        VideoMixedFlow.VideoPartFile.FileThumbnailSource = GetThumbnail(filePath);
                    }
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
        }

        /// <summary>
        /// 拖动文件完成后获取视频混流——音频部分文件信息
        /// </summary>
        private async void OnVideoMixedFlowAudioPartDrop(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            if (!IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                DragOperationDeferral dragOperationDeferral = args.GetDeferral();
                string filePath = string.Empty;
                ReadOnlyCollection<string> fileCollection = await GetDragDropSelectedFileCollectionAsync(args.DataView);
                args.Handled = true;
                dragOperationDeferral.Complete();
                if (fileCollection is not null && fileCollection.Count is 1)
                {
                    filePath = fileCollection[0];
                }

                if (File.Exists(filePath))
                {
                    if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, filePath, VideoMixedFlowKind.Audio) is VideoMixedFlowAudioPartModel videoMixedFlowAudioPartFile)
                    {
                        VideoMixedFlow.AudioPartFile = videoMixedFlowAudioPartFile;
                        VideoMixedFlow.IsAudioPartFileExisted = true;
                    }
                    if (Equals(SelectedConversionType.VideoConversionTypeKind, VideoConversionTypeKind.VideoMixedFlow) && VideoMixedFlow.AudioPartFile.FileThumbnailSource is null)
                    {
                        VideoMixedFlow.AudioPartFile.FileThumbnailSource = GetThumbnail(filePath);
                    }
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
        }

        /// <summary>
        /// 拖动文件完成后获取视频混流——字幕部分文件信息
        /// </summary>
        private async void OnVideoMixedFlowSubtitlePartDrop(object sender, Microsoft.UI.Xaml.DragEventArgs args)
        {
            if (!IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                DragOperationDeferral dragOperationDeferral = args.GetDeferral();
                string filePath = string.Empty;
                ReadOnlyCollection<string> fileCollection = await GetDragDropSelectedFileCollectionAsync(args.DataView);
                args.Handled = true;
                dragOperationDeferral.Complete();
                if (fileCollection is not null && fileCollection.Count is 1)
                {
                    filePath = fileCollection[0];
                }

                if (File.Exists(filePath))
                {
                    if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, filePath, VideoMixedFlowKind.Subtitle) is VideoMixedFlowSubtitlePartModel videoMixedFlowSubtitlePartFile)
                    {
                        VideoMixedFlow.SubtitlePartFile = videoMixedFlowSubtitlePartFile;
                        VideoMixedFlow.IsSubtitlePartFileExisted = true;
                    }
                    if (Equals(SelectedConversionType.VideoConversionTypeKind, VideoConversionTypeKind.VideoMixedFlow) && VideoMixedFlow.SubtitlePartFile.FileThumbnailSource is null)
                    {
                        VideoMixedFlow.SubtitlePartFile.FileThumbnailSource = GetThumbnail(filePath);
                    }
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
        }

        /// <summary>
        /// 移除视频混流——视频部分文件
        /// </summary>
        private void OnRemoveVideoMixedFlowVideoPartClicked(object sender, RoutedEventArgs args)
        {
            if (VideoMixedFlow is not null)
            {
                VideoMixedFlow.VideoPartFile = null;
                VideoMixedFlow.IsVideoPartFileExisted = false;
            }
        }

        /// <summary>
        /// 移除视频混流——音频部分文件
        /// </summary>
        private void OnRemoveVideoMixedFlowAudioPartClicked(object sender, RoutedEventArgs args)
        {
            if (VideoMixedFlow is not null)
            {
                VideoMixedFlow.AudioPartFile = null;
                VideoMixedFlow.IsAudioPartFileExisted = false;
            }
        }

        /// <summary>
        /// 移除视频混流——字幕部分文件
        /// </summary>
        private void OnRemoveVideoMixedFlowSubtitlePartClicked(object sender, RoutedEventArgs args)
        {
            if (VideoMixedFlow is not null)
            {
                VideoMixedFlow.SubtitlePartFile = null;
                VideoMixedFlow.IsSubtitlePartFileExisted = false;
            }
        }

        /// <summary>
        /// 选择排序规则
        /// </summary>
        private async void OnSortRuleClicked(object sender, RoutedEventArgs args)
        {
            if (sender is RadioMenuFlyoutItem radioMenuFlyoutItem && radioMenuFlyoutItem.Tag is int sortRuleIndex && sortRuleIndex >= 0 && sortRuleIndex < SortRuleCollection.Count)
            {
                SelectedSortRule = SortRuleCollection[sortRuleIndex];
                if (!IsGettingFileInformation)
                {
                    IsGettingFileInformation = true;
                    UpdateAnimatedVisualState(true);
                    await UpdateVideoDataAsync(SelectedConversionType.VideoConversionTypeKind, null);
                    IsGettingFileInformation = false;
                    UpdateAnimatedVisualState(false);
                }
            }
        }

        /// <summary>
        /// 选择排序方式
        /// </summary>
        private async void OnSortWayClicked(object sender, RoutedEventArgs args)
        {
            if (sender is RadioMenuFlyoutItem radioMenuFlyoutItem && radioMenuFlyoutItem.Tag is not null)
            {
                SortWay = Convert.ToBoolean(radioMenuFlyoutItem.Tag);
                if (!IsGettingFileInformation)
                {
                    IsGettingFileInformation = true;
                    UpdateAnimatedVisualState(true);
                    await UpdateVideoDataAsync(SelectedConversionType.VideoConversionTypeKind, null);
                    IsGettingFileInformation = false;
                    UpdateAnimatedVisualState(false);
                }
            }
        }

        /// <summary>
        /// 清空
        /// </summary>
        private void OnClearClicked(object sender, RoutedEventArgs args)
        {
            // 视频格式转换
            if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
            {
                VideoFormatConversionCollection.Clear();
            }
            // 视频合并
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
            {
                if (VideoConcat is not null && VideoConcat.VideoConcatFileInfoCollection is not null)
                {
                    VideoConcat.VideoConcatFileInfoCollection.Clear();
                }
            }
            // 视频混流
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow)
            {
                VideoMixedFlow.VideoPartFile = null;
                VideoMixedFlow.IsVideoPartFileExisted = false;
                VideoMixedFlow.AudioPartFile = null;
                VideoMixedFlow.IsAudioPartFileExisted = false;
                VideoMixedFlow.SubtitlePartFile = null;
                VideoMixedFlow.IsSubtitlePartFileExisted = false;
            }
            // 视频分离
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
            {
                VideoSeparationCollection.Clear();
            }
            // 视频导出图片
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
            {
                VideoExportPictureCollection.Clear();
            }
        }

        /// <summary>
        /// 添加文件
        /// </summary>
        private async void OnAddFileClicked(object sender, RoutedEventArgs args)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = true,
                Title = SelectFileString
            };
            if (openFileDialog.ShowDialog() is DialogResult.OK && !IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                await AddVideoDataAsync(SelectedConversionType.VideoConversionTypeKind, new([.. openFileDialog.FileNames]));
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
            openFileDialog.Dispose();
        }

        /// <summary>
        /// 添加视频文件
        /// </summary>
        private async void OnAddVideoFileClicked(object sender, RoutedEventArgs args)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = false,
                Title = SelectFileString
            };
            if (openFileDialog.ShowDialog() is DialogResult.OK && !IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, openFileDialog.FileName, VideoMixedFlowKind.Video) is VideoMixedFlowVideoPartModel videoMixedFlowVideoPartFile)
                {
                    VideoMixedFlow.VideoPartFile = videoMixedFlowVideoPartFile;
                    VideoMixedFlow.IsVideoPartFileExisted = true;
                }
                if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow && VideoMixedFlow is not null && VideoMixedFlow.VideoPartFile is not null && VideoMixedFlow.VideoPartFile.FileThumbnailSource is null)
                {
                    VideoMixedFlow.VideoPartFile.FileThumbnailSource = GetThumbnail(openFileDialog.FileName);
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
            openFileDialog.Dispose();
        }

        /// <summary>
        /// 添加音频文件
        /// </summary>
        private async void OnAddAudiofileClicked(object sender, RoutedEventArgs args)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = false,
                Title = SelectFileString
            };
            if (openFileDialog.ShowDialog() is DialogResult.OK && !IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, openFileDialog.FileName, VideoMixedFlowKind.Audio) is VideoMixedFlowAudioPartModel videoMixedFlowAudioPartFile)
                {
                    VideoMixedFlow.AudioPartFile = videoMixedFlowAudioPartFile;
                    VideoMixedFlow.IsAudioPartFileExisted = true;
                }
                if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow && VideoMixedFlow is not null && VideoMixedFlow.AudioPartFile is not null && VideoMixedFlow.AudioPartFile.FileThumbnailSource is null)
                {
                    VideoMixedFlow.AudioPartFile.FileThumbnailSource = GetThumbnail(openFileDialog.FileName);
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
            openFileDialog.Dispose();
        }

        /// <summary>
        /// 添加字幕文件
        /// </summary>
        private async void OnAddSubtitlefileClicked(object sender, RoutedEventArgs args)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = false,
                Title = SelectFileString
            };
            if (openFileDialog.ShowDialog() is DialogResult.OK && !IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                if (await GetFileInformationAsync(SelectedConversionType.VideoConversionTypeKind, openFileDialog.FileName, VideoMixedFlowKind.Subtitle) is VideoMixedFlowSubtitlePartModel videoMixedFlowSubtitlePartFile)
                {
                    VideoMixedFlow.SubtitlePartFile = videoMixedFlowSubtitlePartFile;
                    VideoMixedFlow.IsSubtitlePartFileExisted = true;
                }
                if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow && VideoMixedFlow is not null && VideoMixedFlow.SubtitlePartFile is not null && VideoMixedFlow.SubtitlePartFile.FileThumbnailSource is null)
                {
                    VideoMixedFlow.SubtitlePartFile.FileThumbnailSource = GetThumbnail(openFileDialog.FileName);
                }
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
            openFileDialog.Dispose();
        }

        /// <summary>
        /// 从文件夹中添加
        /// </summary>
        private async void OnAddFromFolderClicked(object sender, RoutedEventArgs args)
        {
            OpenFolderDialog openFolderDialog = new((nint)MainWindow.Current.AppWindow.Id.Value)
            {
                Description = SelectFolderString,
                RootFolder = Environment.SpecialFolder.Desktop
            };
            DialogResult dialogResult = openFolderDialog.ShowDialog();
            if (dialogResult is DialogResult.OK || dialogResult is DialogResult.Yes && !IsGettingFileInformation)
            {
                IsGettingFileInformation = true;
                UpdateAnimatedVisualState(true);
                await AddVideoDataAsync(SelectedConversionType.VideoConversionTypeKind, new([.. Directory.GetFiles(openFolderDialog.SelectedPath)]));
                IsGettingFileInformation = false;
                UpdateAnimatedVisualState(false);
            }
            openFolderDialog.Dispose();
        }

        /// <summary>
        /// 打开输出配置
        /// </summary>
        private async void OnOutputConfigurationClicked(object sender, RoutedEventArgs args)
        {
            if (MainWindow.Current.GetFrameContent() is VideoConversionPage videoConversionPage)
            {
                // 视频格式转换
                if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[2], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoFormatConversion,
                        IsGlobalSettings = true,
                        VideoConversionData = VideoFormatConversionCollection.ToList()
                    }, true);
                }
                // 视频合并
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[2], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoConcat,
                        IsGlobalSettings = true,
                        VideoConversionData = VideoConcat
                    }, true);
                }
                // 视频混流
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[2], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoMixedFlow,
                        IsGlobalSettings = true,
                        VideoConversionData = VideoMixedFlow
                    }, true);
                }
                // 视频导出图片
                else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
                {
                    videoConversionPage.NavigateTo(videoConversionPage.PageCollection[3], new VideoConversionNavigationParameter()
                    {
                        VideoConversionTypeKind = VideoConversionTypeKind.VideoExportPicture,
                        IsGlobalSettings = true,
                        VideoConversionData = VideoExportPictureCollection.ToList()
                    }, true);
                }
            }
        }

        /// <summary>
        /// 确定
        /// </summary>
        private void OnOkClicked(object sender, RoutedEventArgs args)
        {
            // TODO：未完成
        }

        #endregion 第五部分：挂载事件处理

        #region 第六部分：数据操作与业务逻辑

        /// <summary>
        /// 初始化数据
        /// </summary>
        private void InitializeData()
        {
            initialVideoConversionOutputConfiguration = new()
            {
                FormatConversionType = "MP4",
                SizeLimitation = "Copy",
                VideoEncoding = "None",
                ScreenSize = "DefaultSize",
                VideoBitRate = "Default",
                CRF = -1,
                GPU = "None",
                FramePerSecond = "Default",
                AspectRatio = "Default",
                SecondaryEncoding = false,
                KeyFrameInterval = "Default",
                DeInterlace = false,
                SpeedPlayback = 1.0,
                ReverseVideo = false,
                Rotation = System.Windows.Media.Imaging.Rotation.Rotate0,
                MirrorReversal = false,
                VideoFadeInEffect = "None",
                VideoFadeOutEffect = "None",
                OutputFolder = string.Empty,

                AudioEncoding = "Copy",
                SamplingRate = "Default",
                AudioBitRate = "Default",
                SoundTrack = "Default",
                CloseSoundEffect = false,
                Volume = "100%",
                PreserveAllSourceInputAudioStream = false,
                AudioFadeInEffect = "None",
                AudioFadeOutEffect = "None",
                Echo = false,
                DeNoise = false,
                Reverse = false,

                PreserveAllSourceInputSubtitleStream = false,
                AdditionalSubtitlePath = string.Empty,
                SubtitleNestType = "Default",
                FontName = SystemFonts.DefaultFont.Name,
                FontSize = 1,
                FontColor = accentColor,
                FontBorderStyle = "BorderAndShadow",
                CounterLineSize = 0,
                CounterLineColor = accentColor,
                ShadowSize = 0
            };
            initialVideoExportPictureOutputConfiguration = new()
            {
                VideoConversionTypeKind = VideoConversionTypeKind.VideoExportPicture,
                SavePictureFormat = ".png",
                VideoExportPictureKind = "TimePoint",
                ExportTime = TimeSpan.Zero,
                StartTime = TimeSpan.Zero,
                EndTime = TimeSpan.Zero,
                PictureExportPerSecond = 1
            };
            initialVideoEdit = new()
            {
                StartTime = TimeSpan.Zero,
                EndTime = TimeSpan.Zero,
                SelectRegionOperation = "Close",
                VideoCoverFilePath = string.Empty
            };
            VideoConcat = new() { VideoConversionOutputConfiguration = initialVideoConversionOutputConfiguration };
            VideoMixedFlow = new() { VideoConversionOutputConfiguration = initialVideoConversionOutputConfiguration };

            VideoConversionTypeTabList.Add(new VideoConversionTypeModel
            {
                VideoConversionType = VideoFormatConversionString,
                VideoConversionIcon = new FontIconSource() { Glyph = "\uE895" },
                VideoConversionTypeKind = VideoConversionTypeKind.VideoFormatConversion
            });
            VideoConversionTypeTabList.Add(new VideoConversionTypeModel
            {
                VideoConversionType = VideoConcatString,
                VideoConversionIcon = new FontIconSource() { Glyph = "\uEA3C" },
                VideoConversionTypeKind = VideoConversionTypeKind.VideoConcat
            });
            VideoConversionTypeTabList.Add(new VideoConversionTypeModel
            {
                VideoConversionType = VideoMixedFlowString,
                VideoConversionIcon = new FontIconSource() { Glyph = "\uE8B1" },
                VideoConversionTypeKind = VideoConversionTypeKind.VideoMixedFlow
            });
            VideoConversionTypeTabList.Add(new VideoConversionTypeModel
            {
                VideoConversionType = VideoSeparationString,
                VideoConversionIcon = new FontIconSource() { Glyph = "\uE740" },
                VideoConversionTypeKind = VideoConversionTypeKind.VideoSeparation
            });
            VideoConversionTypeTabList.Add(new VideoConversionTypeModel
            {
                VideoConversionType = VideoExportPictureString,
                VideoConversionIcon = new FontIconSource() { Glyph = "\uE91B" },
                VideoConversionTypeKind = VideoConversionTypeKind.VideoExportPicture
            });
            SelectedConversionType = VideoConversionTypeTabList[0];
            SelectedSortRule = SortRuleCollection[0];
            SortWay = true;
        }

        /// <summary>
        /// 添加视频数据
        /// </summary>
        internal async Task AddVideoDataAsync(VideoConversionTypeKind videoConversionTypeKind, ReadOnlyCollection<string> fileCollection)
        {
            if (fileCollection is null || fileCollection.Count is 0 || videoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow)
            {
                return;
            }

            object[] results = await Task.WhenAll(fileCollection.Select(file => GetFileInformationAsync(videoConversionTypeKind, file)));
            await UpdateVideoDataAsync(videoConversionTypeKind, results);
        }

        /// <summary>
        /// 获取文件信息
        /// </summary>
        private async Task<object> GetFileInformationAsync(VideoConversionTypeKind videoConversionTypeKind, string filePath, VideoMixedFlowKind? videoMixedFlowKind = null)
        {
            return await Task.Run<object>(() =>
            {
                try
                {
                    if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                    {
                        return null;
                    }

                    // 视频格式转换
                    if (videoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
                    {
                        VideoFormatConversionModel videoFormatConversion = new()
                        {
                            FileName = Path.GetFileName(filePath),
                            FilePath = filePath,
                        };
                        FileInfo fileInfo = new(filePath);
                        videoFormatConversion.FileSize = fileInfo.Length;

                        if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                        {
                            string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(videoDuration, out double videoDurationValue))
                            {
                                TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                videoFormatConversion.Duration = videoDurationTimeSpan;
                            }
                            else
                            {
                                videoFormatConversion.Duration = TimeSpan.Zero;
                            }

                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Width", InfoKind.Text, InfoKind.Name));
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Height", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(width, out int widthValue) && int.TryParse(height, out int heightValue))
                            {
                                videoFormatConversion.ScreenSize = new(widthValue, heightValue);
                            }
                        }
                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);

                        videoFormatConversion.VideoConversionOutputConfiguration = initialVideoConversionOutputConfiguration;
                        videoFormatConversion.VideoEdit = initialVideoEdit;

                        return videoFormatConversion;
                    }
                    // 视频合并
                    else if (videoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
                    {
                        VideoConcatFileInfoModel videoConcatFileInfo = new()
                        {
                            FileName = Path.GetFileName(filePath),
                            FilePath = filePath,
                        };
                        FileInfo fileInfo = new(filePath);
                        videoConcatFileInfo.FileSize = fileInfo.Length;

                        if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                        {
                            string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(videoDuration, out double videoDurationValue))
                            {
                                TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                videoConcatFileInfo.Duration = videoDurationTimeSpan;
                            }
                            else
                            {
                                videoConcatFileInfo.Duration = TimeSpan.Zero;
                            }

                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Width", InfoKind.Text, InfoKind.Name));
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Height", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(width, out int widthValue) && int.TryParse(height, out int heightValue))
                            {
                                videoConcatFileInfo.ScreenSize = new(widthValue, heightValue);
                            }
                        }
                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);

                        return videoConcatFileInfo;
                    }
                    // 视频混流
                    else if (videoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow)
                    {
                        if (videoMixedFlowKind.HasValue)
                        {
                            // 视频混流——视频部分
                            if (videoMixedFlowKind.Value is VideoMixedFlowKind.Video)
                            {
                                VideoMixedFlowVideoPartModel videoMixedFlowVideoPart = new()
                                {
                                    FileName = Path.GetFileName(filePath),
                                    FilePath = filePath,
                                };
                                FileInfo fileInfo = new(filePath);
                                videoMixedFlowVideoPart.FileSize = VolumeSizeHelper.ConvertVolumeSizeToString(fileInfo.Length);

                                if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                                {
                                    string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Duration", InfoKind.Text, InfoKind.Name));
                                    if (double.TryParse(videoDuration, out double videoDurationValue))
                                    {
                                        TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                        videoMixedFlowVideoPart.Duration = string.Format(@"{0:00}:{1:00}:{2:00}", Math.Truncate(videoDurationTimeSpan.TotalHours), videoDurationTimeSpan.Minutes, videoDurationTimeSpan.Seconds);
                                    }
                                    else
                                    {
                                        videoMixedFlowVideoPart.Duration = string.IsNullOrEmpty(videoDuration) ? "00:00:00" : videoDuration;
                                    }

                                    string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Width", InfoKind.Text, InfoKind.Name));
                                    string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Height", InfoKind.Text, InfoKind.Name));
                                    if (int.TryParse(width, out int widthValue) && int.TryParse(height, out int heightValue))
                                    {
                                        videoMixedFlowVideoPart.ScreenSize = new(widthValue, heightValue);
                                    }
                                }
                                MediaInfoLibrary.MediaInfo_Close(handle);
                                MediaInfoLibrary.MediaInfo_Delete(handle);

                                return videoMixedFlowVideoPart;
                            }
                            // 视频混流——音频部分
                            else if (videoMixedFlowKind.Value is VideoMixedFlowKind.Audio)
                            {
                                VideoMixedFlowAudioPartModel videoMixedFlowAudioPart = new()
                                {
                                    FileName = Path.GetFileName(filePath),
                                    FilePath = filePath,
                                };
                                FileInfo fileInfo = new(filePath);
                                videoMixedFlowAudioPart.FileSize = VolumeSizeHelper.ConvertVolumeSizeToString(fileInfo.Length);

                                if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                                {
                                    string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, 0, "Duration", InfoKind.Text, InfoKind.Name));
                                    if (double.TryParse(videoDuration, out double videoDurationValue))
                                    {
                                        TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                        videoMixedFlowAudioPart.Duration = string.Format(@"{0:00}:{1:00}:{2:00}", Math.Truncate(videoDurationTimeSpan.TotalHours), videoDurationTimeSpan.Minutes, videoDurationTimeSpan.Seconds);
                                    }
                                    else
                                    {
                                        videoMixedFlowAudioPart.Duration = string.IsNullOrEmpty(videoDuration) ? "00:00:00" : videoDuration;
                                    }

                                    string channel = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, 0, "Channel(s)/String", InfoKind.Text, InfoKind.Name));
                                    videoMixedFlowAudioPart.Channel = string.IsNullOrEmpty(channel) ? "0" : channel;
                                    string samplingRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, 0, "SamplingRate/String", InfoKind.Text, InfoKind.Name));
                                    videoMixedFlowAudioPart.SamplingRate = string.IsNullOrEmpty(samplingRate) ? "0" : samplingRate;
                                    string bitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, 0, "BitRate/String", InfoKind.Text, InfoKind.Name));
                                    videoMixedFlowAudioPart.BitRate = string.IsNullOrEmpty(bitRate) ? "0" : bitRate;
                                }
                                MediaInfoLibrary.MediaInfo_Close(handle);
                                MediaInfoLibrary.MediaInfo_Delete(handle);

                                return videoMixedFlowAudioPart;
                            }
                            // 视频混流——字幕部分
                            else if (videoMixedFlowKind.Value is VideoMixedFlowKind.Subtitle)
                            {
                                VideoMixedFlowSubtitlePartModel videoMixedFlowSubtitlePart = new()
                                {
                                    FileName = Path.GetFileName(filePath),
                                    FilePath = filePath,
                                };
                                FileInfo fileInfo = new(filePath);
                                videoMixedFlowSubtitlePart.FileSize = VolumeSizeHelper.ConvertVolumeSizeToString(fileInfo.Length);

                                return videoMixedFlowSubtitlePart;
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else
                        {
                            return null;
                        }
                    }
                    // 视频分离
                    else if (videoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
                    {
                        VideoSeparationModel videoSeparation = new()
                        {
                            FileName = Path.GetFileName(filePath),
                            FilePath = filePath,
                        };
                        FileInfo fileInfo = new(filePath);
                        videoSeparation.FileSize = fileInfo.Length;

                        if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                        {
                            string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(videoDuration, out double videoDurationValue))
                            {
                                TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                videoSeparation.Duration = videoDurationTimeSpan;
                            }
                            else
                            {
                                videoSeparation.Duration = TimeSpan.Zero;
                            }

                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Width", InfoKind.Text, InfoKind.Name));
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Height", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(width, out int widthValue) && int.TryParse(height, out int heightValue))
                            {
                                videoSeparation.ScreenSize = new(widthValue, heightValue);
                            }
                        }
                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);

                        return videoSeparation;
                    }
                    // 视频导出图片
                    else if (videoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
                    {
                        VideoExportPictureModel videoExportPicture = new()
                        {
                            FileName = Path.GetFileName(filePath),
                            FilePath = filePath,
                        };
                        FileInfo fileInfo = new(filePath);
                        videoExportPicture.FileSize = fileInfo.Length;

                        if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                        {
                            string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(videoDuration, out double videoDurationValue))
                            {
                                TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                videoExportPicture.Duration = videoDurationTimeSpan;
                            }
                            else
                            {
                                videoExportPicture.Duration = TimeSpan.Zero;
                            }

                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Width", InfoKind.Text, InfoKind.Name));
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, 0, "Height", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(width, out int widthValue) && int.TryParse(height, out int heightValue))
                            {
                                videoExportPicture.ScreenSize = new(widthValue, heightValue);
                            }
                        }
                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);

                        videoExportPicture.VideoExportPictureOutputConfiguration = initialVideoExportPictureOutputConfiguration;
                        return videoExportPicture;
                    }
                    else
                    {
                        return null;
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(GetFileInformationAsync), 1, e);
                    return null;
                }
            });
        }

        /// <summary>
        /// 获取文件缩略图
        /// </summary>
        private BitmapImage GetThumbnail(string filePath)
        {
            MemoryStream memoryStream = null;
            try
            {
                Bitmap thumbnailBitmap = ThumbnailHelper.GetThumbnailBitmap(filePath, 100);

                if (thumbnailBitmap is not null)
                {
                    memoryStream = new();
                    thumbnailBitmap.Save(memoryStream, ImageFormat.Png);
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    thumbnailBitmap.Dispose();
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(GetThumbnail), 1, e);
            }

            if (memoryStream is not null)
            {
                try
                {
                    BitmapImage bitmapImage = new();
                    bitmapImage.SetSource(memoryStream.AsRandomAccessStream());
                    return bitmapImage;
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(GetThumbnail), 2, e);
                    return null;
                }
                finally
                {
                    memoryStream?.Dispose();
                }
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 获取拖拽支持选中的文件
        /// </summary>
        private async Task<ReadOnlyCollection<string>> GetDragDropSelectedFileCollectionAsync(DataPackageView dataPackageView)
        {
            if (dataPackageView is null)
            {
                return default;
            }

            return await Task.Run(async () =>
            {
                List<string> fileList = [];

                try
                {
                    if (dataPackageView.Contains(StandardDataFormats.StorageItems))
                    {
                        foreach (IStorageItem storageItem in await dataPackageView.GetStorageItemsAsync())
                        {
                            fileList.Add(storageItem.Path);
                        }
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(VideoListPage), nameof(GetDragDropSelectedFileCollectionAsync), 1, e);
                }

                return fileList.AsReadOnly();
            });
        }

        /// <summary>
        /// 更新动画播放器状态
        /// </summary>
        private void UpdateAnimatedVisualState(bool isLoading)
        {
            if (isLoading && !LoadingVisualPlayer.IsPlaying)
            {
                synchronizationContext.Post(async (_) =>
                {
                    await LoadingVisualPlayer.PlayAsync(0, 1, true);
                }, null);
            }
            else if (!isLoading && LoadingVisualPlayer.IsPlaying)
            {
                LoadingVisualPlayer.Stop();
            }
        }

        private Task UpdateVideoDataAsync(VideoConversionTypeKind videoConversionTypeKind, object[] results)
        {
            switch (videoConversionTypeKind)
            {
                case VideoConversionTypeKind.VideoFormatConversion:
                    {
                        return UpdateVideoCollectionAsync(VideoFormatConversionCollection, VideoFormatConversionCollection.Add, VideoFormatConversionCollection.Clear, results, item => item.FileName, item => item.FileSize, item => item.Duration, item => item.FileThumbnailSource ??= GetThumbnail(item.FilePath));
                    }
                case VideoConversionTypeKind.VideoConcat:
                    {
                        WinRTObservableCollection<VideoConcatFileInfoModel> files = VideoConcat.VideoConcatFileInfoCollection;
                        return UpdateVideoCollectionAsync(files, files.Add, files.Clear, results, item => item.FileName, item => item.FileSize, item => item.Duration);
                    }
                case VideoConversionTypeKind.VideoSeparation:
                    {
                        return UpdateVideoCollectionAsync(VideoSeparationCollection, VideoSeparationCollection.Add, VideoSeparationCollection.Clear, results, item => item.FileName, item => item.FileSize, item => item.Duration, item => item.FileThumbnailSource ??= GetThumbnail(item.FilePath));
                    }
                case VideoConversionTypeKind.VideoExportPicture:
                    {
                        return UpdateVideoCollectionAsync(VideoExportPictureCollection, VideoExportPictureCollection.Add, VideoExportPictureCollection.Clear, results, item => item.FileName, item => item.FileSize, item => item.Duration, item => item.FileThumbnailSource ??= GetThumbnail(item.FilePath));
                    }
                default:
                    {
                        return Task.CompletedTask;
                    }
            }
        }

        /// <summary>
        /// 在 UI 线程读取集合及排序键，后台仅处理键和索引。
        /// </summary>
        private async Task UpdateVideoCollectionAsync<T>(IEnumerable<T> source, Action<T> add, Action clear, object[] results, Func<T, string> name, Func<T, long> size, Func<T, TimeSpan> duration, Action<T> prepare = null) where T : class
        {
            T[] added = results is null ? [] : [.. results.OfType<T>()];
            if (prepare is not null)
            {
                foreach (T item in added)
                {
                    prepare(item);
                }
            }

            while (true)
            {
                string rule = SelectedSortRule;
                bool ascending = SortWay;
                if (rule != SortRuleCollection[1] && rule != SortRuleCollection[2] && rule != SortRuleCollection[3])
                {
                    // 不排序时只追加，避免遍历旧数据或重置绑定。
                    foreach (T item in added)
                    {
                        add(item);
                    }
                    return;
                }

                T[] existing = [.. source];
                IEnumerable<T> all = existing.Concat(added);
                int[] order;
                if (rule == SortRuleCollection[1])
                {
                    order = await GetVideoOrderAsync([.. all.Select(name)], existing.Length, ascending, StringComparer.CurrentCulture);
                }
                else if (rule == SortRuleCollection[2])
                {
                    order = await GetVideoOrderAsync(all.Select(size).ToArray(), existing.Length, ascending);
                }
                else
                {
                    order = await GetVideoOrderAsync(all.Select(duration).ToArray(), existing.Length, ascending);
                }

                // 等待期间若变更了排序条件、移除或添加了文件，重新读取当前集合。
                if (rule != SelectedSortRule || ascending != SortWay || !MatchesVideoSnapshot(source, existing))
                {
                    continue;
                }

                ApplyVideoOrder(source, add, clear, existing, added, order);
                return;
            }
        }

        private static bool MatchesVideoSnapshot<T>(IEnumerable<T> source, T[] snapshot) where T : class
        {
            int index = 0;
            foreach (T item in source)
            {
                if (index >= snapshot.Length || !ReferenceEquals(item, snapshot[index++]))
                {
                    return false;
                }
            }
            return index == snapshot.Length;
        }

        /// <summary>
        /// 旧数据有序时只排序新增项并稳定归并。切换规则后旧数据可能无序，此时执行一次完整排序。
        /// </summary>
        private static Task<int[]> GetVideoOrderAsync<TKey>(TKey[] keys, int oldCount, bool ascending, IComparer<TKey> comparer = null)
        {
            return Task.Run(() =>
            {
                IComparer<TKey> keyComparer = comparer ?? Comparer<TKey>.Default;
                IComparer<TKey> direction = ascending ? keyComparer : Comparer<TKey>.Create((left, right) => keyComparer.Compare(right, left));

                for (int i = 1; i < oldCount; i++)
                {
                    if (direction.Compare(keys[i - 1], keys[i]) > 0)
                    {
                        return [.. Enumerable.Range(0, keys.Length).OrderBy(index => keys[index], direction)];
                    }
                }

                int[] order = new int[keys.Length];
                int oldIndex = 0;
                int position = 0;
                foreach (int index in Enumerable.Range(oldCount, keys.Length - oldCount).OrderBy(i => keys[i], direction))
                {
                    // 相等时旧项优先，新增项之间沿用文件输入顺序。
                    while (oldIndex < oldCount && direction.Compare(keys[oldIndex], keys[index]) <= 0)
                    {
                        order[position++] = oldIndex++;
                    }
                    order[position++] = index;
                }
                while (oldIndex < oldCount)
                {
                    order[position++] = oldIndex++;
                }
                return order;
            });
        }

        /// <summary>
        /// 优先追加或少量插入。大量中间插入会反复移动列表元素，此时一次重建。
        /// </summary>
        private static void ApplyVideoOrder<T>(IEnumerable<T> source, Action<T> add, Action clear, T[] existing, T[] added, int[] order) where T : class
        {
            const int maxMiddleInserts = 32;
            int oldCount = existing.Length;
            int nextOld = 0;
            int middleInserts = 0;
            bool rebuild = false;
            IList<T> list = source as IList<T>;
            foreach (int index in order)
            {
                if (index < oldCount)
                {
                    if (index != nextOld++)
                    {
                        rebuild = true;
                        break;
                    }
                }
                else if (nextOld < oldCount && (list is
                    null || list.IsReadOnly || ++middleInserts > maxMiddleInserts))
                {
                    rebuild = true;
                    break;
                }
            }

            if (rebuild)
            {
                clear();
                foreach (int index in order)
                {
                    add(index < oldCount ? existing[index] : added[index - oldCount]);
                }
                return;
            }

            int count = oldCount;
            for (int position = 0; position < order.Length; position++)
            {
                int index = order[position];
                if (index >= oldCount)
                {
                    T item = added[index - oldCount];
                    if (position == count)
                    {
                        add(item);
                    }
                    else
                    {
                        list.Insert(position, item);
                    }
                    count++;
                }
            }
        }

        private bool GetSelectedSortRule(string selectedSortRule, int index)
        {
            return Equals(SortRuleCollection.IndexOf(selectedSortRule), index);
        }

        private bool GetAllowDropVideoConversionFile(VideoConversionTypeKind videoConversionTypeKind)
        {
            return videoConversionTypeKind is not VideoConversionTypeKind.VideoMixedFlow;
        }

        #endregion 第六部分：数据操作与业务逻辑
    }
}
