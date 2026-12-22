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
                    await SortDataAsync();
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
                    await SortDataAsync();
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
            if (videoConversionTypeKind is VideoConversionTypeKind.VideoMixedFlow || fileCollection is null || fileCollection.Count is 0)
            {
                return;
            }

            // 视频格式转换
            if (videoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
            {
                List<VideoFormatConversionModel> videoFormatConversionList = [.. VideoFormatConversionCollection];
                List<Task> taskList = [];
                object fileInformationLock = new();
                foreach (string file in fileCollection)
                {
                    taskList.Add(Task.Run(async () =>
                    {
                        if (await GetFileInformationAsync(videoConversionTypeKind, file) is VideoFormatConversionModel videoFormatConversion)
                        {
                            lock (fileInformationLock)
                            {
                                videoFormatConversionList.Add(videoFormatConversion);
                            }
                        }
                    }));
                }
                await Task.WhenAll(taskList);
                List<VideoFormatConversionModel> sortedVideoFormatConversionList = SortVideoFormatConversionData(videoFormatConversionList);
                VideoFormatConversionCollection.Clear();
                foreach (VideoFormatConversionModel sortedVideoFormatConversion in sortedVideoFormatConversionList)
                {
                    sortedVideoFormatConversion.FileThumbnailSource ??= GetThumbnail(sortedVideoFormatConversion.FilePath);
                    VideoFormatConversionCollection.Add(sortedVideoFormatConversion);
                }
            }
            // 视频合并
            else if (videoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
            {
                List<VideoConcatFileInfoModel> videoConcatFileList = [.. VideoConcat.VideoConcatFileInfoCollection];
                List<Task> taskList = [];
                object fileInformationLock = new();
                foreach (string file in fileCollection)
                {
                    taskList.Add(Task.Run(async () =>
                    {
                        if (await GetFileInformationAsync(videoConversionTypeKind, file) is VideoConcatFileInfoModel videoConcatFileInfo)
                        {
                            lock (fileInformationLock)
                            {
                                videoConcatFileList.Add(videoConcatFileInfo);
                            }
                        }
                    }));
                }
                await Task.WhenAll(taskList);
                List<VideoConcatFileInfoModel> sortedVideoConcatFileInfoList = SortVideoConcatFileInfoData(videoConcatFileList);
                VideoConcat.VideoConcatFileInfoCollection.Clear();
                foreach (VideoConcatFileInfoModel sortedVideoConcatFileInfo in sortedVideoConcatFileInfoList)
                {
                    VideoConcat.VideoConcatFileInfoCollection.Add(sortedVideoConcatFileInfo);
                }
            }
            // 视频分离
            else if (videoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
            {
                List<VideoSeparationModel> videoSeparartionList = [.. VideoSeparationCollection];
                List<Task> taskList = [];
                object fileInformationLock = new();
                foreach (string file in fileCollection)
                {
                    taskList.Add(Task.Run(async () =>
                    {
                        if (await GetFileInformationAsync(videoConversionTypeKind, file) is VideoSeparationModel videoSeparartion)
                        {
                            lock (fileInformationLock)
                            {
                                videoSeparartionList.Add(videoSeparartion);
                            }
                        }
                    }));
                }
                await Task.WhenAll(taskList);
                List<VideoSeparationModel> sortedVideoSeparationList = SortVideoSeparationData(videoSeparartionList);
                VideoSeparationCollection.Clear();
                foreach (VideoSeparationModel sortedVideoSeparation in sortedVideoSeparationList)
                {
                    sortedVideoSeparation.FileThumbnailSource ??= GetThumbnail(sortedVideoSeparation.FilePath);
                    VideoSeparationCollection.Add(sortedVideoSeparation);
                }
            }
            // 视频导出图片
            else if (videoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
            {
                List<VideoExportPictureModel> videoExportPictureList = [.. VideoExportPictureCollection];
                List<Task> taskList = [];
                object fileInformationLock = new();
                foreach (string file in fileCollection)
                {
                    taskList.Add(Task.Run((Func<Task>)(async () =>
                    {
                        if (await GetFileInformationAsync(videoConversionTypeKind, file) is VideoExportPictureModel videoExportPicture)
                        {
                            lock (fileInformationLock)
                            {
                                videoExportPictureList.Add(videoExportPicture);
                            }
                        }
                    })));
                }
                await Task.WhenAll(taskList);
                List<VideoExportPictureModel> sortedVideoExportPictureList = SortVideoExportPictureData(videoExportPictureList);
                VideoExportPictureCollection.Clear();
                foreach (VideoExportPictureModel sortedVideoExportPicture in sortedVideoExportPictureList)
                {
                    sortedVideoExportPicture.FileThumbnailSource ??= GetThumbnail(sortedVideoExportPicture.FilePath);
                    VideoExportPictureCollection.Add(sortedVideoExportPicture);
                }
            }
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
        /// 对数据进行排序
        /// </summary>
        private async Task SortDataAsync()
        {
            // 视频格式转换
            if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoFormatConversion)
            {
                List<VideoFormatConversionModel> sortedVideoFormatConversionList = await Task.Run(() =>
                {
                    List<VideoFormatConversionModel> sortedVideoFormatConversionFileList = [.. VideoFormatConversionCollection];
                    return SortVideoFormatConversionData(sortedVideoFormatConversionFileList);
                });
                VideoFormatConversionCollection.Clear();
                foreach (VideoFormatConversionModel sortedVideoFormatConversion in sortedVideoFormatConversionList)
                {
                    VideoFormatConversionCollection.Add(sortedVideoFormatConversion);
                }
            }
            // 视频合并
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoConcat)
            {
                List<VideoConcatFileInfoModel> sortedVideoConcatFileInfoList = await Task.Run(() =>
                {
                    List<VideoConcatFileInfoModel> sortedVideoConcatFileList = [.. VideoConcat.VideoConcatFileInfoCollection];
                    return SortVideoConcatFileInfoData(sortedVideoConcatFileList);
                });
                VideoConcat.VideoConcatFileInfoCollection.Clear();
                foreach (VideoConcatFileInfoModel sortedVideoConcatFile in sortedVideoConcatFileInfoList)
                {
                    VideoConcat.VideoConcatFileInfoCollection.Add(sortedVideoConcatFile);
                }
            }
            // 视频分离
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoSeparation)
            {
                List<VideoSeparationModel> sortedVideoSeparationList = await Task.Run(() =>
                {
                    List<VideoSeparationModel> sortedVideoSeparationFileList = [.. VideoSeparationCollection];
                    return SortVideoSeparationData(sortedVideoSeparationFileList);
                });
                VideoSeparationCollection.Clear();
                foreach (VideoSeparationModel sortedVideoSeparation in sortedVideoSeparationList)
                {
                    VideoSeparationCollection.Add(sortedVideoSeparation);
                }
            }
            // 视频导出图片
            else if (SelectedConversionType.VideoConversionTypeKind is VideoConversionTypeKind.VideoExportPicture)
            {
                List<VideoExportPictureModel> sortedVideoExportPictureFileList = await Task.Run(() =>
                {
                    List<VideoExportPictureModel> sortedVideoExportPictureFileList = [.. VideoExportPictureCollection];
                    return SortVideoExportPictureData(sortedVideoExportPictureFileList);
                });
                VideoExportPictureCollection.Clear();
                foreach (VideoExportPictureModel sortedVideoExportPicture in sortedVideoExportPictureFileList)
                {
                    VideoExportPictureCollection.Add(sortedVideoExportPicture);
                }
            }
        }

        /// <summary>
        /// 对视频转换文件数据进行排序
        /// </summary>
        private List<VideoFormatConversionModel> SortVideoFormatConversionData(List<VideoFormatConversionModel> videoFormatConversionFileList)
        {
            // 按照文件名称排序
            if (string.Equals(SelectedSortRule, SortRuleCollection[1]))
            {
                return SortWay ? [.. videoFormatConversionFileList.OrderBy(item => item.FileName)] : [.. videoFormatConversionFileList.OrderByDescending(item => item.FileName)];
            }
            // 按照文件大小排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[2]))
            {
                return SortWay ? [.. videoFormatConversionFileList.OrderBy(item => item.FileSize)] : [.. videoFormatConversionFileList.OrderByDescending(item => item.FileSize)];
            }
            // 按照视频持续时长排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[3]))
            {
                return SortWay ? [.. videoFormatConversionFileList.OrderBy(item => item.Duration)] : [.. videoFormatConversionFileList.OrderByDescending(item => item.Duration)];
            }
            else
            {
                return videoFormatConversionFileList;
            }
        }

        /// <summary>
        /// 对视频合并文件数据进行排序
        /// </summary>
        private List<VideoConcatFileInfoModel> SortVideoConcatFileInfoData(List<VideoConcatFileInfoModel> videoConcatFileInfoList)
        {
            // 按照文件名称排序
            if (string.Equals(SelectedSortRule, SortRuleCollection[1]))
            {
                return SortWay ? [.. videoConcatFileInfoList.OrderBy(item => item.FileName)] : [.. videoConcatFileInfoList.OrderByDescending(item => item.FileName)];
            }
            // 按照文件大小排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[2]))
            {
                return SortWay ? [.. videoConcatFileInfoList.OrderBy(item => item.FileSize)] : [.. videoConcatFileInfoList.OrderByDescending(item => item.FileSize)];
            }
            // 按照视频持续时长排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[3]))
            {
                return SortWay ? [.. videoConcatFileInfoList.OrderBy(item => item.Duration)] : [.. videoConcatFileInfoList.OrderByDescending(item => item.Duration)];
            }
            else
            {
                return videoConcatFileInfoList;
            }
        }

        /// <summary>
        /// 对视频分离文件数据进行排序
        /// </summary>
        private List<VideoSeparationModel> SortVideoSeparationData(List<VideoSeparationModel> videoSeparationFileList)
        {
            // 按照文件名称排序
            if (string.Equals(SelectedSortRule, SortRuleCollection[1]))
            {
                return SortWay ? [.. videoSeparationFileList.OrderBy(item => item.FileName)] : [.. videoSeparationFileList.OrderByDescending(item => item.FileName)];
            }
            // 按照文件大小排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[2]))
            {
                return SortWay ? [.. videoSeparationFileList.OrderBy(item => item.FileSize)] : [.. videoSeparationFileList.OrderByDescending(item => item.FileSize)];
            }
            // 按照视频持续时长排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[3]))
            {
                return SortWay ? [.. videoSeparationFileList.OrderBy(item => item.Duration)] : [.. videoSeparationFileList.OrderByDescending(item => item.Duration)];
            }
            else
            {
                return videoSeparationFileList;
            }
        }

        /// <summary>
        /// 对视频导出图片文件数据进行排序
        /// </summary>
        private List<VideoExportPictureModel> SortVideoExportPictureData(List<VideoExportPictureModel> videoExportPictureFileList)
        {
            // 按照文件名称排序
            if (string.Equals(SelectedSortRule, SortRuleCollection[1]))
            {
                return SortWay ? [.. videoExportPictureFileList.OrderBy(item => item.FileName)] : [.. videoExportPictureFileList.OrderByDescending(item => item.FileName)];
            }
            // 按照文件大小排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[2]))
            {
                return SortWay ? [.. videoExportPictureFileList.OrderBy(item => item.FileSize)] : [.. videoExportPictureFileList.OrderByDescending(item => item.FileSize)];
            }
            // 按照视频持续时长排序
            else if (string.Equals(SelectedSortRule, SortRuleCollection[3]))
            {
                return SortWay ? [.. videoExportPictureFileList.OrderBy(item => item.Duration)] : [.. videoExportPictureFileList.OrderByDescending(item => item.Duration)];
            }
            else
            {
                return videoExportPictureFileList;
            }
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
