using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using ModernFormatConverter.Extensions.DataType.Class;
using ModernFormatConverter.Extensions.DataType.Enums;
using ModernFormatConverter.Helpers.Root;
using ModernFormatConverter.Models;
using ModernFormatConverter.Services.Root;
using ModernFormatConverter.Views.NotificationTips;
using ModernFormatConverter.Views.Windows;
using ModernFormatConverter.WindowsAPI.ComTypes;
using ModernFormatConverter.WindowsAPI.PInvoke.Kernel32;
using ModernFormatConverter.WindowsAPI.PInvoke.MediaInfo;
using ModernFormatConverter.WindowsAPI.PInvoke.Shell32;
using ModernFormatConverter.WindowsAPI.PInvoke.Shlwapi;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Xml;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

// 抑制 CA1806，CA1822，IDE0060 警告
#pragma warning disable CA1806,CA1822,IDE0060

namespace ModernFormatConverter.Views.Pages
{
    /// <summary>
    /// 文件信息界面
    /// </summary>
    internal sealed partial class FileInformationPage : Page, INotifyPropertyChanged
    {
        #region 第一部分：常量、资源与状态字段

        private readonly string AlbumString = ResourceService.FileInformationResource.GetString("Album");
        private readonly string AlternateGroupString = ResourceService.FileInformationResource.GetString("AlternateGroup");
        private readonly string ApertureString = ResourceService.FileInformationResource.GetString("Aperture");
        private readonly string AperturePriorityString = ResourceService.FileInformationResource.GetString("AperturePriority");
        private readonly string AudioString = ResourceService.FileInformationResource.GetString("Audio");
        private readonly string AutoString = ResourceService.FileInformationResource.GetString("Auto");
        private readonly string AverageString = ResourceService.FileInformationResource.GetString("Average");
        private readonly string BasicString = ResourceService.FileInformationResource.GetString("Basic");
        private readonly string BimodalAverageString = ResourceService.FileInformationResource.GetString("BimodalAverage");
        private readonly string BitDepthString = ResourceService.FileInformationResource.GetString("BitDepth");
        private readonly string BitRateString = ResourceService.FileInformationResource.GetString("BitRate");
        private readonly string BitRateMaximumString = ResourceService.FileInformationResource.GetString("BitRateMaximum");
        private readonly string BitRateModeString = ResourceService.FileInformationResource.GetString("BitRateMode");
        private readonly string BitsPixelFrameString = ResourceService.FileInformationResource.GetString("BitsPixelFrame");
        private readonly string BrightnessString = ResourceService.FileInformationResource.GetString("Brightness");
        private readonly string CameraManufacturerString = ResourceService.FileInformationResource.GetString("CameraManufacturer");
        private readonly string CameraModelString = ResourceService.FileInformationResource.GetString("CameraModel");
        private readonly string CentimeterString = ResourceService.FileInformationResource.GetString("Centimeter");
        private readonly string CfaPatternString = ResourceService.FileInformationResource.GetString("CfaPattern");
        private readonly string ChannelString = ResourceService.FileInformationResource.GetString("Channel");
        private readonly string ChannelLayoutString = ResourceService.FileInformationResource.GetString("ChannelLayout");
        private readonly string ChromaSubsamplingString = ResourceService.FileInformationResource.GetString("ChromaSubsampling");
        private readonly string CodecConfigurationBoxString = ResourceService.FileInformationResource.GetString("CodecConfigurationBox");
        private readonly string CodecIDString = ResourceService.FileInformationResource.GetString("CodecID");
        private readonly string CodecIDInfoString = ResourceService.FileInformationResource.GetString("CodecIDInfo");
        private readonly string ColorIndicatesString = ResourceService.FileInformationResource.GetString("ColorIndicates");
        private readonly string ColorParimariesString = ResourceService.FileInformationResource.GetString("ColorParimaries");
        private readonly string ColorRangeString = ResourceService.FileInformationResource.GetString("ColorRange");
        private readonly string ColorSequentialAreaSensorString = ResourceService.FileInformationResource.GetString("ColorSequentialAreaSensor");
        private readonly string ColorSequentialLinearSensorString = ResourceService.FileInformationResource.GetString("ColorSequentialLinearSensor");
        private readonly string ColorSpaceString = ResourceService.FileInformationResource.GetString("ColorSpace");
        private readonly string CompleteNameString = ResourceService.FileInformationResource.GetString("CompleteName");
        private readonly string CompressionBitsPerPixelString = ResourceService.FileInformationResource.GetString("CompressionBitsPerPixel");
        private readonly string CompressionConfigString = ResourceService.FileInformationResource.GetString("CompressionConfig");
        private readonly string CompressionModeString = ResourceService.FileInformationResource.GetString("CompressionMode");
        private readonly string CountOfEventsString = ResourceService.FileInformationResource.GetString("CountOfEvents");
        private readonly string CountOfLinesString = ResourceService.FileInformationResource.GetString("CountOfLines");
        private readonly string CreateProgramString = ResourceService.FileInformationResource.GetString("CreateProgram");
        private readonly string DateTakenString = ResourceService.FileInformationResource.GetString("DateTaken");
        private readonly string DefaultString = ResourceService.FileInformationResource.GetString("Default");
        private readonly string DirectlyPhotographedString = ResourceService.FileInformationResource.GetString("DirectlyPhotographed");
        private readonly string DisplayAspectRatioString = ResourceService.FileInformationResource.GetString("DisplayAspectRatio");
        private readonly string DragOverContentString = ResourceService.FileInformationResource.GetString("DragOverContent");
        private readonly string DurationString = ResourceService.FileInformationResource.GetString("Duration");
        private readonly string EastLongitudeString = ResourceService.FileInformationResource.GetString("EastLongitude");
        private readonly string EncodedApplicationString = ResourceService.FileInformationResource.GetString("EncodedApplication");
        private readonly string EncodedDateString = ResourceService.FileInformationResource.GetString("EncodedDate");
        private readonly string EncodedLibraryString = ResourceService.FileInformationResource.GetString("EncodedLibrary");
        private readonly string EndTimeString = ResourceService.FileInformationResource.GetString("EndTime");
        private readonly string ExifIFDString = ResourceService.FileInformationResource.GetString("ExifIFD");
        private readonly string ExifString = ResourceService.FileInformationResource.GetString("Exif");
        private readonly string ExposureCompensationString = ResourceService.FileInformationResource.GetString("ExposureCompensation");
        private readonly string ExposureIndexString = ResourceService.FileInformationResource.GetString("ExposureIndex");
        private readonly string ExposureProgramString = ResourceService.FileInformationResource.GetString("ExposureProgram");
        private readonly string ExposureTimeString = ResourceService.FileInformationResource.GetString("ExposureTime");
        private readonly string FileAccessTimeString = ResourceService.FileInformationResource.GetString("FileAccessTime");
        private readonly string FileCreateTimeString = ResourceService.FileInformationResource.GetString("FileCreateTime");
        private readonly string FileModifyTimeString = ResourceService.FileInformationResource.GetString("FileModifyTime");
        private readonly string FileNameString = ResourceService.FileInformationResource.GetString("FileName");
        private readonly string FileSizeString = ResourceService.FileInformationResource.GetString("FileSize");
        private readonly string FileSizeDescriptionString = ResourceService.FileInformationResource.GetString("FileSizeDescription");
        private readonly string FileShareString = ResourceService.FileInformationResource.GetString("FileShare");
        private readonly string FileSpaceUsageString = ResourceService.FileInformationResource.GetString("FileSpaceUsage");
        private readonly string FileTypeString = ResourceService.FileInformationResource.GetString("FileType");
        private readonly string FlashString = ResourceService.FileInformationResource.GetString("FlashMode");
        private readonly string FlashAutoString = ResourceService.FileInformationResource.GetString("FlashAuto");
        private readonly string FlashAutoNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashAutoNoStrobeReturnLight");
        private readonly string FlashAutoRedEyeString = ResourceService.FileInformationResource.GetString("FlashAutoRedEye");
        private readonly string FlashAutoRedEyeNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashAutoRedEyeNoStrobeReturnLight");
        private readonly string FlashAutoRedEyeStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashAutoRedEyeStrobeReturnLight");
        private readonly string FlashAutoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashAutoStrobeReturnLight");
        private readonly string FlashEnergyString = ResourceService.FileInformationResource.GetString("FlashEnergy");
        private readonly string FlashForceString = ResourceService.FileInformationResource.GetString("FlashForce");
        private readonly string FlashForceNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashForceNoStrobeReturnLight");
        private readonly string FlashForceRedEyeString = ResourceService.FileInformationResource.GetString("FlashForceRedEye");
        private readonly string FlashForceRedEyeNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashForceRedEyeNoStrobeReturnLight");
        private readonly string FlashForceRedEyeStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashForceRedEyeStrobeReturnLight");
        private readonly string FlashForceStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashForceStrobeReturnLight");
        private readonly string FlashLampString = ResourceService.FileInformationResource.GetString("FlashLamp");
        private readonly string FlashModeString = ResourceService.FileInformationResource.GetString("FlashMode");
        private readonly string FlashNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashNoStrobeReturnLight");
        private readonly string FlashRedEyeString = ResourceService.FileInformationResource.GetString("FlashRedEye");
        private readonly string FlashRedEyeNoStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashRedEyeNoStrobeReturnLight");
        private readonly string FlashRedEyeStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashRedEyeStrobeReturnLight");
        private readonly string FlashStrobeReturnLightString = ResourceService.FileInformationResource.GetString("FlashStrobeReturnLight");
        private readonly string FlashPixVersionString = ResourceService.FileInformationResource.GetString("FlashPixVersion");
        private readonly string FluorescentLampString = ResourceService.FileInformationResource.GetString("FluorescentLamp");
        private readonly string FNumberString = ResourceService.FileInformationResource.GetString("FNumber");
        private readonly string FocalLengthIn35mmFormatString = ResourceService.FileInformationResource.GetString("FocalLengthIn35mmFormat");
        private readonly string FocalLengthString = ResourceService.FileInformationResource.GetString("FocalLength");
        private readonly string FormatCompressionString = ResourceService.FileInformationResource.GetString("FormatCompression");
        private readonly string FormatInfoString = ResourceService.FileInformationResource.GetString("FormatInfo");
        private readonly string FormatProfileString = ResourceService.FileInformationResource.GetString("FormatProfile");
        private readonly string FormatVersionString = ResourceService.FileInformationResource.GetString("FormatVersion");
        private readonly string FormatString = ResourceService.FileInformationResource.GetString("Format");
        private readonly string FrameRateString = ResourceService.FileInformationResource.GetString("FrameRate");
        private readonly string FrameRateModeString = ResourceService.FileInformationResource.GetString("FrameRateMode");
        private readonly string GPSAltitudeRefString = ResourceService.FileInformationResource.GetString("GPSAltitudeRef");
        private readonly string GPSAltitudeString = ResourceService.FileInformationResource.GetString("GPSAltitude");
        private readonly string GPSDateStampString = ResourceService.FileInformationResource.GetString("GPSDateStamp");
        private readonly string GPSLatitudeRefString = ResourceService.FileInformationResource.GetString("GPSLatitudeRef");
        private readonly string GPSLatitudeString = ResourceService.FileInformationResource.GetString("GPSLatitude");
        private readonly string GPSLongitudeRefString = ResourceService.FileInformationResource.GetString("GPSLongitudeRef");
        private readonly string GPSLongitudeString = ResourceService.FileInformationResource.GetString("GPSLongitude");
        private readonly string GPSProcessingMethodString = ResourceService.FileInformationResource.GetString("GPSProcessingMethod");
        private readonly string GPSString = ResourceService.FileInformationResource.GetString("GPS");
        private readonly string GPSTimeStampString = ResourceService.FileInformationResource.GetString("GPSTimeStamp");
        private readonly string HeightString = ResourceService.FileInformationResource.GetString("Height");
        private readonly string HorizontalModeString = ResourceService.FileInformationResource.GetString("HorizontalMode");
        private readonly string IDString = ResourceService.FileInformationResource.GetString("ID");
        private readonly string IFD0String = ResourceService.FileInformationResource.GetString("IFD0");
        private readonly string ImageString = ResourceService.FileInformationResource.GetString("Image");
        private readonly string IncandescentLampString = ResourceService.FileInformationResource.GetString("IncandescentLamp");
        private readonly string InchString = ResourceService.FileInformationResource.GetString("Inch");
        private readonly string ISOSpeedString = ResourceService.FileInformationResource.GetString("ISOSpeed");
        private readonly string LightSourceString = ResourceService.FileInformationResource.GetString("LightSource");
        private readonly string ManualString = ResourceService.FileInformationResource.GetString("Manual");
        private readonly string MatrixCoefficientsString = ResourceService.FileInformationResource.GetString("MatrixCoefficients");
        private readonly string MaxApertureString = ResourceService.FileInformationResource.GetString("MaxAperture");
        private readonly string MaximumCountOfLinesPerEventString = ResourceService.FileInformationResource.GetString("MaximumCountOfLinesPerEvent");
        private readonly string MaximumFrameRateString = ResourceService.FileInformationResource.GetString("MaximumFrameRate");
        private readonly string MeterString = ResourceService.FileInformationResource.GetString("Meter");
        private readonly string MeteringModeString = ResourceService.FileInformationResource.GetString("MeteringMode");
        private readonly string MillimeterString = ResourceService.FileInformationResource.GetString("Millimeter");
        private readonly string MinimumDurationPerEventString = ResourceService.FileInformationResource.GetString("MinimumDurationPerEvent");
        private readonly string MinimumFrameRateString = ResourceService.FileInformationResource.GetString("MinimumFrameRate");
        private readonly string MultiSpotString = ResourceService.FileInformationResource.GetString("MultiSpot");
        private readonly string NoFlashString = ResourceService.FileInformationResource.GetString("NoFlash");
        private readonly string NoFlashAutoString = ResourceService.FileInformationResource.GetString("NoFlashAuto");
        private readonly string NoFlashFeatureString = ResourceService.FileInformationResource.GetString("NoFlashFeature");
        private readonly string NoFlashForceString = ResourceService.FileInformationResource.GetString("NoFlashForce");
        private readonly string NoMultiFileString = ResourceService.FileInformationResource.GetString("NoMultiFile");
        private readonly string NormalString = ResourceService.FileInformationResource.GetString("Normal");
        private readonly string NoString = ResourceService.FileInformationResource.GetString("No");
        private readonly string NorthLatitudeString = ResourceService.FileInformationResource.GetString("NorthLatitude");
        private readonly string NoUnitString = ResourceService.FileInformationResource.GetString("NoUnit");
        private readonly string OECFString = ResourceService.FileInformationResource.GetString("OECF");
        private readonly string OneChipColorAreaSensorString = ResourceService.FileInformationResource.GetString("OneChipColorAreaSensor");
        private readonly string OperationProgramString = ResourceService.FileInformationResource.GetString("OperationProgram");
        private readonly string OtherString = ResourceService.FileInformationResource.GetString("Other");
        private readonly string OverallBitRateString = ResourceService.FileInformationResource.GetString("OverallBitRate");
        private readonly string OverviewString = ResourceService.FileInformationResource.GetString("Overview");
        private readonly string ParsingFileInformationString = ResourceService.FileInformationResource.GetString("ParsingFileInformation");
        private readonly string PartialString = ResourceService.FileInformationResource.GetString("Partial");
        private readonly string PatternString = ResourceService.FileInformationResource.GetString("Pattern");
        private readonly string PerformerString = ResourceService.FileInformationResource.GetString("Performer");
        private readonly string RecordedDateString = ResourceService.FileInformationResource.GetString("RecordedDate");
        private readonly string ReservedString = ResourceService.FileInformationResource.GetString("Reserved");
        private readonly string ResolutionUnitString = ResourceService.FileInformationResource.GetString("ResolutionUnit");
        private readonly string SamplingRateString = ResourceService.FileInformationResource.GetString("SamplingRate");
        private readonly string SeaLevelAboveString = ResourceService.FileInformationResource.GetString("SeaLevelAbove");
        private readonly string SeaLevelBelowString = ResourceService.FileInformationResource.GetString("SeaLevelBelow");
        private readonly string SecondString = ResourceService.FileInformationResource.GetString("Second");
        private readonly string SelectFileString = ResourceService.FileInformationResource.GetString("SelectFile");
        private readonly string SceneTypeString = ResourceService.FileInformationResource.GetString("SceneType");
        private readonly string SenseMethodString = ResourceService.FileInformationResource.GetString("SenseMethod");
        private readonly string ShutterPriorityString = ResourceService.FileInformationResource.GetString("ShutterPriority");
        private readonly string ShutterSpeedString = ResourceService.FileInformationResource.GetString("ShutterSpeed");
        private readonly string SourceDurationString = ResourceService.FileInformationResource.GetString("SourceDuration");
        private readonly string SourceStreamSizeString = ResourceService.FileInformationResource.GetString("SourceStreamSize");
        private readonly string SouthLatitudeString = ResourceService.FileInformationResource.GetString("SouthLatitude");
        private readonly string SpaceUsageDescriptionString = ResourceService.FileInformationResource.GetString("SpaceUsageDescription");
        private readonly string SpectralSenseString = ResourceService.FileInformationResource.GetString("SpectralSense");
        private readonly string SpatialFrequencyResponseString = ResourceService.FileInformationResource.GetString("SpatialFrequencyResponse");
        private readonly string SpotString = ResourceService.FileInformationResource.GetString("Spot");
        private readonly string StandardLightAString = ResourceService.FileInformationResource.GetString("StandardLightA");
        private readonly string StandardLightBString = ResourceService.FileInformationResource.GetString("StandardLightB");
        private readonly string StandardLightCString = ResourceService.FileInformationResource.GetString("StandardLightC");
        private readonly string StandardLightD55String = ResourceService.FileInformationResource.GetString("StandardLightD55");
        private readonly string StandardLightD65String = ResourceService.FileInformationResource.GetString("StandardLightD65");
        private readonly string StandardLightD75String = ResourceService.FileInformationResource.GetString("StandardLightD75");
        private readonly string StartTimeString = ResourceService.FileInformationResource.GetString("StartTime");
        private readonly string StreamSizeString = ResourceService.FileInformationResource.GetString("StreamSize");
        private readonly string SubjectDistanceString = ResourceService.FileInformationResource.GetString("SubjectDistance");
        private readonly string SunlightString = ResourceService.FileInformationResource.GetString("Sunlight");
        private readonly string TextString = ResourceService.FileInformationResource.GetString("Text");
        private readonly string ThreeChipColorAreaSensorString = ResourceService.FileInformationResource.GetString("ThreeChipColorAreaSensor");
        private readonly string TrackNameString = ResourceService.FileInformationResource.GetString("TrackName");
        private readonly string TransferCharacteristicsString = ResourceService.FileInformationResource.GetString("TransferCharacteristics");
        private readonly string TrilinearSensorString = ResourceService.FileInformationResource.GetString("TrilinearSensor");
        private readonly string TwoChipColorAreaSensorString = ResourceService.FileInformationResource.GetString("TwoChipColorAreaSensor");
        private readonly string UniqueIDString = ResourceService.FileInformationResource.GetString("UniqueID");
        private readonly string UnknownString = ResourceService.FileInformationResource.GetString("Unknown");
        private readonly string VerticalModeString = ResourceService.FileInformationResource.GetString("VerticalMode");
        private readonly string VersionString = ResourceService.FileInformationResource.GetString("Version");
        private readonly string VideoString = ResourceService.FileInformationResource.GetString("Video");
        private readonly string WestLongitudeString = ResourceService.FileInformationResource.GetString("WestLongitude");
        private readonly string WhiteBalanceString = ResourceService.FileInformationResource.GetString("WhiteBalance");
        private readonly string WidthString = ResourceService.FileInformationResource.GetString("Width");
        private readonly string XResolutionString = ResourceService.FileInformationResource.GetString("XResolution");
        private readonly string YesString = ResourceService.FileInformationResource.GetString("Yes");
        private readonly string YResolutionString = ResourceService.FileInformationResource.GetString("YResolution");
        private readonly SynchronizationContext synchronizationContext = SynchronizationContext.Current;
        private readonly IDataTransferManagerInterop dataTransferManagerInterop = (IDataTransferManagerInterop)WindowsRuntimeMarshal.GetActivationFactory(typeof(DataTransferManager));
        private string filePath;

        #endregion 第一部分：常量、资源与状态字段

        #region 第二部分：属性、集合与事件

        private FileInformationResultKind FileInformationResultKind
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileInformationResultKind)));
                }
            }
        }

        public FileTypeKind FileTypeKind
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileTypeKind)));
                }
            }
        }

        private string FileInformationFailedContent
        {
            get;

            set
            {
                if (!string.Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileInformationFailedContent)));
                }
            }
        }

        private ImageSource FileThumbnailImage
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileThumbnailImage)));
                }
            }
        }

        private ImageSource FileAssociateIconImage
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileAssociateIconImage)));
                }
            }
        }

        private string FileName
        {
            get;

            set
            {
                if (!string.Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FileName)));
                }
            }
        }

        private int VideoInformationSelectedIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationSelectedIndex)));
                }
            }
        }

        private int VideoInformationVideoPartSelectedPageIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationVideoPartSelectedPageIndex)));
                }
            }
        }

        private int VideoInformationVideoPartPageCount
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationVideoPartPageCount)));
                }
            }
        }

        private int VideoInformationAudioPartSelectedPageIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationAudioPartSelectedPageIndex)));
                }
            }
        }

        private int VideoInformationAudioPartPageCount
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationAudioPartPageCount)));
                }
            }
        }

        private int VideoInformationTextPartSelectedPageIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationTextPartSelectedPageIndex)));
                }
            }
        }

        private int VideoInformationTextPartPageCount
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoInformationTextPartPageCount)));
                }
            }
        }

        private string VideoOverviewInformation
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VideoOverviewInformation)));
                }
            }
        }

        private bool IsVideoOverviewInformationExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsVideoOverviewInformationExisted)));
                }
            }
        }

        private int AudioInformationSelectedIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AudioInformationSelectedIndex)));
                }
            }
        }

        private int AudioInformationAudioPartSelectedPageIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AudioInformationAudioPartSelectedPageIndex)));
                }
            }
        }

        private int AudioInformationAudioPartPageCount
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AudioInformationAudioPartPageCount)));
                }
            }
        }

        private string AudioOverviewInformation
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AudioOverviewInformation)));
                }
            }
        }

        private bool IsAudioOverviewInformationExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAudioOverviewInformationExisted)));
                }
            }
        }

        private int TextInformationSelectedIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TextInformationSelectedIndex)));
                }
            }
        }

        private string TextOverviewInformation
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TextOverviewInformation)));
                }
            }
        }

        private bool IsTextOverviewInformationExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsTextOverviewInformationExisted)));
                }
            }
        }

        private int ImageInformationSelectedIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageInformationSelectedIndex)));
                }
            }
        }

        private int ImageInformationImagePartSelectedPageIndex
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageInformationImagePartSelectedPageIndex)));
                }
            }
        }

        private int ImageInformationImagePartPageCount
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageInformationImagePartPageCount)));
                }
            }
        }

        private string ImageOverviewInformation
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageOverviewInformation)));
                }
            }
        }

        private bool IsImageOverviewInformationExisted
        {
            get;

            set
            {
                if (!Equals(field, value))
                {
                    field = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsImageOverviewInformationExisted)));
                }
            }
        }

        private List<List<FileInformationInfoModel>> VideoInformationVideoPartPageList { get; } = [];

        private List<List<FileInformationInfoModel>> VideoInformationAudioPartPageList { get; } = [];

        private List<List<FileInformationInfoModel>> VideoInformationTextPartPageList { get; } = [];

        private List<List<FileInformationInfoModel>> AudioInformationAudioPartPageList { get; } = [];

        private List<List<FileInformationInfoModel>> ImageInformationImagePartPageList { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> BasicInformationCollection { get; } = [];

        private StringCollection VideoInformationTabCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> VideoInformationBasicPartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> VideoInformationVideoPartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> VideoInformationAudioPartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> VideoInformationTextPartCollection { get; } = [];

        private StringCollection AudioInformationTabCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> AudioInformationBasicPartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> AudioInformationAudioPartCollection { get; } = [];

        private StringCollection TextInformationTabCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> TextInformationTextPartCollection { get; } = [];

        private StringCollection ImageInformationTabCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> ImageInformationBasicPartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoModel> ImageInformationImagePartCollection { get; } = [];

        private WinRTObservableCollection<FileInformationInfoGroupModel> ImageInformationExifPartCollection { get; } = [];

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion 第二部分：属性、集合与事件

        #region 第三部分：构造函数

        internal FileInformationPage()
        {
            InitializeComponent();
            InitializeData();
        }

        #endregion 第三部分：构造函数

        #region 第四部分：父类虚方法重写

        /// <summary>
        /// 设置拖动的数据的可视表示形式
        /// </summary>
        protected override async void OnDragOver(Microsoft.UI.Xaml.DragEventArgs args)
        {
            base.OnDragEnter(args);
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();

            try
            {
                if (FileInformationResultKind is FileInformationResultKind.Parsing)
                {
                    args.AcceptedOperation = DataPackageOperation.None;
                    args.DragUIOverride.IsCaptionVisible = true;
                    args.DragUIOverride.IsContentVisible = false;
                    args.DragUIOverride.IsGlyphVisible = true;
                    args.DragUIOverride.Caption = ParsingFileInformationString;
                }
                else
                {
                    if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count is 1)
                    {
                        args.AcceptedOperation = DataPackageOperation.Copy;
                        args.DragUIOverride.IsCaptionVisible = true;
                        args.DragUIOverride.IsContentVisible = false;
                        args.DragUIOverride.IsGlyphVisible = true;
                        args.DragUIOverride.Caption = DragOverContentString;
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
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OnDragOver), 1, e);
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
        protected override async void OnDrop(Microsoft.UI.Xaml.DragEventArgs args)
        {
            base.OnDrop(args);
            DragOperationDeferral dragOperationDeferral = args.GetDeferral();
            filePath = string.Empty;

            try
            {
                if (await GetDragDropSelectedFileCollectionAsync(args.DataView) is ReadOnlyCollection<string> fileCollection && fileCollection.Count is 1)
                {
                    filePath = fileCollection[0];
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OnDrop), 1, e);
            }
            finally
            {
                args.Handled = true;
                dragOperationDeferral.Complete();
            }

            if (File.Exists(filePath))
            {
                FileName = Path.GetFileName(filePath);
                await GetFileInformationAsync(filePath);
            }
        }

        #endregion 第四部分：父类虚方法重写

        #region 第五部分：挂载事件处理

        /// <summary>
        /// 打开本地文件
        /// </summary>
        private async void OnOpenFileClicked(object sender, RoutedEventArgs args)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = false,
                Title = SelectFileString
            };
            if (openFileDialog.ShowDialog() is DialogResult.OK && !string.IsNullOrEmpty(openFileDialog.FileName) && File.Exists(openFileDialog.FileName))
            {
                filePath = openFileDialog.FileName;
                FileName = Path.GetFileName(filePath);
                await GetFileInformationAsync(filePath);
            }
            openFileDialog.Dispose();
        }

        /// <summary>
        /// 查看使用说明
        /// </summary>
        private async void OnUseInstructionClicked(object sender, RoutedEventArgs args)
        {
            await Task.Delay(300);
            if (!FileInformationSplitView.IsPaneOpen)
            {
                FileInformationSplitView.IsPaneOpen = true;
            }
        }

        /// <summary>
        /// 打开文件属性页面
        /// </summary>
        private void OnFilePropertiesClicked(object sender, RoutedEventArgs args)
        {
            OpenFileProperties(filePath);
        }

        /// <summary>
        /// 文件定位
        /// </summary>
        private void OnOpenFileLocationClicked(object sender, RoutedEventArgs args)
        {
            OpenFileLocation(filePath);
        }

        /// <summary>
        /// 分享文件
        /// </summary>
        private async void OnShareClicked(object sender, RoutedEventArgs args)
        {
            if (File.Exists(filePath))
            {
                if (DataTransferManager.IsSupported() && !RuntimeHelper.IsElevated)
                {
                    try
                    {
                        ReadOnlyCollection<StorageFile> fileList = new([await StorageFile.GetFileFromPathAsync(filePath)]);
                        if (fileList is not null && fileList.Count > 0)
                        {
                            ShowShareUI(fileList);
                        }
                    }
                    catch (Exception e)
                    {
                        LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OnShareClicked), 1, e);
                    }
                }
                else
                {
                    bool copyResult = CopyPasteHelper.CopyFileToClipBoard(new([filePath]));
                    await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(copyResult));
                }
            }
        }

        /// <summary>
        /// 复制基本信息到剪贴板
        /// </summary>
        private async void OnBasicInformationCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(BasicInformationCollection)) is string basicInformation && !string.IsNullOrEmpty(basicInformation))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(basicInformation)));
            }
        }

        /// <summary>
        /// 复制视频信息——基本部分到剪贴板
        /// </summary>
        private async void OnVideoInformationBasicPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(VideoInformationBasicPartCollection)) is string videoInformationBasicPart && !string.IsNullOrEmpty(videoInformationBasicPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(videoInformationBasicPart)));
            }
        }

        /// <summary>
        /// 复制视频信息——视频部分到剪贴板
        /// </summary>
        private async void OnVideoInformationVideoPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(VideoInformationVideoPartCollection)) is string videoInformationVideoPart && !string.IsNullOrEmpty(videoInformationVideoPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(videoInformationVideoPart)));
            }
        }

        /// <summary>
        /// 复制视频信息——音频部分到剪贴板
        /// </summary>
        private async void OnVideoInformationAudioPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(VideoInformationAudioPartCollection)) is string videoInformationAudioPart && !string.IsNullOrEmpty(videoInformationAudioPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(videoInformationAudioPart)));
            }
        }

        /// <summary>
        /// 复制视频信息——文本部分到剪贴板
        /// </summary>
        private async void OnVideoInformationTextPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(VideoInformationTextPartCollection)) is string videoInformationTextPart && !string.IsNullOrEmpty(videoInformationTextPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(videoInformationTextPart)));
            }
        }

        /// <summary>
        /// 复制视频信息——总览部分到剪贴板
        /// </summary>
        private async void OnVideoInformationOverviewPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (!string.IsNullOrEmpty(VideoOverviewInformation))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(VideoOverviewInformation)));
            }
        }

        /// <summary>
        /// 视频信息选中项发生变化时触发的事件
        /// </summary>
        private void OnVideoInformationSelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            if (sender is TabView tabView && !Equals(VideoInformationSelectedIndex, tabView.SelectedIndex))
            {
                VideoInformationSelectedIndex = tabView.SelectedIndex;
            }
        }

        /// <summary>
        /// 视频信息——视频部分页面位置发生变化后触发的事件
        /// </summary>
        private void OnVideoInformationVideoPartSelectedIndexChanged(PagerControl sender, PagerControlSelectedIndexChangedEventArgs args)
        {
            if (!Equals(VideoInformationVideoPartSelectedPageIndex, sender.SelectedPageIndex))
            {
                VideoInformationVideoPartSelectedPageIndex = sender.SelectedPageIndex;
                if (VideoInformationVideoPartSelectedPageIndex >= 0 && VideoInformationVideoPartSelectedPageIndex < VideoInformationVideoPartPageList.Count)
                {
                    VideoInformationVideoPartCollection.Clear();
                    foreach (FileInformationInfoModel videoInformationVideoPart in VideoInformationVideoPartPageList[VideoInformationVideoPartSelectedPageIndex])
                    {
                        VideoInformationVideoPartCollection.Add(videoInformationVideoPart);
                    }
                }
            }
        }

        /// <summary>
        /// 视频信息——音频部分页面位置发生变化后触发的事件
        /// </summary>
        private void OnVideoInformationAudioPartSelectedIndexChanged(PagerControl sender, PagerControlSelectedIndexChangedEventArgs args)
        {
            if (!Equals(VideoInformationAudioPartSelectedPageIndex, sender.SelectedPageIndex))
            {
                VideoInformationAudioPartSelectedPageIndex = sender.SelectedPageIndex;
                if (VideoInformationAudioPartSelectedPageIndex >= 0 && VideoInformationAudioPartSelectedPageIndex < VideoInformationAudioPartPageList.Count)
                {
                    VideoInformationAudioPartCollection.Clear();
                    foreach (FileInformationInfoModel videoInformationAudioPart in VideoInformationAudioPartPageList[VideoInformationAudioPartSelectedPageIndex])
                    {
                        VideoInformationAudioPartCollection.Add(videoInformationAudioPart);
                    }
                }
            }
        }

        /// <summary>
        /// 视频信息——文本部分页面位置发生变化后触发的事件
        /// </summary>
        private void OnVideoInformationTextPartSelectedIndexChanged(PagerControl sender, PagerControlSelectedIndexChangedEventArgs args)
        {
            if (!Equals(VideoInformationTextPartSelectedPageIndex, sender.SelectedPageIndex))
            {
                VideoInformationTextPartSelectedPageIndex = sender.SelectedPageIndex;
                if (VideoInformationTextPartSelectedPageIndex >= 0 && VideoInformationTextPartSelectedPageIndex < VideoInformationTextPartPageList.Count)
                {
                    VideoInformationTextPartCollection.Clear();
                    foreach (FileInformationInfoModel videoInformationTextPart in VideoInformationTextPartPageList[VideoInformationTextPartSelectedPageIndex])
                    {
                        VideoInformationTextPartCollection.Add(videoInformationTextPart);
                    }
                }
            }
        }

        /// <summary>
        /// 复制音频信息——基本部分到剪贴板
        /// </summary>
        private async void OnAudioInformationBasicPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(AudioInformationBasicPartCollection)) is string audioInformationBasicPart && !string.IsNullOrEmpty(audioInformationBasicPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(audioInformationBasicPart)));
            }
        }

        /// <summary>
        /// 复制音频信息——音频部分到剪贴板
        /// </summary>
        private async void OnAudioDetailAudioInfoCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(AudioInformationAudioPartCollection)) is string audioInformationAudioPart && !string.IsNullOrEmpty(audioInformationAudioPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(audioInformationAudioPart)));
            }
        }

        /// <summary>
        /// 复制音频总览信息到剪贴板
        /// </summary>
        private async void OnAudioOverviewInfoCopyClicked(object sender, RoutedEventArgs args)
        {
            if (!string.IsNullOrEmpty(AudioOverviewInformation))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(AudioOverviewInformation)));
            }
        }

        /// <summary>
        /// 音频信息选中项发生变化时触发的事件
        /// </summary>
        private void OnAudioInformationSelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            if (sender is TabView tabView && !Equals(AudioInformationSelectedIndex, tabView.SelectedIndex))
            {
                AudioInformationSelectedIndex = tabView.SelectedIndex;
            }
        }

        /// <summary>
        /// 视频信息——音频部分页面位置发生变化后触发的事件
        /// </summary>
        private void OnAudioInformationAudioPartSelectedIndexChanged(PagerControl sender, PagerControlSelectedIndexChangedEventArgs args)
        {
            if (!Equals(AudioInformationAudioPartSelectedPageIndex, sender.SelectedPageIndex))
            {
                AudioInformationAudioPartSelectedPageIndex = sender.SelectedPageIndex;
                if (AudioInformationAudioPartSelectedPageIndex >= 0 && AudioInformationAudioPartSelectedPageIndex < AudioInformationAudioPartPageList.Count)
                {
                    AudioInformationAudioPartCollection.Clear();
                    foreach (FileInformationInfoModel audioInformationAudioPart in AudioInformationAudioPartPageList[AudioInformationAudioPartSelectedPageIndex])
                    {
                        AudioInformationAudioPartCollection.Add(audioInformationAudioPart);
                    }
                }
            }
        }

        /// <summary>
        /// 复制文本信息——文本部分到剪贴板
        /// </summary>
        private async void OnTextInformationTextPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(TextInformationTextPartCollection)) is string textInformationTextPart && !string.IsNullOrEmpty(textInformationTextPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(textInformationTextPart)));
            }
        }

        /// <summary>
        /// 复制文本总览信息到剪贴板
        /// </summary>
        private async void OnTextOverviewInfoCopyClicked(object sender, RoutedEventArgs args)
        {
            if (!string.IsNullOrEmpty(TextOverviewInformation))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(TextOverviewInformation)));
            }
        }

        /// <summary>
        /// 文本信息选中项发生变化时触发的事件
        /// </summary>
        private void OnTextInformationSelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            if (sender is TabView tabView && !Equals(TextInformationSelectedIndex, tabView.SelectedIndex))
            {
                TextInformationSelectedIndex = tabView.SelectedIndex;
            }
        }

        /// <summary>
        /// 复制图像信息——基本部分到剪贴板
        /// </summary>
        private async void OnImageInformationBasicPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(ImageInformationBasicPartCollection)) is string imageInformationBasicPart && !string.IsNullOrEmpty(imageInformationBasicPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(imageInformationBasicPart)));
            }
        }

        /// <summary>
        /// 复制图像信息——图像部分到剪贴板
        /// </summary>
        private async void OnImageInformationImagePartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationContentAsync(new(ImageInformationImagePartCollection)) is string imageInformationImagePart && !string.IsNullOrEmpty(imageInformationImagePart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(imageInformationImagePart)));
            }
        }

        /// <summary>
        /// 复制图像信息——EXIF 部分到剪贴板
        /// </summary>
        private async void OnImageInformationExifPartCopyClicked(object sender, RoutedEventArgs args)
        {
            if (await GetFileInformationGroupContentAsync(new(ImageInformationExifPartCollection)) is string imageInformationExifPart && !string.IsNullOrEmpty(imageInformationExifPart))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(imageInformationExifPart)));
            }
        }

        /// <summary>
        /// 复制图像总览信息到剪贴板
        /// </summary>
        private async void OnImageOverviewInfoCopyClicked(object sender, RoutedEventArgs args)
        {
            if (!string.IsNullOrEmpty(ImageOverviewInformation))
            {
                await MainWindow.Current.ShowNotificationAsync(new CopyPasteNotificationTip(CopyPasteHelper.CopyTextToClipboard(ImageOverviewInformation)));
            }
        }

        /// <summary>
        /// 图像信息选中项发生变化时触发的事件
        /// </summary>
        private void OnImageInformationSelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            if (sender is TabView tabView && !Equals(ImageInformationSelectedIndex, tabView.SelectedIndex))
            {
                ImageInformationSelectedIndex = tabView.SelectedIndex;
            }
        }

        /// <summary>
        /// 图像信息——图像部分页面位置发生变化后触发的事件
        /// </summary>
        private void OnImageInformationImagePartSelectedIndexChanged(PagerControl sender, PagerControlSelectedIndexChangedEventArgs args)
        {
            if (!Equals(ImageInformationImagePartSelectedPageIndex, sender.SelectedPageIndex))
            {
                ImageInformationImagePartSelectedPageIndex = sender.SelectedPageIndex;
                if (ImageInformationImagePartSelectedPageIndex >= 0 && ImageInformationImagePartSelectedPageIndex < ImageInformationImagePartPageList.Count)
                {
                    ImageInformationImagePartCollection.Clear();
                    foreach (FileInformationInfoModel imageInformationImagePart in ImageInformationImagePartPageList[ImageInformationImagePartSelectedPageIndex])
                    {
                        ImageInformationImagePartCollection.Add(imageInformationImagePart);
                    }
                }
            }
        }

        /// <summary>
        /// 点击关闭按钮关闭使用说明
        /// </summary>
        private void OnCloseClicked(object sender, RoutedEventArgs args)
        {
            if (FileInformationSplitView.IsPaneOpen)
            {
                FileInformationSplitView.IsPaneOpen = false;
            }
        }

        /// <summary>
        /// 在共享操作启动时发生的事件
        /// </summary>
        private void OnDataRequested(DataTransferManager sender, DataRequestedEventArgs args, ReadOnlyCollection<StorageFile> fileCollection)
        {
            DataRequestDeferral dataRequestDeferral = args.Request.GetDeferral();

            try
            {
                args.Request.Data.Properties.Title = FileShareString;
                args.Request.Data.SetStorageItems(fileCollection);
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OnDataRequested), 1, e);
            }
            finally
            {
                dataRequestDeferral.Complete();
            }
        }

        #endregion 第五部分：挂载事件处理

        #region 第六部分：数据操作与业务逻辑

        /// <summary>
        /// 初始化数据
        /// </summary>
        private void InitializeData()
        {
            VideoInformationTabCollection.Add(BasicString);
            VideoInformationTabCollection.Add(VideoString);
            VideoInformationTabCollection.Add(AudioString);
            VideoInformationTabCollection.Add(TextString);
            VideoInformationTabCollection.Add(OverviewString);
            AudioInformationTabCollection.Add(BasicString);
            AudioInformationTabCollection.Add(AudioString);
            AudioInformationTabCollection.Add(OverviewString);
            TextInformationTabCollection.Add(TextString);
            TextInformationTabCollection.Add(OverviewString);
            ImageInformationTabCollection.Add(BasicString);
            ImageInformationTabCollection.Add(ImageString);
            ImageInformationTabCollection.Add(ExifString);
            ImageInformationTabCollection.Add(OverviewString);
        }

        /// <summary>
        /// 重置数据
        /// </summary>
        private void ResetData()
        {
            FileTypeKind = FileTypeKind.None;
            FileInformationFailedContent = string.Empty;
            FileThumbnailImage = null;
            FileAssociateIconImage = null;

            BasicInformationCollection.Clear();

            VideoInformationSelectedIndex = 0;
            VideoInformationVideoPartSelectedPageIndex = 0;
            VideoInformationAudioPartSelectedPageIndex = 0;
            VideoInformationTextPartSelectedPageIndex = 0;
            VideoInformationVideoPartPageCount = 0;
            VideoInformationAudioPartPageCount = 0;
            VideoInformationTextPartPageCount = 0;
            VideoOverviewInformation = string.Empty;
            IsVideoOverviewInformationExisted = false;
            VideoInformationVideoPartPageList.Clear();
            VideoInformationAudioPartPageList.Clear();
            VideoInformationTextPartPageList.Clear();
            VideoInformationBasicPartCollection.Clear();
            VideoInformationVideoPartCollection.Clear();
            VideoInformationAudioPartCollection.Clear();
            VideoInformationTextPartCollection.Clear();

            AudioInformationSelectedIndex = 0;
            AudioInformationAudioPartPageCount = 0;
            AudioInformationAudioPartSelectedPageIndex = 0;
            AudioOverviewInformation = string.Empty;
            IsAudioOverviewInformationExisted = false;
            AudioInformationAudioPartPageList.Clear();
            AudioInformationBasicPartCollection.Clear();
            AudioInformationAudioPartCollection.Clear();

            TextInformationSelectedIndex = 0;
            TextOverviewInformation = string.Empty;
            IsTextOverviewInformationExisted = false;
            TextInformationTextPartCollection.Clear();

            ImageInformationSelectedIndex = 0;
            ImageInformationImagePartSelectedPageIndex = 0;
            ImageInformationImagePartPageCount = 0;
            ImageOverviewInformation = string.Empty;
            IsImageOverviewInformationExisted = false;
            ImageInformationImagePartPageList.Clear();
            ImageInformationBasicPartCollection.Clear();
            ImageInformationImagePartCollection.Clear();
            ImageInformationExifPartCollection.Clear();
        }

        /// <summary>
        /// 获取文件信息
        /// </summary>
        private async Task GetFileInformationAsync(string filePath)
        {
            FileInformationResultKind = FileInformationResultKind.Parsing;
            UpdateAnimatedVisualState(true);
            ResetData();

            FileThumbnailImage = await GetFileThumbnailImageAsync(filePath);
            FileAssociateIconImage = await GetFileAssociateIconImageAsync(filePath);
            FileTypeKind = await GetFileTypeKindAsync(filePath);

            // 基本信息
            BasicInformationCollection.Add(new() { ClassName = FileNameString, Content = FileName });
            if (await GetBasicInformationCollectionAsync(filePath) is ReadOnlyCollection<FileInformationInfoModel> basicInformationCollection)
            {
                foreach (FileInformationInfoModel basicInformation in basicInformationCollection)
                {
                    BasicInformationCollection.Add(basicInformation);
                }
            }

            if (FileTypeKind is FileTypeKind.VideoFile)
            {
                if (await GetVideoInformationAsync(filePath) is VideoInformation videoInformation)
                {
                    // 视频信息——基本部分
                    if (videoInformation.BasicPartList is not null && videoInformation.BasicPartList.Count > 0)
                    {
                        foreach (FileInformationInfoModel basicInformation in videoInformation.BasicPartList)
                        {
                            VideoInformationBasicPartCollection.Add(basicInformation);
                        }
                    }

                    // 视频信息——视频部分
                    if (videoInformation.VideoPartPageList is not null && videoInformation.VideoPartPageList.Count > 0)
                    {
                        VideoInformationVideoPartPageCount = videoInformation.VideoPartPageList.Count;
                        VideoInformationVideoPartPageList.AddRange(videoInformation.VideoPartPageList);
                        VideoInformationVideoPartSelectedPageIndex = 0;

                        if (VideoInformationVideoPartSelectedPageIndex >= 0 && VideoInformationVideoPartSelectedPageIndex < VideoInformationVideoPartPageList.Count)
                        {
                            foreach (FileInformationInfoModel videoInformationVideoPart in VideoInformationVideoPartPageList[VideoInformationVideoPartSelectedPageIndex])
                            {
                                VideoInformationVideoPartCollection.Add(videoInformationVideoPart);
                            }
                        }
                    }

                    // 视频信息——音频部分
                    if (videoInformation.AudioPartPageList is not null && videoInformation.AudioPartPageList.Count > 0)
                    {
                        VideoInformationAudioPartPageCount = videoInformation.AudioPartPageList.Count;
                        VideoInformationAudioPartPageList.AddRange(videoInformation.AudioPartPageList);
                        VideoInformationAudioPartSelectedPageIndex = 0;

                        if (VideoInformationAudioPartSelectedPageIndex >= 0 && VideoInformationAudioPartSelectedPageIndex < VideoInformationAudioPartPageList.Count)
                        {
                            foreach (FileInformationInfoModel videoInformationAudioPart in VideoInformationAudioPartPageList[VideoInformationAudioPartSelectedPageIndex])
                            {
                                VideoInformationAudioPartCollection.Add(videoInformationAudioPart);
                            }
                        }
                    }

                    // 视频信息——文本部分
                    if (videoInformation.TextPartPageList is not null && videoInformation.TextPartPageList.Count > 0)
                    {
                        VideoInformationTextPartPageCount = videoInformation.TextPartPageList.Count;
                        VideoInformationTextPartPageList.AddRange(videoInformation.TextPartPageList);
                        VideoInformationTextPartSelectedPageIndex = 0;

                        if (VideoInformationTextPartSelectedPageIndex >= 0 && VideoInformationTextPartSelectedPageIndex < VideoInformationTextPartPageList.Count)
                        {
                            foreach (FileInformationInfoModel videoInformationTextPart in VideoInformationTextPartPageList[VideoInformationTextPartSelectedPageIndex])
                            {
                                VideoInformationTextPartCollection.Add(videoInformationTextPart);
                            }
                        }
                    }

                    // 视频信息——总览部分
                    if (!string.IsNullOrEmpty(videoInformation.OverviewInformation))
                    {
                        VideoOverviewInformation = videoInformation.OverviewInformation;
                        IsVideoOverviewInformationExisted = true;
                    }
                }
            }
            else if (FileTypeKind is FileTypeKind.AudioFile)
            {
                if (await GetAudioInformationAsync(filePath) is AudioInformation audioInformation)
                {
                    // 音频信息——基本部分
                    if (audioInformation.BasicPartList is not null && audioInformation.BasicPartList.Count > 0)
                    {
                        foreach (FileInformationInfoModel basicInformation in audioInformation.BasicPartList)
                        {
                            AudioInformationBasicPartCollection.Add(basicInformation);
                        }
                    }

                    // 音频信息——音频部分
                    if (audioInformation.AudioPartPageList is not null && audioInformation.AudioPartPageList.Count > 0)
                    {
                        AudioInformationAudioPartPageCount = audioInformation.AudioPartPageList.Count;
                        AudioInformationAudioPartPageList.AddRange(audioInformation.AudioPartPageList);
                        AudioInformationAudioPartSelectedPageIndex = 0;

                        if (AudioInformationAudioPartSelectedPageIndex >= 0 && AudioInformationAudioPartSelectedPageIndex < AudioInformationAudioPartPageList.Count)
                        {
                            foreach (FileInformationInfoModel audioInformationAudioPart in AudioInformationAudioPartPageList[AudioInformationAudioPartSelectedPageIndex])
                            {
                                AudioInformationAudioPartCollection.Add(audioInformationAudioPart);
                            }
                        }
                    }

                    // 音频信息——总览部分
                    if (!string.IsNullOrEmpty(audioInformation.OverviewInformation))
                    {
                        AudioOverviewInformation = audioInformation.OverviewInformation;
                        IsAudioOverviewInformationExisted = true;
                    }
                }
            }
            else if (FileTypeKind is FileTypeKind.TextFile)
            {
                if (await GetTextInformationAsync(filePath) is TextInformation textInformation)
                {
                    // 文本信息——文本部分
                    if (textInformation.TextPartList is not null && textInformation.TextPartList.Count > 0)
                    {
                        foreach (FileInformationInfoModel textInformationTextPart in textInformation.TextPartList)
                        {
                            TextInformationTextPartCollection.Add(textInformationTextPart);
                        }
                    }

                    // 文本信息——总览部分
                    if (!string.IsNullOrEmpty(textInformation.OverviewInformation))
                    {
                        TextOverviewInformation = textInformation.OverviewInformation;
                        IsTextOverviewInformationExisted = true;
                    }
                }
            }
            else if (FileTypeKind is FileTypeKind.ImageFile)
            {
                if (await GetImageInformationAsync(filePath) is ImageInformation imageInformation)
                {
                    // 图像信息——总览部分
                    if (imageInformation.BasicPartList is not null && imageInformation.BasicPartList.Count > 0)
                    {
                        foreach (FileInformationInfoModel basicInformation in imageInformation.BasicPartList)
                        {
                            ImageInformationBasicPartCollection.Add(basicInformation);
                        }
                    }

                    // 图像信息——图像部分
                    if (imageInformation.ImagePartPageList is not null && imageInformation.ImagePartPageList.Count > 0)
                    {
                        ImageInformationImagePartPageCount = imageInformation.ImagePartPageList.Count;
                        ImageInformationImagePartPageList.AddRange(imageInformation.ImagePartPageList);
                        ImageInformationImagePartSelectedPageIndex = 0;

                        if (ImageInformationImagePartSelectedPageIndex >= 0 && ImageInformationImagePartSelectedPageIndex < ImageInformationImagePartPageList.Count)
                        {
                            foreach (FileInformationInfoModel imageInformationImagePart in ImageInformationImagePartPageList[ImageInformationImagePartSelectedPageIndex])
                            {
                                ImageInformationImagePartCollection.Add(imageInformationImagePart);
                            }
                        }
                    }

                    // 图像信息——EXIF 部分
                    if (imageInformation.ExifPartList is not null && imageInformation.ExifPartList.Count > 0)
                    {
                        foreach (FileInformationInfoGroupModel exifPart in imageInformation.ExifPartList)
                        {
                            ImageInformationExifPartCollection.Add(exifPart);
                        }
                    }

                    // 图像信息——总览部分
                    if (!string.IsNullOrEmpty(imageInformation.OverviewInformation))
                    {
                        ImageOverviewInformation = imageInformation.OverviewInformation;
                        IsImageOverviewInformationExisted = true;
                    }
                }
            }

            FileInformationResultKind = BasicInformationCollection.Count > 0 ? FileInformationResultKind.HasResult : FileInformationResultKind.Failed;
            UpdateAnimatedVisualState(false);
        }

        /// <summary>
        /// 获取文件缩略图
        /// </summary>
        private async Task<Microsoft.UI.Xaml.Media.Imaging.BitmapImage> GetFileThumbnailImageAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            MemoryStream memoryStream = await Task.Run(() =>
            {
                MemoryStream memoryStream = null;

                try
                {
                    if (File.Exists(filePath) && ThumbnailHelper.GetThumbnailBitmap(filePath, 300) is Bitmap thumbnailBitmap)
                    {
                        memoryStream = new();
                        thumbnailBitmap.Save(memoryStream, ImageFormat.Png);
                        memoryStream.Seek(0, SeekOrigin.Begin);
                        thumbnailBitmap.Dispose();
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetFileThumbnailImageAsync), 1, e);
                }

                return memoryStream;
            });

            if (memoryStream is not null)
            {
                try
                {
                    Microsoft.UI.Xaml.Media.Imaging.BitmapImage bitmapImage = new();
                    bitmapImage.SetSource(memoryStream.AsRandomAccessStream());
                    return bitmapImage;
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetFileThumbnailImageAsync), 2, e);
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
        /// 获取文件关联的所有图标列表
        /// </summary>
        private async Task<Microsoft.UI.Xaml.Media.Imaging.BitmapImage> GetFileAssociateIconImageAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            try
            {
                if (await GetFileAssociateFixSizeIconAsync(filePath, 48) is Icon icon)
                {
                    MemoryStream memoryStream = new();
                    icon.ToBitmap().Save(memoryStream, ImageFormat.Png);
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    icon.Dispose();
                    Microsoft.UI.Xaml.Media.Imaging.BitmapImage bitmapImage = new();
                    bitmapImage.SetSource(memoryStream.AsRandomAccessStream());
                    memoryStream.Dispose();
                    return bitmapImage;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetFileAssociateIconImageAsync), 1, e);
                return null;
            }
        }

        /// <summary>
        /// 获取文件关联图标固定大小资源
        /// </summary>
        private async Task<Icon> GetFileAssociateFixSizeIconAsync(string filePath, int size)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return default;
            }

            try
            {
                SHIL shil = SHIL.SHIL_LARGE;
                if (size is 16)
                {
                    shil = SHIL.SHIL_SMALL;
                }
                else if (size is 32)
                {
                    shil = SHIL.SHIL_LARGE;
                }
                else if (size is 48)
                {
                    shil = SHIL.SHIL_EXTRALARGE;
                }
                else if (size is 256)
                {
                    shil = SHIL.SHIL_JUMBO;
                }

                SHFILEINFO shellInfo = await Task.Run(() =>
                {
                    Shell32Library.SHGetFileInfo(filePath, 0, out SHFILEINFO shellInfo, (uint)Marshal.SizeOf<SHFILEINFO>(), SHGFI.SHGFI_SYSICONINDEX);
                    return shellInfo;
                });
                return Shell32Library.SHGetImageList(shil, typeof(IImageList).GUID, out IImageList imageList) is 0 && imageList.GetIcon(shellInfo.iIcon, 0, out nint hIcon) is 0 ? Icon.FromHandle(hIcon) : null;
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetFileAssociateFixSizeIconAsync), 1, e);
                return null;
            }
        }

        /// <summary>
        /// 获取文件类型
        /// </summary>
        private async Task<FileTypeKind> GetFileTypeKindAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return FileTypeKind.None;
            }

            return await Task.Run(() =>
            {
                FileTypeKind fileTypeKind = FileTypeKind.None;

                try
                {
                    string extension = Path.GetExtension(filePath);
                    if (!string.IsNullOrEmpty(extension))
                    {
                        ShlwapiLibrary.AssocGetPerceivedType(extension, out PERCEIVED type, out _, out _);
                        if (type is PERCEIVED.PERCEIVED_TYPE_VIDEO)
                        {
                            fileTypeKind = FileTypeKind.VideoFile;
                        }
                        else if (type is PERCEIVED.PERCEIVED_TYPE_AUDIO)
                        {
                            fileTypeKind = FileTypeKind.AudioFile;
                        }
                        else if (type is PERCEIVED.PERCEIVED_TYPE_TEXT || type is PERCEIVED.PERCEIVED_TYPE_DOCUMENT)
                        {
                            fileTypeKind = FileTypeKind.TextFile;
                        }
                        else if (type is PERCEIVED.PERCEIVED_TYPE_IMAGE)
                        {
                            fileTypeKind = FileTypeKind.ImageFile;
                        }
                        else
                        {
                            if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                            {
                                if (MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Video, -1) > 0)
                                {
                                    fileTypeKind = FileTypeKind.VideoFile;
                                }
                                else if (MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Audio, -1) > 0)
                                {
                                    fileTypeKind = FileTypeKind.AudioFile;
                                }
                                else if (MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Image, -1) > 0)
                                {
                                    fileTypeKind = FileTypeKind.ImageFile;
                                }
                                else if (MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Text, -1) > 0)
                                {
                                    fileTypeKind = FileTypeKind.TextFile;
                                }

                                MediaInfoLibrary.MediaInfo_Close(handle);
                                MediaInfoLibrary.MediaInfo_Delete(handle);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetFileTypeKindAsync), 1, e);
                }

                return fileTypeKind;
            });
        }

        /// <summary>
        /// 获取文件基本信息
        /// </summary>
        private async Task<ReadOnlyCollection<FileInformationInfoModel>> GetBasicInformationCollectionAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            return await Task.Run(() =>
            {
                List<FileInformationInfoModel> basicInformationList = [];

                try
                {
                    if (File.Exists(filePath))
                    {
                        // 获取文件类型
                        Shell32Library.SHGetFileInfo(filePath, 0, out SHFILEINFO shFileInfo, (uint)Marshal.SizeOf<SHFILEINFO>(), SHGFI.SHGFI_TYPENAME);
                        if (!string.IsNullOrEmpty(shFileInfo.szTypeName))
                        {
                            basicInformationList.Add(new() { ClassName = FileTypeString, Content = string.Format("{0} ({1})", shFileInfo.szTypeName, Path.GetExtension(filePath).ToLowerInvariant()) });
                        }

                        // 获取文件大小
                        FileInfo fileInfo = new(filePath);
                        basicInformationList.Add(new() { ClassName = FileSizeString, Content = string.Format(FileSizeDescriptionString, VolumeSizeHelper.ConvertVolumeSizeToString(fileInfo.Length), fileInfo.Length) });

                        // 获取占用空间
                        string drivePath = Path.GetPathRoot(filePath);
                        if (!string.IsNullOrEmpty(drivePath))
                        {
                            Kernel32Library.GetDiskFreeSpace(drivePath.TrimEnd('\\', '/'), out uint sectorsPerCluster, out uint bytesPerSector, out uint freeClusters, out uint totalClusters);
                            uint clusterSize = sectorsPerCluster * bytesPerSector;
                            long clusters = (fileInfo.Length + clusterSize - 1) / clusterSize;
                            long spaceUsage = clusters * clusterSize;
                            basicInformationList.Add(new() { ClassName = FileSpaceUsageString, Content = string.Format(SpaceUsageDescriptionString, VolumeSizeHelper.ConvertVolumeSizeToString(spaceUsage), spaceUsage) });
                        }

                        // 获取创建时间
                        basicInformationList.Add(new() { ClassName = FileCreateTimeString, Content = fileInfo.CreationTime.ToString("yyyy/MM/dd HH:mm:ss") });

                        // 获取修改时间
                        basicInformationList.Add(new() { ClassName = FileModifyTimeString, Content = fileInfo.LastWriteTime.ToString("yyyy/MM/dd HH:mm:ss") });

                        // 获取访问时间
                        basicInformationList.Add(new() { ClassName = FileAccessTimeString, Content = fileInfo.LastAccessTime.ToString("yyyy/MM/dd HH:mm:ss") });
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetBasicInformationCollectionAsync), 1, e);
                }

                return basicInformationList.AsReadOnly();
            });
        }

        /// <summary>
        /// 获取视频文件基本信息
        /// </summary>
        private async Task<VideoInformation> GetVideoInformationAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            return await Task.Run(async () =>
            {
                VideoInformation videoInformation = new();

                try
                {
                    if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                    {
                        // 视频信息——基本部分
                        string completeName = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "CompleteName", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(completeName))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = CompleteNameString, Content = completeName });
                        }
                        string generalFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormat))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FormatString, Content = generalFormat });
                        }
                        string generalFormatVersion = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format_Version", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormatVersion))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FormatVersionString, Content = generalFormatVersion });
                        }
                        string generalFormatProfile = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format_Profile", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormatProfile))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FormatProfileString, Content = generalFormatProfile });
                        }
                        string generalCodecID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "CodecID/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalCodecID))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = CodecIDString, Content = generalCodecID });
                        }
                        string fileSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "FileSize", InfoKind.Text, InfoKind.Name));
                        if (int.TryParse(fileSize, out int fileSizeValue))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(fileSizeValue) });
                        }
                        else if (!string.IsNullOrEmpty(fileSize))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = fileSize });
                        }
                        string uniqueID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "UniqueID", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(uniqueID))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = UniqueIDString, Content = uniqueID });
                        }
                        string encodedDate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Date", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(encodedDate))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = EncodedDateString, Content = encodedDate });
                        }
                        string generalDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Duration", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(generalDuration, out double generalDurationValue))
                        {
                            TimeSpan generalDurationTimeSpan = TimeSpan.FromMilliseconds(generalDurationValue);
                            videoInformation.BasicPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(generalDurationTimeSpan.TotalHours), generalDurationTimeSpan.Minutes, generalDurationTimeSpan.Minutes, generalDurationTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(generalDuration))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = DurationString, Content = generalDuration });
                        }
                        string overallBitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "OverallBitRate/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(overallBitRate))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = OverallBitRateString, Content = overallBitRate });
                        }
                        string generalFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "FrameRate/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFrameRate))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = FrameRateString, Content = generalFrameRate });
                        }
                        string generalStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "StreamSize", InfoKind.Text, InfoKind.Name));
                        if (int.TryParse(generalStreamSize, out int generalStreamSizeValue))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(generalStreamSizeValue) });
                        }
                        else if (!string.IsNullOrEmpty(generalStreamSize))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = StreamSizeString, Content = generalStreamSize });
                        }
                        string recordedDate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Recorded_Date", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(recordedDate))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = RecordedDateString, Content = recordedDate });
                        }
                        string encodedApplication = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Application", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(encodedApplication))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = EncodedApplicationString, Content = encodedApplication });
                        }
                        string generalEncodedLibrary = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Library", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalEncodedLibrary))
                        {
                            videoInformation.BasicPartList.Add(new() { ClassName = EncodedLibraryString, Content = generalEncodedLibrary });
                        }

                        // 视频信息——视频部分
                        int videoCount = MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Video, -1);
                        for (int index = 0; index < videoCount; index++)
                        {
                            List<FileInformationInfoModel> videoPartList = [];
                            string id = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "ID", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(id))
                            {
                                videoPartList.Add(new() { ClassName = IDString, Content = id });
                            }
                            string videoFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Format", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(videoFormat))
                            {
                                videoPartList.Add(new() { ClassName = FormatString, Content = videoFormat });
                            }
                            string formatInfo = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Format/Info", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(formatInfo))
                            {
                                videoPartList.Add(new() { ClassName = FormatInfoString, Content = formatInfo });
                            }
                            string videoFormatProfile = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Format_Profile", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(videoFormatProfile))
                            {
                                videoPartList.Add(new() { ClassName = FormatProfileString, Content = videoFormatProfile });
                            }
                            string videoCodecID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "CodecID/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(videoCodecID))
                            {
                                videoPartList.Add(new() { ClassName = CodecIDString, Content = videoCodecID });
                            }
                            string codecIDInfo = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "CodecID/Info", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(codecIDInfo))
                            {
                                videoPartList.Add(new() { ClassName = CodecIDInfoString, Content = codecIDInfo });
                            }
                            string videoDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(videoDuration, out double videoDurationValue))
                            {
                                TimeSpan videoDurationTimeSpan = TimeSpan.FromMilliseconds(videoDurationValue);
                                videoPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(videoDurationTimeSpan.TotalHours), videoDurationTimeSpan.Minutes, videoDurationTimeSpan.Minutes, videoDurationTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(videoDuration))
                            {
                                videoPartList.Add(new() { ClassName = DurationString, Content = videoDuration });
                            }
                            string sourceDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Source_Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(sourceDuration, out double sourceDurationValue))
                            {
                                TimeSpan sourceDurationTimeSpan = TimeSpan.FromMilliseconds(sourceDurationValue);
                                videoPartList.Add(new() { ClassName = SourceDurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(sourceDurationTimeSpan.TotalHours), sourceDurationTimeSpan.Minutes, sourceDurationTimeSpan.Minutes, sourceDurationTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(sourceDuration))
                            {
                                videoPartList.Add(new() { ClassName = SourceDurationString, Content = sourceDuration });
                            }
                            string bitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "BitRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRate))
                            {
                                videoPartList.Add(new() { ClassName = BitRateString, Content = bitRate });
                            }
                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Width", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(width))
                            {
                                videoPartList.Add(new() { ClassName = WidthString, Content = width });
                            }
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Height", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(height))
                            {
                                videoPartList.Add(new() { ClassName = HeightString, Content = height });
                            }
                            string displayAspectRatio = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "DisplayAspectRatio/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(displayAspectRatio))
                            {
                                videoPartList.Add(new() { ClassName = DisplayAspectRatioString, Content = displayAspectRatio });
                            }
                            string frameRateMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "FrameRate_Mode/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(frameRateMode))
                            {
                                videoPartList.Add(new() { ClassName = FrameRateModeString, Content = frameRateMode });
                            }
                            string videoFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "FrameRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(videoFrameRate))
                            {
                                videoPartList.Add(new() { ClassName = FrameRateString, Content = videoFrameRate });
                            }
                            string minimumFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "FrameRate_Minimum/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(minimumFrameRate))
                            {
                                videoPartList.Add(new() { ClassName = MinimumFrameRateString, Content = minimumFrameRate });
                            }
                            string maximumFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "FrameRate_Maximum/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(maximumFrameRate))
                            {
                                videoPartList.Add(new() { ClassName = MaximumFrameRateString, Content = maximumFrameRate });
                            }
                            string colorSpace = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "ColorSpace", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(colorSpace))
                            {
                                videoPartList.Add(new() { ClassName = ColorSpaceString, Content = colorSpace });
                            }
                            string chromaSubsampling = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "ChromaSubsampling", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(chromaSubsampling))
                            {
                                videoPartList.Add(new() { ClassName = ChromaSubsamplingString, Content = chromaSubsampling });
                            }
                            string bitDepth = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "BitDepth/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitDepth))
                            {
                                videoPartList.Add(new() { ClassName = BitDepthString, Content = bitDepth });
                            }
                            string bitsPxixelFrame = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Bits-(Pixel*Frame)", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitsPxixelFrame))
                            {
                                videoPartList.Add(new() { ClassName = BitsPixelFrameString, Content = bitsPxixelFrame });
                            }
                            string videoStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "StreamSize", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(videoStreamSize, out int videoStreamSizeValue))
                            {
                                videoPartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(videoStreamSizeValue) });
                            }
                            else if (!string.IsNullOrEmpty(videoStreamSize))
                            {
                                videoPartList.Add(new() { ClassName = StreamSizeString, Content = videoStreamSize });
                            }
                            string sourceStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Source_StreamSize", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(sourceStreamSize, out int sourceStreamSizeValue))
                            {
                                videoPartList.Add(new() { ClassName = SourceStreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(sourceStreamSizeValue) });
                            }
                            else if (!string.IsNullOrEmpty(sourceStreamSize))
                            {
                                videoPartList.Add(new() { ClassName = SourceStreamSizeString, Content = sourceStreamSize });
                            }
                            string colorRange = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "colour_range", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(colorRange))
                            {
                                videoPartList.Add(new() { ClassName = ColorRangeString, Content = colorRange });
                            }
                            string videoEncodedLibrary = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "Encoded_Library", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(videoEncodedLibrary))
                            {
                                videoPartList.Add(new() { ClassName = EncodedLibraryString, Content = videoEncodedLibrary });
                            }
                            string colorParimaries = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "colour_primaries", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(colorParimaries))
                            {
                                videoPartList.Add(new() { ClassName = ColorParimariesString, Content = colorParimaries });
                            }
                            string transferCharacteristics = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "transfer_characteristics", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(transferCharacteristics))
                            {
                                videoPartList.Add(new() { ClassName = TransferCharacteristicsString, Content = transferCharacteristics });
                            }
                            string matrixCoefficients = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "matrix_coefficients", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(matrixCoefficients))
                            {
                                videoPartList.Add(new() { ClassName = MatrixCoefficientsString, Content = matrixCoefficients });
                            }
                            string codecConfigurationBox = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Video, index, "CodecConfigurationBox", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(codecConfigurationBox))
                            {
                                videoPartList.Add(new() { ClassName = CodecConfigurationBoxString, Content = codecConfigurationBox });
                            }
                            videoInformation.VideoPartPageList.Add(videoPartList);
                        }

                        // 视频信息——音频部分
                        int audioCount = MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Audio, -1);
                        for (int index = 0; index < audioCount; index++)
                        {
                            List<FileInformationInfoModel> audioPartList = [];
                            string id = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "ID", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(id))
                            {
                                audioPartList.Add(new() { ClassName = IDString, Content = id });
                            }
                            string audioFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Format", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioFormat))
                            {
                                audioPartList.Add(new() { ClassName = FormatString, Content = audioFormat });
                            }
                            string formatInfo = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Format/Info", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(formatInfo))
                            {
                                audioPartList.Add(new() { ClassName = FormatInfoString, Content = formatInfo });
                            }
                            string audioCodecID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "CodecID/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioCodecID))
                            {
                                audioPartList.Add(new() { ClassName = CodecIDString, Content = audioCodecID });
                            }
                            string audioDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(audioDuration, out double audioDurationValue))
                            {
                                TimeSpan audioDurationTimeSpan = TimeSpan.FromMilliseconds(audioDurationValue);
                                audioPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(audioDurationTimeSpan.TotalHours), audioDurationTimeSpan.Minutes, audioDurationTimeSpan.Minutes, audioDurationTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(audioDuration))
                            {
                                audioPartList.Add(new() { ClassName = DurationString, Content = audioDuration });
                            }
                            string bitRateMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate_Mode/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRateMode))
                            {
                                audioPartList.Add(new() { ClassName = BitRateModeString, Content = bitRateMode });
                            }
                            string bitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRate))
                            {
                                audioPartList.Add(new() { ClassName = BitRateString, Content = bitRate });
                            }
                            string bitRateMaximum = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate_Maximum/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRateMaximum))
                            {
                                audioPartList.Add(new() { ClassName = BitRateMaximumString, Content = bitRateMaximum });
                            }
                            string channel = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Channel(s)/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(channel))
                            {
                                audioPartList.Add(new() { ClassName = ChannelString, Content = channel });
                            }
                            string channelLayout = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "ChannelLayout", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(channelLayout))
                            {
                                audioPartList.Add(new() { ClassName = ChannelLayoutString, Content = channelLayout });
                            }
                            string samplingRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "SamplingRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(samplingRate))
                            {
                                audioPartList.Add(new() { ClassName = SamplingRateString, Content = samplingRate });
                            }
                            string audioFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "FrameRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioFrameRate))
                            {
                                audioPartList.Add(new() { ClassName = FrameRateString, Content = audioFrameRate });
                            }
                            string compressionMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Compression_Mode", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(compressionMode))
                            {
                                audioPartList.Add(new() { ClassName = CompressionModeString, Content = compressionMode });
                            }
                            string audioStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "StreamSize", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(fileSize, out int audioStreamSizeValue))
                            {
                                audioPartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(audioStreamSizeValue) });
                            }
                            else if (!string.IsNullOrEmpty(audioStreamSize))
                            {
                                audioPartList.Add(new() { ClassName = StreamSizeString, Content = audioStreamSize });
                            }
                            string @default = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Default", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(@default))
                            {
                                if (string.Equals(@default, "Yes", StringComparison.OrdinalIgnoreCase))
                                {
                                    audioPartList.Add(new() { ClassName = DefaultString, Content = YesString });
                                }
                                else if (string.Equals(@default, "No", StringComparison.OrdinalIgnoreCase))
                                {
                                    audioPartList.Add(new() { ClassName = DefaultString, Content = NoString });
                                }
                            }
                            string alternateGroup = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "AlternateGroup", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(alternateGroup))
                            {
                                audioPartList.Add(new() { ClassName = AlternateGroupString, Content = alternateGroup });
                            }
                            videoInformation.AudioPartPageList.Add(audioPartList);
                        }

                        // 视频信息——文本部分
                        int textCount = MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Text, -1);
                        for (int index = 0; index < textCount; index++)
                        {
                            List<FileInformationInfoModel> textPartList = [];
                            string textFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Format", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(textFormat))
                            {
                                textPartList.Add(new() { ClassName = FormatString, Content = textFormat });
                            }
                            string textDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(textDuration, out double textDurationValue))
                            {
                                TimeSpan textDurationTimeSpan = TimeSpan.FromMilliseconds(textDurationValue);
                                textPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(textDurationTimeSpan.TotalHours), textDurationTimeSpan.Minutes, textDurationTimeSpan.Minutes, textDurationTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(textDuration))
                            {
                                textPartList.Add(new() { ClassName = DurationString, Content = textDuration });
                            }
                            string startTime = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Duration_Start", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(startTime, out double startTimeValue))
                            {
                                TimeSpan startTimeSpan = TimeSpan.FromMilliseconds(startTimeValue);
                                textPartList.Add(new() { ClassName = StartTimeString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(startTimeSpan.TotalHours), startTimeSpan.Minutes, startTimeSpan.Minutes, startTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(startTime))
                            {
                                textPartList.Add(new() { ClassName = StartTimeString, Content = startTime });
                            }
                            string endTime = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Duration_End", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(endTime, out double endTimeValue))
                            {
                                TimeSpan endTimeSpan = TimeSpan.FromMilliseconds(endTimeValue);
                                textPartList.Add(new() { ClassName = EndTimeString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(endTimeSpan.TotalHours), endTimeSpan.Minutes, endTimeSpan.Minutes, endTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(endTime))
                            {
                                textPartList.Add(new() { ClassName = EndTimeString, Content = endTime });
                            }
                            string compressionMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Compression_Mode", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(compressionMode))
                            {
                                textPartList.Add(new() { ClassName = CompressionModeString, Content = compressionMode });
                            }
                            string countOfEvents = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Events_Total", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(countOfEvents))
                            {
                                textPartList.Add(new() { ClassName = CountOfEventsString, Content = countOfEvents });
                            }
                            string minimumDurationPerEvent = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Events_MinDuration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(minimumDurationPerEvent, out double minimumDurationPerEventValue))
                            {
                                TimeSpan minimumDurationPerEventTimeSpan = TimeSpan.FromMilliseconds(minimumDurationPerEventValue);
                                textPartList.Add(new() { ClassName = MinimumDurationPerEventString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(minimumDurationPerEventTimeSpan.TotalHours), minimumDurationPerEventTimeSpan.Minutes, minimumDurationPerEventTimeSpan.Minutes, minimumDurationPerEventTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(minimumDurationPerEvent))
                            {
                                textPartList.Add(new() { ClassName = MinimumDurationPerEventString, Content = minimumDurationPerEvent });
                            }
                            string countOfLines = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Lines_Count", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(countOfLines))
                            {
                                textPartList.Add(new() { ClassName = CountOfLinesString, Content = countOfLines });
                            }
                            string maximumCountOfLinesPerEvent = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, index, "Lines_MaxCountPerEvent", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(maximumCountOfLinesPerEvent))
                            {
                                textPartList.Add(new() { ClassName = MaximumCountOfLinesPerEventString, Content = maximumCountOfLinesPerEvent });
                            }
                            videoInformation.TextPartPageList.Add(textPartList);
                        }

                        // 视频信息——总览部分
                        if (await GetOverviewInformationAsync(handle) is string videoOverviewInformation && !string.IsNullOrEmpty(videoOverviewInformation))
                        {
                            videoInformation.OverviewInformation = videoOverviewInformation;
                        }

                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetVideoInformationAsync), 1, e);
                }
                return videoInformation;
            });
        }

        /// <summary>
        /// 获取音频文件基本信息
        /// </summary>
        private async Task<AudioInformation> GetAudioInformationAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            return await Task.Run(async () =>
            {
                AudioInformation audioInformation = new();

                try
                {
                    if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                    {
                        // 音频信息——基本部分
                        string completeName = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "CompleteName", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(completeName))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = CompleteNameString, Content = completeName });
                        }
                        string generalFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormat))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FormatString, Content = generalFormat });
                        }
                        string generalFormatVersion = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format_Version", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormatVersion))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FormatVersionString, Content = generalFormatVersion });
                        }
                        string generalFormatProfile = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format_Profile", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormatProfile))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FormatProfileString, Content = generalFormatProfile });
                        }
                        string generalCodecID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "CodecID/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalCodecID))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = CodecIDString, Content = generalCodecID });
                        }
                        string fileSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "FileSize", InfoKind.Text, InfoKind.Name));
                        if (int.TryParse(fileSize, out int fileSizeValue))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(fileSizeValue) });
                        }
                        else if (!string.IsNullOrEmpty(fileSize))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = fileSize });
                        }
                        string uniqueID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "UniqueID", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(uniqueID))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = UniqueIDString, Content = uniqueID });
                        }
                        string encodedDate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Date", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(encodedDate))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = EncodedDateString, Content = encodedDate });
                        }
                        string generalDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Duration", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(generalDuration, out double generalDurationValue))
                        {
                            TimeSpan generalDurationTimeSpan = TimeSpan.FromMilliseconds(generalDurationValue);
                            audioInformation.BasicPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(generalDurationTimeSpan.TotalHours), generalDurationTimeSpan.Minutes, generalDurationTimeSpan.Minutes, generalDurationTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(generalDuration))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = DurationString, Content = generalDuration });
                        }
                        string overallBitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "OverallBitRate/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(overallBitRate))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = OverallBitRateString, Content = overallBitRate });
                        }
                        string generalFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "FrameRate/String", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFrameRate))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = FrameRateString, Content = generalFrameRate });
                        }
                        string generalStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "StreamSize", InfoKind.Text, InfoKind.Name));
                        if (int.TryParse(generalStreamSize, out int generalStreamSizeValue))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(generalStreamSizeValue) });
                        }
                        else if (!string.IsNullOrEmpty(generalStreamSize))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = StreamSizeString, Content = generalStreamSize });
                        }
                        string recordedDate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Recorded_Date", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(recordedDate))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = RecordedDateString, Content = recordedDate });
                        }
                        string encodedApplication = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Application", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(encodedApplication))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = EncodedApplicationString, Content = encodedApplication });
                        }
                        string generalEncodedLibrary = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Encoded_Library", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalEncodedLibrary))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = EncodedLibraryString, Content = generalEncodedLibrary });
                        }
                        string album = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Album", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalEncodedLibrary))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = AlbumString, Content = album });
                        }
                        string trackName = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "TrackName", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(trackName))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = TrackNameString, Content = trackName });
                        }
                        string performer = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Performer", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(performer))
                        {
                            audioInformation.BasicPartList.Add(new() { ClassName = PerformerString, Content = performer });
                        }

                        // 音频信息——音频部分
                        int audioCount = MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Audio, -1);
                        for (int index = 0; index < audioCount; index++)
                        {
                            List<FileInformationInfoModel> audioPartList = [];
                            string id = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "ID", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(id))
                            {
                                audioPartList.Add(new() { ClassName = IDString, Content = id });
                            }
                            string audioFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Format", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioFormat))
                            {
                                audioPartList.Add(new() { ClassName = FormatString, Content = audioFormat });
                            }
                            string formatInfo = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Format/Info", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(formatInfo))
                            {
                                audioPartList.Add(new() { ClassName = FormatInfoString, Content = formatInfo });
                            }
                            string audioCodecID = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "CodecID/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioCodecID))
                            {
                                audioPartList.Add(new() { ClassName = CodecIDString, Content = audioCodecID });
                            }
                            string audioDuration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Duration", InfoKind.Text, InfoKind.Name));
                            if (double.TryParse(audioDuration, out double audioDurationValue))
                            {
                                TimeSpan audioDurationTimeSpan = TimeSpan.FromMilliseconds(audioDurationValue);
                                audioPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(audioDurationTimeSpan.TotalHours), audioDurationTimeSpan.Minutes, audioDurationTimeSpan.Minutes, audioDurationTimeSpan.Milliseconds) });
                            }
                            else if (!string.IsNullOrEmpty(audioDuration))
                            {
                                audioPartList.Add(new() { ClassName = DurationString, Content = audioDuration });
                            }
                            string bitRateMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate_Mode/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRateMode))
                            {
                                audioPartList.Add(new() { ClassName = BitRateModeString, Content = bitRateMode });
                            }
                            string bitRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRate))
                            {
                                audioPartList.Add(new() { ClassName = BitRateString, Content = bitRate });
                            }
                            string bitRateMaximum = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "BitRate_Maximum/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitRateMaximum))
                            {
                                audioPartList.Add(new() { ClassName = BitRateMaximumString, Content = bitRateMaximum });
                            }
                            string channel = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Channel(s)/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(channel))
                            {
                                audioPartList.Add(new() { ClassName = ChannelString, Content = channel });
                            }
                            string channelLayout = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "ChannelLayout", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(channelLayout))
                            {
                                audioPartList.Add(new() { ClassName = ChannelLayoutString, Content = channelLayout });
                            }
                            string samplingRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "SamplingRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(samplingRate))
                            {
                                audioPartList.Add(new() { ClassName = SamplingRateString, Content = samplingRate });
                            }
                            string audioFrameRate = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "FrameRate/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(audioFrameRate))
                            {
                                audioPartList.Add(new() { ClassName = FrameRateString, Content = audioFrameRate });
                            }
                            string compressionMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "Compression_Mode", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(compressionMode))
                            {
                                audioPartList.Add(new() { ClassName = CompressionModeString, Content = compressionMode });
                            }
                            string audioStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "StreamSize", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(audioStreamSize, out int audioStreamSizeValue))
                            {
                                audioPartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(audioStreamSizeValue) });
                            }
                            else if (!string.IsNullOrEmpty(audioStreamSize))
                            {
                                audioPartList.Add(new() { ClassName = StreamSizeString, Content = audioStreamSize });
                            }
                            string alternateGroup = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Audio, index, "AlternateGroup", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(alternateGroup))
                            {
                                audioPartList.Add(new() { ClassName = AlternateGroupString, Content = alternateGroup });
                            }
                            audioInformation.AudioPartPageList.Add(audioPartList);
                        }

                        // 音频信息——总览部分
                        if (await GetOverviewInformationAsync(handle) is string audioOverviewInformation && !string.IsNullOrEmpty(audioOverviewInformation))
                        {
                            audioInformation.OverviewInformation = audioOverviewInformation;
                        }

                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetAudioInformationAsync), 1, e);
                }
                return audioInformation;
            });
        }

        /// <summary>
        /// 获取文本文件基本信息
        /// </summary>
        private async Task<TextInformation> GetTextInformationAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            return await Task.Run(async () =>
            {
                TextInformation textInformation = new();

                try
                {
                    if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                    {
                        // 文本信息——文本部分
                        string format = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Format", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(format))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = FormatString, Content = format });
                        }
                        string duration = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Duration", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(duration, out double durationValue))
                        {
                            TimeSpan textDurationTimeSpan = TimeSpan.FromMilliseconds(durationValue);
                            textInformation.TextPartList.Add(new() { ClassName = DurationString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(textDurationTimeSpan.TotalHours), textDurationTimeSpan.Minutes, textDurationTimeSpan.Minutes, textDurationTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(duration))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = DurationString, Content = duration });
                        }
                        string startTime = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Duration_Start", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(startTime, out double startTimeValue))
                        {
                            TimeSpan startTimeSpan = TimeSpan.FromMilliseconds(startTimeValue);
                            textInformation.TextPartList.Add(new() { ClassName = StartTimeString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(startTimeSpan.TotalHours), startTimeSpan.Minutes, startTimeSpan.Minutes, startTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(startTime))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = StartTimeString, Content = startTime });
                        }
                        string endTime = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Duration_End", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(endTime, out double endTimeValue))
                        {
                            TimeSpan endTimeSpan = TimeSpan.FromMilliseconds(endTimeValue);
                            textInformation.TextPartList.Add(new() { ClassName = EndTimeString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(endTimeSpan.TotalHours), endTimeSpan.Minutes, endTimeSpan.Minutes, endTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(endTime))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = EndTimeString, Content = endTime });
                        }
                        string compressionMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Compression_Mode", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(compressionMode))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = CompressionModeString, Content = compressionMode });
                        }
                        string countOfEvents = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Events_Total", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(countOfEvents))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = CountOfEventsString, Content = countOfEvents });
                        }
                        string minimumDurationPerEvent = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Events_MinDuration", InfoKind.Text, InfoKind.Name));
                        if (double.TryParse(minimumDurationPerEvent, out double minimumDurationPerEventValue))
                        {
                            TimeSpan minimumDurationPerEventTimeSpan = TimeSpan.FromMilliseconds(minimumDurationPerEventValue);
                            textInformation.TextPartList.Add(new() { ClassName = MinimumDurationPerEventString, Content = string.Format(@"{0:00}:{1:00}:{2:00}:{3:00}", Math.Truncate(minimumDurationPerEventTimeSpan.TotalHours), minimumDurationPerEventTimeSpan.Minutes, minimumDurationPerEventTimeSpan.Minutes, minimumDurationPerEventTimeSpan.Milliseconds) });
                        }
                        else if (!string.IsNullOrEmpty(minimumDurationPerEvent))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = MinimumDurationPerEventString, Content = minimumDurationPerEvent });
                        }
                        string countOfLines = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Lines_Count", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(countOfLines))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = CountOfLinesString, Content = countOfLines });
                        }
                        string maximumCountOfLinesPerEvent = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Text, 0, "Lines_MaxCountPerEvent", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(maximumCountOfLinesPerEvent))
                        {
                            textInformation.TextPartList.Add(new() { ClassName = MaximumCountOfLinesPerEventString, Content = maximumCountOfLinesPerEvent });
                        }

                        // 文本信息——总览部分
                        if (await GetOverviewInformationAsync(handle) is string textOverviewInformation && !string.IsNullOrEmpty(textOverviewInformation))
                        {
                            textInformation.OverviewInformation = textOverviewInformation;
                        }

                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetTextInformationAsync), 1, e);
                }
                return textInformation;
            });
        }

        /// <summary>
        /// 获取图像文件基本信息
        /// </summary>
        private async Task<ImageInformation> GetImageInformationAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return default;
            }

            return await Task.Run(async () =>
            {
                ImageInformation imageInformation = new();

                try
                {
                    if (MediaInfoLibrary.MediaInfo_New() is nint handle && handle is not 0 && MediaInfoLibrary.MediaInfo_Open(handle, filePath) is not 0)
                    {
                        // 图像信息——基本部分
                        string completeName = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "CompleteName", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(completeName))
                        {
                            imageInformation.BasicPartList.Add(new() { ClassName = CompleteNameString, Content = completeName });
                        }
                        string generalFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "Format", InfoKind.Text, InfoKind.Name));
                        if (!string.IsNullOrEmpty(generalFormat))
                        {
                            imageInformation.BasicPartList.Add(new() { ClassName = FormatString, Content = generalFormat });
                        }
                        string fileSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.General, 0, "FileSize", InfoKind.Text, InfoKind.Name));
                        if (int.TryParse(fileSize, out int fileSizeValue))
                        {
                            imageInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(fileSizeValue) });
                        }
                        else if (!string.IsNullOrEmpty(fileSize))
                        {
                            imageInformation.BasicPartList.Add(new() { ClassName = FileSizeString, Content = fileSize });
                        }

                        // 图像信息——图像部分
                        int imageCount = MediaInfoLibrary.MediaInfo_Count_Get(handle, StreamKind.Image, -1);
                        for (int index = 0; index < imageCount; index++)
                        {
                            List<FileInformationInfoModel> imagePartList = [];
                            string imageFormat = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "Format", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(imageFormat))
                            {
                                imagePartList.Add(new() { ClassName = FormatString, Content = imageFormat });
                            }
                            string formatInfo = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "Format/Info", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(formatInfo))
                            {
                                imagePartList.Add(new() { ClassName = FormatInfoString, Content = formatInfo });
                            }
                            string formatCompression = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "Format_Compression", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(formatCompression))
                            {
                                imagePartList.Add(new() { ClassName = FormatCompressionString, Content = formatCompression });
                            }
                            string width = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "Width", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(width))
                            {
                                imagePartList.Add(new() { ClassName = WidthString, Content = width });
                            }
                            string height = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "Height", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(height))
                            {
                                imagePartList.Add(new() { ClassName = HeightString, Content = height });
                            }
                            string colorSpace = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "ColorSpace", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(colorSpace))
                            {
                                imagePartList.Add(new() { ClassName = ColorSpaceString, Content = colorSpace });
                            }
                            string chromaSubsampling = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "ChromaSubsampling", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(chromaSubsampling))
                            {
                                imagePartList.Add(new() { ClassName = ChromaSubsamplingString, Content = chromaSubsampling });
                            }
                            string bitDepth = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "BitDepth/String", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(bitDepth))
                            {
                                imagePartList.Add(new() { ClassName = BitDepthString, Content = bitDepth });
                            }
                            string compressionMode = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, 0, "Compression_Mode", InfoKind.Text, InfoKind.Name));
                            if (!string.IsNullOrEmpty(compressionMode))
                            {
                                imagePartList.Add(new() { ClassName = CompressionModeString, Content = compressionMode });
                            }
                            string imageStreamSize = Marshal.PtrToStringUni(MediaInfoLibrary.MediaInfo_Get(handle, StreamKind.Image, index, "StreamSize", InfoKind.Text, InfoKind.Name));
                            if (int.TryParse(imageStreamSize, out int imageStreamSizeValue))
                            {
                                imagePartList.Add(new() { ClassName = StreamSizeString, Content = VolumeSizeHelper.ConvertVolumeSizeToString(imageStreamSizeValue) });
                            }
                            else if (!string.IsNullOrEmpty(imageStreamSize))
                            {
                                imagePartList.Add(new() { ClassName = StreamSizeString, Content = imageStreamSize });
                            }
                            imageInformation.ImagePartPageList.Add(imagePartList);
                        }

                        // 图像信息——EXIF 部分
                        if (GetExifInformationCollection(filePath) is ReadOnlyCollection<FileInformationInfoGroupModel> exifInformationCollection)
                        {
                            foreach (FileInformationInfoGroupModel fileInformationInfoGroupItem in exifInformationCollection)
                            {
                                imageInformation.ExifPartList.Add(fileInformationInfoGroupItem);
                            }
                        }

                        // 图像信息——总览部分
                        if (await GetOverviewInformationAsync(handle) is string imageOverviewInformation && !string.IsNullOrEmpty(imageOverviewInformation))
                        {
                            imageInformation.OverviewInformation = imageOverviewInformation;
                        }

                        MediaInfoLibrary.MediaInfo_Close(handle);
                        MediaInfoLibrary.MediaInfo_Delete(handle);
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetImageInformationAsync), 1, e);
                }
                return imageInformation;
            });
        }

        /// <summary>
        /// 获取总览信息
        /// </summary>
        private async Task<string> GetOverviewInformationAsync(nint handle)
        {
            return await Task.Run(() =>
            {
                string overviewInformation = string.Empty;
                MediaInfoLibrary.MediaInfo_Option(handle, "Inform", "XML");
                MediaInfoLibrary.MediaInfo_Option(handle, "Complete", "1");
                nint informationPtr = MediaInfoLibrary.MediaInfo_Inform(handle, 0);
                string rawOverviewInformation = informationPtr is not 0 ? Marshal.PtrToStringUni(informationPtr).Trim() : string.Empty;

                if (!string.IsNullOrEmpty(rawOverviewInformation))
                {
                    StringBuilder overviewBuilder = new();

                    try
                    {
                        XmlDocument xmlDocument = new();
                        xmlDocument.LoadXml(rawOverviewInformation);
                        XmlNamespaceManager xmlNamespaceManager = new(xmlDocument.NameTable);
                        xmlNamespaceManager.AddNamespace("mi", "https://mediaarea.net/mediainfo");
                        XmlNodeList mediaNodeList = xmlDocument.SelectNodes("//mi:media", xmlNamespaceManager);

                        foreach (XmlNode mediaNode in mediaNodeList)
                        {
                            XmlNodeList trackNodeList = mediaNode.SelectNodes("mi:track", xmlNamespaceManager);
                            int maxTrackChildNodeLength = 0;
                            foreach (XmlNode trackNode in trackNodeList)
                            {
                                foreach (XmlNode trackChildNode in trackNode.ChildNodes)
                                {
                                    if (trackChildNode.NodeType is XmlNodeType.Element)
                                    {
                                        if (trackChildNode.Name.Length > maxTrackChildNodeLength)
                                        {
                                            maxTrackChildNodeLength = trackChildNode.Name.Length;
                                        }
                                    }
                                }
                            }

                            foreach (XmlNode trackNode in trackNodeList)
                            {
                                string trackType = trackNode.Attributes["type"]?.Value;
                                overviewBuilder.AppendLine(trackType);

                                foreach (XmlNode trackChildNode in trackNode.ChildNodes)
                                {
                                    if (trackChildNode.NodeType is XmlNodeType.Element)
                                    {
                                        overviewBuilder.AppendLine(string.Format($"{{0,-{maxTrackChildNodeLength + 10}}}{{1}}", trackChildNode.Name, trackChildNode.InnerText));
                                    }
                                }

                                overviewBuilder.AppendLine();
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetOverviewInformationAsync), 1, e);
                    }

                    overviewInformation = overviewBuilder.ToString();
                }
                else
                {
                    overviewInformation = rawOverviewInformation;
                }
                return overviewInformation;
            });
        }

        /// <summary>
        /// 获取图片的 EXIF 信息
        /// </summary>
        private ReadOnlyCollection<FileInformationInfoGroupModel> GetExifInformationCollection(string imagePath)
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                {
                    return default;
                }

                if (BitmapDecoder.Create(new Uri(filePath), BitmapCreateOptions.None, BitmapCacheOption.OnLoad) is BitmapDecoder bitmapDecoder && bitmapDecoder.Frames.Count > 0)
                {
                    BitmapFrame bitmapFrame = bitmapDecoder.Frames[0];
                    BitmapMetadata bitmapMetadata = bitmapFrame.Metadata as BitmapMetadata;
                    List<FileInformationInfoGroupModel> exifInformationList = [];
                    List<FileInformationInfoModel> ifd0List = [];
                    List<FileInformationInfoModel> ifdList = [];
                    List<FileInformationInfoModel> gpsList = [];

                    // EXIF 信息——IFD0 部分
                    if (!string.IsNullOrEmpty(bitmapMetadata.CameraManufacturer))
                    {
                        ifd0List.Add(new() { ClassName = CameraManufacturerString, Content = bitmapMetadata.CameraManufacturer });
                    }
                    if (!string.IsNullOrEmpty(bitmapMetadata.CameraModel))
                    {
                        ifd0List.Add(new() { ClassName = CameraModelString, Content = bitmapMetadata.CameraModel });
                    }
                    if (!string.IsNullOrEmpty(bitmapMetadata.DateTaken))
                    {
                        ifd0List.Add(new() { ClassName = DateTakenString, Content = bitmapMetadata.DateTaken });
                    }
                    ifd0List.Add(new() { ClassName = XResolutionString, Content = Convert.ToString(Convert.ToInt32(bitmapFrame.DpiX)) });
                    ifd0List.Add(new() { ClassName = YResolutionString, Content = Convert.ToString(Convert.ToInt32(bitmapFrame.DpiY)) });
                    ifd0List.Add(new() { ClassName = WidthString, Content = Convert.ToString(bitmapFrame.PixelWidth) });
                    ifd0List.Add(new() { ClassName = HeightString, Content = Convert.ToString(bitmapFrame.PixelHeight) });
                    string resolutionUnitQueryContent = GenerateWICQueryContent(bitmapMetadata, "ResolutionUnit");
                    if (!string.IsNullOrEmpty(resolutionUnitQueryContent) && bitmapMetadata.ContainsQuery(resolutionUnitQueryContent) && bitmapMetadata.GetQuery(resolutionUnitQueryContent) is ushort resolutionUnit)
                    {
                        string resolutionUnitString = resolutionUnit switch
                        {
                            1 => NoUnitString,
                            2 => InchString,
                            3 => CentimeterString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(resolutionUnitString))
                        {
                            ifd0List.Add(new() { ClassName = ResolutionUnitString, Content = resolutionUnitString });
                        }
                    }
                    if (ifd0List.Count > 0)
                    {
                        exifInformationList.Add(new() { GroupName = IFD0String, FileInformationInfoList = ifd0List });
                    }

                    // EXIF 信息——ExifIFD 部分
                    string exposureTimeQueryContent = GenerateWICQueryContent(bitmapMetadata, "ExposureTime");
                    if (!string.IsNullOrEmpty(exposureTimeQueryContent) && bitmapMetadata.ContainsQuery(exposureTimeQueryContent) && bitmapMetadata.GetQuery(exposureTimeQueryContent) is ulong exposureTime)
                    {
                        uint numerator = (uint)(exposureTime & 0xFFFFFFFFF);
                        uint denominator = (uint)(exposureTime >> 32);
                        string exposureTimeString = string.Empty;
                        if (denominator is not 0)
                        {
                            double exposure = (double)numerator / denominator;
                            if (exposure >= 1)
                            {
                                exposureTimeString = string.Format("{0:0.###} {1}", exposure, SecondString);
                            }
                            else
                            {
                                int reciprocal = (int)Math.Round(1.0 / exposure);
                                exposureTimeString = string.Format("1/{0} {1}", reciprocal, SecondString);
                            }
                        }
                        if (!string.IsNullOrEmpty(exposureTimeString))
                        {
                            ifdList.Add(new() { ClassName = ExposureTimeString, Content = exposureTimeString });
                        }
                    }
                    string shutterSpeedQueryContent = GenerateWICQueryContent(bitmapMetadata, "ShutterSpeed");
                    if (!string.IsNullOrEmpty(shutterSpeedQueryContent) && bitmapMetadata.ContainsQuery(shutterSpeedQueryContent) && bitmapMetadata.GetQuery(shutterSpeedQueryContent) is long shutterSpeed)
                    {
                        uint numerator = (uint)(shutterSpeed & 0xFFFFFFFFF);
                        uint denominator = (uint)(shutterSpeed >> 32);
                        string shutterSpeedString = string.Empty;
                        if (denominator is not 0)
                        {
                            double apex = (double)numerator / denominator;
                            double exposure = 1.0 / Math.Pow(2, apex);
                            if (exposure >= 1)
                            {
                                shutterSpeedString = string.Format("{0:0.###} {1}", exposure, SecondString);
                            }
                            else
                            {
                                int reciprocal = (int)Math.Round(1.0 / exposure);
                                shutterSpeedString = string.Format("1/{0} {1}", reciprocal, SecondString);
                            }
                        }
                        if (!string.IsNullOrEmpty(shutterSpeedString))
                        {
                            ifdList.Add(new() { ClassName = ShutterSpeedString, Content = shutterSpeedString });
                        }
                    }
                    string meteringModeQueryContent = GenerateWICQueryContent(bitmapMetadata, "MeteringMode");
                    if (!string.IsNullOrEmpty(meteringModeQueryContent) && bitmapMetadata.ContainsQuery(meteringModeQueryContent) && bitmapMetadata.GetQuery(meteringModeQueryContent) is ushort meteringMode)
                    {
                        string meteringModeString = meteringMode switch
                        {
                            0 => UnknownString,
                            1 => AverageString,
                            2 => BimodalAverageString,
                            3 => SpotString,
                            4 => MultiSpotString,
                            5 => PatternString,
                            6 => PartialString,
                            255 => OtherString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(meteringModeString))
                        {
                            ifdList.Add(new() { ClassName = MeteringModeString, Content = meteringModeString });
                        }
                    }
                    string flashModeQueryContent = GenerateWICQueryContent(bitmapMetadata, "FlashMode");
                    if (!string.IsNullOrEmpty(flashModeQueryContent) && bitmapMetadata.ContainsQuery(flashModeQueryContent) && bitmapMetadata.GetQuery(flashModeQueryContent) is ushort flashMode)
                    {
                        string flashModeString = flashMode switch
                        {
                            0 => NoFlashString,
                            1 => FlashString,
                            5 => FlashNoStrobeReturnLightString,
                            7 => FlashStrobeReturnLightString,
                            9 => FlashForceString,
                            13 => FlashForceNoStrobeReturnLightString,
                            15 => FlashForceStrobeReturnLightString,
                            16 => NoFlashForceString,
                            24 => NoFlashAutoString,
                            25 => FlashAutoString,
                            29 => FlashAutoNoStrobeReturnLightString,
                            31 => FlashAutoStrobeReturnLightString,
                            32 => NoFlashFeatureString,
                            65 => FlashRedEyeString,
                            69 => FlashRedEyeNoStrobeReturnLightString,
                            71 => FlashRedEyeStrobeReturnLightString,
                            73 => FlashForceRedEyeString,
                            77 => FlashForceRedEyeNoStrobeReturnLightString,
                            79 => FlashForceRedEyeStrobeReturnLightString,
                            89 => FlashAutoRedEyeString,
                            93 => FlashAutoRedEyeNoStrobeReturnLightString,
                            95 => FlashAutoRedEyeStrobeReturnLightString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(flashModeString))
                        {
                            ifdList.Add(new() { ClassName = FlashModeString, Content = flashModeString });
                        }
                    }
                    string fNumberQueryContent = GenerateWICQueryContent(bitmapMetadata, "FNumber");
                    if (!string.IsNullOrEmpty(fNumberQueryContent) && bitmapMetadata.ContainsQuery(fNumberQueryContent) && bitmapMetadata.GetQuery(fNumberQueryContent) is ulong fNumber)
                    {
                        uint numerator = (uint)(fNumber & 0xFFFFFFFF);
                        uint denominator = (uint)(fNumber >> 32);
                        if (denominator > 0)
                        {
                            ifdList.Add(new() { ClassName = FNumberString, Content = string.Format("F/{0:0.0}", (double)numerator / denominator) });
                        }
                    }
                    string exposureProgramQueryContent = GenerateWICQueryContent(bitmapMetadata, "ExposureProgram");
                    if (!string.IsNullOrEmpty(exposureProgramQueryContent) && bitmapMetadata.ContainsQuery(exposureProgramQueryContent) && bitmapMetadata.GetQuery(exposureProgramQueryContent) is ushort exposureProgram)
                    {
                        string exposureProgramString = exposureProgram switch
                        {
                            0 => UnknownString,
                            1 => ManualString,
                            2 => NormalString,
                            3 => AperturePriorityString,
                            4 => ShutterPriorityString,
                            5 => CreateProgramString,
                            6 => OperationProgramString,
                            7 => VerticalModeString,
                            8 => HorizontalModeString,
                            9 => ReservedString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(exposureProgramString))
                        {
                            ifdList.Add(new() { ClassName = ExposureProgramString, Content = exposureProgramString });
                        }
                    }
                    string spectralSenseQueryContent = GenerateWICQueryContent(bitmapMetadata, "SpectralSense");
                    if (!string.IsNullOrEmpty(spectralSenseQueryContent) && bitmapMetadata.ContainsQuery(spectralSenseQueryContent) && bitmapMetadata.GetQuery(spectralSenseQueryContent) is string spectralSense && !string.IsNullOrEmpty(spectralSense))
                    {
                        ifdList.Add(new() { ClassName = SpectralSenseString, Content = spectralSense });
                    }
                    string isoSpeedQueryContent = GenerateWICQueryContent(bitmapMetadata, "ISOSpeed");
                    if (!string.IsNullOrEmpty(isoSpeedQueryContent) && bitmapMetadata.ContainsQuery(isoSpeedQueryContent) && bitmapMetadata.GetQuery(isoSpeedQueryContent) is ushort isoSpeed)
                    {
                        ifdList.Add(new() { ClassName = ISOSpeedString, Content = Convert.ToString(isoSpeed) });
                    }
                    string ocefQueryContent = GenerateWICQueryContent(bitmapMetadata, "OECF");
                    if (!string.IsNullOrEmpty(ocefQueryContent) && bitmapMetadata.ContainsQuery(ocefQueryContent) && bitmapMetadata.GetQuery(ocefQueryContent) is BitmapMetadataBlob ocefMetadataBlob)
                    {
                        byte[] ocefBlobBytes = ocefMetadataBlob.GetBlobValue();
                        ifdList.Add(new() { ClassName = OECFString, Content = Encoding.ASCII.GetString(ocefBlobBytes) });
                    }
                    string versionQueryContent = GenerateWICQueryContent(bitmapMetadata, "Version");
                    if (!string.IsNullOrEmpty(versionQueryContent) && bitmapMetadata.ContainsQuery(versionQueryContent) && bitmapMetadata.GetQuery(versionQueryContent) is object versionObject)
                    {
                        if (versionObject is string versionString)
                        {
                            ifdList.Add(new() { ClassName = VersionString, Content = versionString });
                        }
                        else if (versionObject is BitmapMetadataBlob verMetadataBlob)
                        {
                            byte[] versionBytes = verMetadataBlob.GetBlobValue();
                            ifdList.Add(new() { ClassName = VersionString, Content = Encoding.ASCII.GetString(versionBytes, 0, 4) });
                        }
                    }
                    string compressionConfigQueryContent = GenerateWICQueryContent(bitmapMetadata, "CompressionConfig");
                    if (!string.IsNullOrEmpty(compressionConfigQueryContent) && bitmapMetadata.ContainsQuery(compressionConfigQueryContent) && bitmapMetadata.GetQuery(compressionConfigQueryContent) is BitmapMetadataBlob compressionConfigMetadataBlob)
                    {
                        byte[] compressionConfigBytes = compressionConfigMetadataBlob.GetBlobValue();
                        string[] bitmap = ["", "Y", "Cb", "Cr", "R", "G", "B"];
                        StringBuilder compConfigBuilder = new();

                        foreach (byte compressionConfig in compressionConfigBytes)
                        {
                            if (compressionConfig is 0)
                            {
                                continue;
                            }

                            if (compressionConfig < bitmap.Length)
                            {
                                compConfigBuilder.Append(bitmap[compressionConfig] + " ");
                            }
                            else
                            {
                                compConfigBuilder.Append($"[{compressionConfig}] ");
                            }
                        }
                        ifdList.Add(new() { ClassName = CompressionConfigString, Content = compConfigBuilder.ToString() });
                    }
                    string compressionBitsPerPixelQueryContent = GenerateWICQueryContent(bitmapMetadata, "CompressionBitsPerPixel");
                    if (!string.IsNullOrEmpty(compressionBitsPerPixelQueryContent) && bitmapMetadata.ContainsQuery(compressionBitsPerPixelQueryContent) && bitmapMetadata.GetQuery(compressionBitsPerPixelQueryContent) is ulong compressionBitsPerPixel)
                    {
                        uint numerator = (uint)(compressionBitsPerPixel & 0xFFFFFFFF);
                        uint denominator = (uint)(compressionBitsPerPixel >> 32);
                        ifdList.Add(new() { ClassName = CompressionBitsPerPixelString, Content = denominator > 0 ? string.Format("{0:0.##}", (double)numerator / denominator) : "0" });
                    }
                    string apertureQueryContent = GenerateWICQueryContent(bitmapMetadata, "Aperture");
                    if (!string.IsNullOrEmpty(apertureQueryContent) && bitmapMetadata.ContainsQuery(apertureQueryContent) && bitmapMetadata.GetQuery(apertureQueryContent) is ulong aperture)
                    {
                        uint numerator = (uint)(aperture & 0xFFFFFFFF);
                        uint denominator = (uint)(aperture >> 32);
                        ifdList.Add(new() { ClassName = ApertureString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string brightnessQueryContent = GenerateWICQueryContent(bitmapMetadata, "Brightness");
                    if (!string.IsNullOrEmpty(brightnessQueryContent) && bitmapMetadata.ContainsQuery(brightnessQueryContent) && bitmapMetadata.GetQuery(brightnessQueryContent) is long brightness)
                    {
                        uint numerator = (uint)(brightness & 0xFFFFFFFF);
                        uint denominator = (uint)(brightness >> 32);
                        ifdList.Add(new() { ClassName = BrightnessString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string exposureCompensationQueryContent = GenerateWICQueryContent(bitmapMetadata, "ExposureCompensation");
                    if (!string.IsNullOrEmpty(exposureCompensationQueryContent) && bitmapMetadata.ContainsQuery(exposureCompensationQueryContent) && bitmapMetadata.GetQuery(exposureCompensationQueryContent) is long exposureCompensation)
                    {
                        uint numerator = (uint)(exposureCompensation & 0xFFFFFFFF);
                        uint denominator = (uint)(exposureCompensation >> 32);
                        ifdList.Add(new() { ClassName = ExposureCompensationString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string maxApertureQueryContent = GenerateWICQueryContent(bitmapMetadata, "MaxAperture");
                    if (!string.IsNullOrEmpty(maxApertureQueryContent) && bitmapMetadata.ContainsQuery(maxApertureQueryContent) && bitmapMetadata.GetQuery(maxApertureQueryContent) is ulong maxAperture)
                    {
                        uint numerator = (uint)(maxAperture & 0xFFFFFFFF);
                        uint denominator = (uint)(maxAperture >> 32);
                        ifdList.Add(new() { ClassName = MaxApertureString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string subjectDistQueryContent = GenerateWICQueryContent(bitmapMetadata, "SubjectDistance");
                    if (!string.IsNullOrEmpty(subjectDistQueryContent) && bitmapMetadata.ContainsQuery(subjectDistQueryContent) && bitmapMetadata.GetQuery(subjectDistQueryContent) is ulong subjectDist)
                    {
                        uint numerator = (uint)(subjectDist & 0xFFFFFFFF);
                        uint denominator = (uint)(subjectDist >> 32);
                        ifdList.Add(new() { ClassName = SubjectDistanceString, Content = denominator is not 0 ? string.Format("{0} {1}", Convert.ToString((double)numerator / denominator), MeterString) : string.Format("{0} {1}", "0", MeterString) });
                    }
                    string lightSourceQueryContent = GenerateWICQueryContent(bitmapMetadata, "LightSource");
                    if (!string.IsNullOrEmpty(lightSourceQueryContent) && bitmapMetadata.ContainsQuery(lightSourceQueryContent) && bitmapMetadata.GetQuery(lightSourceQueryContent) is ushort lightSource)
                    {
                        string lightSourceString = lightSource switch
                        {
                            0 => UnknownString,
                            1 => SunlightString,
                            2 => FluorescentLampString,
                            3 => IncandescentLampString,
                            10 => FlashLampString,
                            17 => StandardLightAString,
                            18 => StandardLightBString,
                            19 => StandardLightCString,
                            20 => StandardLightD55String,
                            21 => StandardLightD65String,
                            22 => StandardLightD75String,
                            255 => OtherString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(lightSourceString))
                        {
                            ifdList.Add(new() { ClassName = LightSourceString, Content = lightSourceString });
                        }
                    }
                    string focalLengthQueryContent = GenerateWICQueryContent(bitmapMetadata, "FocalLength");
                    if (!string.IsNullOrEmpty(focalLengthQueryContent) && bitmapMetadata.ContainsQuery(focalLengthQueryContent) && bitmapMetadata.GetQuery(focalLengthQueryContent) is ulong focalLength)
                    {
                        uint numerator = (uint)(focalLength & 0xFFFFFFFF);
                        uint denominator = (uint)(focalLength >> 32);
                        ifdList.Add(new() { ClassName = FocalLengthString, Content = denominator is not 0 ? string.Format("{0} {1}", Convert.ToString((double)numerator / denominator), MillimeterString) : string.Format("{0} {1}", "0", MillimeterString) });
                    }
                    string flashPixVersionQueryContent = GenerateWICQueryContent(bitmapMetadata, "FlashPixVersion");
                    if (!string.IsNullOrEmpty(flashPixVersionQueryContent) && bitmapMetadata.ContainsQuery(flashPixVersionQueryContent) && bitmapMetadata.GetQuery(flashPixVersionQueryContent) is object flashPixVersionObject)
                    {
                        if (flashPixVersionObject is string flashPixVersionString)
                        {
                            ifdList.Add(new() { ClassName = FlashPixVersionString, Content = flashPixVersionString });
                        }
                        else if (flashPixVersionObject is BitmapMetadataBlob flashPixVersionMetadataBlob)
                        {
                            byte[] flashPixVersionBytes = flashPixVersionMetadataBlob.GetBlobValue();
                            ifdList.Add(new() { ClassName = FlashPixVersionString, Content = Encoding.ASCII.GetString(flashPixVersionBytes, 0, 4) });
                        }
                    }
                    string colorIndicatesQueryContent = GenerateWICQueryContent(bitmapMetadata, "ColorIndicates");
                    if (!string.IsNullOrEmpty(colorIndicatesQueryContent) && bitmapMetadata.ContainsQuery(colorIndicatesQueryContent) && bitmapMetadata.GetQuery(colorIndicatesQueryContent) is ushort colorIndicates)
                    {
                        string colorIndicatesString = colorIndicates switch
                        {
                            1 => "sRGB",
                            65535 => "Uncalibrated",
                            _ => UnknownString,
                        };
                        if (!string.IsNullOrEmpty(colorIndicatesString))
                        {
                            ifdList.Add(new() { ClassName = ColorIndicatesString, Content = colorIndicatesString });
                        }
                    }
                    string flashEnergyQueryContent = GenerateWICQueryContent(bitmapMetadata, "FlashEnergy");
                    if (!string.IsNullOrEmpty(flashEnergyQueryContent) && bitmapMetadata.ContainsQuery(flashEnergyQueryContent) && bitmapMetadata.GetQuery(flashEnergyQueryContent) is ulong flashEnergy)
                    {
                        uint numerator = (uint)(flashEnergy & 0xFFFFFFFF);
                        uint denominator = (uint)(flashEnergy >> 32);
                        ifdList.Add(new() { ClassName = FlashEnergyString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string spatialFrequencyResponseQueryContent = GenerateWICQueryContent(bitmapMetadata, "SpatialFrequencyResponse");
                    if (!string.IsNullOrEmpty(spatialFrequencyResponseQueryContent) && bitmapMetadata.ContainsQuery(spatialFrequencyResponseQueryContent) && bitmapMetadata.GetQuery(spatialFrequencyResponseQueryContent) is BitmapMetadataBlob spatialFrequencyResponseMetadataBlob)
                    {
                        byte[] spatialFrequencyResponseBytes = spatialFrequencyResponseMetadataBlob.GetBlobValue();
                        ifdList.Add(new() { ClassName = SpatialFrequencyResponseString, Content = Encoding.ASCII.GetString(spatialFrequencyResponseBytes) });
                    }
                    string focalLengthIn35mmFormatQueryContent = GenerateWICQueryContent(bitmapMetadata, "FocalLengthIn35mmFormat");
                    if (!string.IsNullOrEmpty(focalLengthIn35mmFormatQueryContent) && bitmapMetadata.ContainsQuery(focalLengthIn35mmFormatQueryContent) && bitmapMetadata.GetQuery(focalLengthIn35mmFormatQueryContent) is ushort focalLengthIn35mmFormat)
                    {
                        ifdList.Add(new() { ClassName = FocalLengthIn35mmFormatString, Content = string.Format("{0} {1}", focalLengthIn35mmFormat, MillimeterString) });
                    }
                    string exposureIndexQueryContent = GenerateWICQueryContent(bitmapMetadata, "ExposureIndex");
                    if (!string.IsNullOrEmpty(exposureIndexQueryContent) && bitmapMetadata.ContainsQuery(exposureIndexQueryContent) && bitmapMetadata.GetQuery(exposureIndexQueryContent) is ulong exposureIndex)
                    {
                        uint numerator = (uint)(exposureIndex & 0xFFFFFFFFF);
                        uint denominator = (uint)(exposureIndex >> 32);
                        ifdList.Add(new() { ClassName = ExposureIndexString, Content = denominator is not 0 ? Convert.ToString((double)numerator / denominator) : "0" });
                    }
                    string senseMethodQueryContent = GenerateWICQueryContent(bitmapMetadata, "SenseMethod");
                    if (!string.IsNullOrEmpty(senseMethodQueryContent) && bitmapMetadata.ContainsQuery(senseMethodQueryContent) && bitmapMetadata.GetQuery(senseMethodQueryContent) is ushort senseMethod)
                    {
                        string senseMethodString = senseMethod switch
                        {
                            1 => UnknownString,
                            2 => OneChipColorAreaSensorString,
                            3 => TwoChipColorAreaSensorString,
                            4 => ThreeChipColorAreaSensorString,
                            5 => ColorSequentialAreaSensorString,
                            7 => TrilinearSensorString,
                            8 => ColorSequentialLinearSensorString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(senseMethodString))
                        {
                            ifdList.Add(new() { ClassName = SenseMethodString, Content = senseMethodString });
                        }
                    }
                    string sceneTypeQueryContent = GenerateWICQueryContent(bitmapMetadata, "SceneType");
                    if (!string.IsNullOrEmpty(sceneTypeQueryContent) && bitmapMetadata.ContainsQuery(sceneTypeQueryContent) && bitmapMetadata.GetQuery(sceneTypeQueryContent) is byte senceType)
                    {
                        string sceneTypeString = senceType switch
                        {
                            1 => DirectlyPhotographedString,
                            _ => UnknownString,
                        };
                        if (!string.IsNullOrEmpty(sceneTypeString))
                        {
                            ifdList.Add(new() { ClassName = SceneTypeString, Content = sceneTypeString });
                        }
                    }
                    string cfaPatternQueryContent = GenerateWICQueryContent(bitmapMetadata, "CfaPattern");
                    if (!string.IsNullOrEmpty(cfaPatternQueryContent) && bitmapMetadata.ContainsQuery(cfaPatternQueryContent) && bitmapMetadata.GetQuery(cfaPatternQueryContent) is BitmapMetadataBlob cfaPatternMetadataBlob)
                    {
                        byte[] cfaPatternBytes = cfaPatternMetadataBlob.GetBlobValue();
                        ifdList.Add(new() { ClassName = CfaPatternString, Content = Encoding.ASCII.GetString(cfaPatternBytes) });
                    }
                    string whiteBalanceQueryContent = GenerateWICQueryContent(bitmapMetadata, "WhiteBalance");
                    if (!string.IsNullOrEmpty(whiteBalanceQueryContent) && bitmapMetadata.ContainsQuery(whiteBalanceQueryContent) && bitmapMetadata.GetQuery(whiteBalanceQueryContent) is ushort whiteBalance)
                    {
                        string whiteBalanceString = whiteBalance switch
                        {
                            0 => AutoString,
                            1 => ManualString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(whiteBalanceString))
                        {
                            ifdList.Add(new() { ClassName = WhiteBalanceString, Content = whiteBalanceString });
                        }
                    }
                    if (ifdList.Count > 0)
                    {
                        exifInformationList.Add(new() { GroupName = ExifIFDString, FileInformationInfoList = ifdList });
                    }

                    // EXIF 信息——GPS 部分
                    string gpsLatitudeRefQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSLatitudeRef");
                    if (!string.IsNullOrEmpty(gpsLatitudeRefQueryContent) && bitmapMetadata.ContainsQuery(gpsLatitudeRefQueryContent) && bitmapMetadata.GetQuery(gpsLatitudeRefQueryContent) is string gpsLatitudeRef)
                    {
                        string gpsLatitudeRefString = gpsLatitudeRef switch
                        {
                            "N" => NorthLatitudeString,
                            "S" => SouthLatitudeString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(gpsLatitudeRefString))
                        {
                            gpsList.Add(new() { ClassName = GPSLatitudeRefString, Content = gpsLatitudeRefString });
                        }
                    }
                    string gpsLatitudeQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSLatitude");
                    if (!string.IsNullOrEmpty(gpsLatitudeQueryContent) && bitmapMetadata.ContainsQuery(gpsLatitudeQueryContent) && bitmapMetadata.GetQuery(gpsLatitudeQueryContent) is ulong[] gpsLatitude && gpsLatitude.Length is 3)
                    {
                        uint degreeNumerator = (uint)(gpsLatitude[0] >> 32);
                        uint degreeDenominator = (uint)(gpsLatitude[0] & 0xFFFFFFFF);
                        uint minuteNumerator = (uint)(gpsLatitude[1] >> 32);
                        uint minuteDenominator = (uint)(gpsLatitude[1] & 0xFFFFFFFF);
                        uint secondNumerator = (uint)(gpsLatitude[2] >> 32);
                        uint secondDenominator = (uint)(gpsLatitude[2] & 0xFFFFFFFF);
                        uint degree = degreeNumerator is not 0 ? degreeDenominator / degreeNumerator : 0;
                        uint minute = minuteNumerator is not 0 ? minuteDenominator / minuteNumerator : 0;
                        uint second = secondNumerator is not 0 ? secondDenominator / secondNumerator : 0;
                        gpsList.Add(new() { ClassName = GPSLatitudeString, Content = (degree + minute / 60.0 + second / 3600.0).ToString("F6", CultureInfo.InvariantCulture) });
                    }
                    string gpsLongitudeRefQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSLongitudeRef");
                    if (!string.IsNullOrEmpty(gpsLongitudeRefQueryContent) && bitmapMetadata.ContainsQuery(gpsLongitudeRefQueryContent) && bitmapMetadata.GetQuery(gpsLongitudeRefQueryContent) is string gpsLongitudeRef)
                    {
                        string gpsLongitudeRefString = gpsLongitudeRef switch
                        {
                            "W" => WestLongitudeString,
                            "E" => EastLongitudeString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(gpsLongitudeRefString))
                        {
                            gpsList.Add(new() { ClassName = GPSLongitudeRefString, Content = gpsLongitudeRefString });
                        }
                    }
                    string gpsLongitudeQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSLongitude");
                    if (!string.IsNullOrEmpty(gpsLongitudeQueryContent) && bitmapMetadata.ContainsQuery(gpsLongitudeQueryContent) && bitmapMetadata.GetQuery(gpsLongitudeQueryContent) is ulong[] gpsLongitude && gpsLongitude.Length is 3)
                    {
                        uint degreeNumerator = (uint)(gpsLongitude[0] >> 32);
                        uint degreeDenominator = (uint)(gpsLongitude[0] & 0xFFFFFFFF);
                        uint minuteNumerator = (uint)(gpsLongitude[1] >> 32);
                        uint minuteDenominator = (uint)(gpsLongitude[1] & 0xFFFFFFFF);
                        uint secondNumerator = (uint)(gpsLongitude[2] >> 32);
                        uint secondDenominator = (uint)(gpsLongitude[2] & 0xFFFFFFFF);
                        uint degree = degreeNumerator is not 0 ? degreeDenominator / degreeNumerator : 0;
                        uint minute = minuteNumerator is not 0 ? minuteDenominator / minuteNumerator : 0;
                        uint second = secondNumerator is not 0 ? secondDenominator / secondNumerator : 0;
                        gpsList.Add(new() { ClassName = GPSLongitudeString, Content = (degree + minute / 60.0 + second / 3600.0).ToString("F6", CultureInfo.InvariantCulture) });
                    }
                    string gpsAltitudeRefQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSAltitudeRef");
                    if (!string.IsNullOrEmpty(gpsAltitudeRefQueryContent) && bitmapMetadata.ContainsQuery(gpsAltitudeRefQueryContent) && bitmapMetadata.GetQuery(gpsAltitudeRefQueryContent) is byte gpsAltitudeRef)
                    {
                        string gpsAltitudeRefString = gpsAltitudeRef switch
                        {
                            0 => SeaLevelAboveString,
                            1 => SeaLevelBelowString,
                            _ => string.Empty,
                        };
                        if (!string.IsNullOrEmpty(gpsAltitudeRefString))
                        {
                            gpsList.Add(new() { ClassName = GPSAltitudeRefString, Content = gpsAltitudeRefString });
                        }
                    }
                    string gpsAltitudeQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSAltitude");
                    if (!string.IsNullOrEmpty(gpsAltitudeRefQueryContent) && bitmapMetadata.ContainsQuery(gpsAltitudeQueryContent) && bitmapMetadata.GetQuery(gpsAltitudeQueryContent) is ulong gpsAltitude)
                    {
                        uint numerator = (uint)(gpsAltitude >> 32);
                        uint denominator = (uint)(gpsAltitude & 0xFFFFFFFF);
                        gpsList.Add(new() { ClassName = GPSAltitudeString, Content = denominator is not 0 ? string.Format("{0} {1}", Convert.ToString((double)numerator / denominator), MeterString) : string.Format("{0} {1}", "0", MeterString) });
                    }
                    string gpsTimeStampQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSTimeStamp");
                    if (!string.IsNullOrEmpty(gpsTimeStampQueryContent) && bitmapMetadata.ContainsQuery(gpsTimeStampQueryContent) && bitmapMetadata.GetQuery(gpsTimeStampQueryContent) is ulong[] gpsTimeStamp && gpsTimeStamp.Length is 3)
                    {
                        uint hourNumerator = (uint)(gpsTimeStamp[0] >> 32);
                        uint hourDenominator = (uint)(gpsTimeStamp[0] & 0xFFFFFFFF);
                        uint minuteNumerator = (uint)(gpsTimeStamp[1] >> 32);
                        uint minuteDenominator = (uint)(gpsTimeStamp[1] & 0xFFFFFFFF);
                        uint secondNumerator = (uint)(gpsTimeStamp[2] >> 32);
                        uint secondDenominator = (uint)(gpsTimeStamp[2] & 0xFFFFFFFF);
                        if (hourNumerator is not 0 && minuteNumerator is not 0 && secondNumerator is not 0)
                        {
                            uint hour = hourNumerator is not 0 ? hourDenominator / hourNumerator : 0;
                            uint minute = minuteNumerator is not 0 ? minuteDenominator / minuteNumerator : 0;
                            uint second = secondNumerator is not 0 ? secondDenominator / secondNumerator : 0;
                            gpsList.Add(new() { ClassName = GPSTimeStampString, Content = string.Format("{0}:{1}:{2}", hour, minute, second) });
                        }
                    }
                    string gpsProcessingMethodQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSProcessingMethod");
                    if (!string.IsNullOrEmpty(gpsProcessingMethodQueryContent) && bitmapMetadata.ContainsQuery(gpsProcessingMethodQueryContent) && bitmapMetadata.GetQuery(gpsProcessingMethodQueryContent) is string gpsProcessingMethod && !string.IsNullOrEmpty(gpsProcessingMethod))
                    {
                        gpsList.Add(new() { ClassName = GPSProcessingMethodString, Content = gpsProcessingMethod });
                    }
                    string gpsDateStampQueryContent = GenerateWICQueryContent(bitmapMetadata, "GPSDateStamp");
                    if (!string.IsNullOrEmpty(gpsDateStampQueryContent) && bitmapMetadata.ContainsQuery(gpsDateStampQueryContent) && bitmapMetadata.GetQuery(gpsDateStampQueryContent) is string gpsDateStamp && DateTime.TryParseExact(gpsDateStamp, "yyyy:MM:dd", null, DateTimeStyles.None, out DateTime gpsDate))
                    {
                        gpsList.Add(new() { ClassName = GPSDateStampString, Content = gpsDate.ToString("yyyy/MM/dd") });
                    }
                    if (gpsList.Count > 0)
                    {
                        exifInformationList.Add(new() { GroupName = GPSString, FileInformationInfoList = gpsList });
                    }
                    return exifInformationList.AsReadOnly();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetExifInformationCollection), 1, e);
                return null;
            }
        }

        /// <summary>
        /// 生成 Windows 图像处理组件查询内容
        /// </summary>
        private string GenerateWICQueryContent(BitmapMetadata bitmapMetadata, string queryContent)
        {
            if (bitmapMetadata is null || string.IsNullOrEmpty(queryContent))
            {
                return default;
            }

            StringBuilder generatedQueryContentBuilder = new();

            if (bitmapMetadata.ContainsQuery("/app1/ifd"))
            {
                generatedQueryContentBuilder.Append("/app1/ifd");
            }
            else if (bitmapMetadata.ContainsQuery("/ifd"))
            {
                generatedQueryContentBuilder.Append("/ifd");
            }

            switch (queryContent)
            {
                case "ResolutionUnit":
                    {
                        generatedQueryContentBuilder.Append("/{ushort=296}");
                        break;
                    }
                case "ExposureTime":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=33434}");
                        break;
                    }
                case "ShutterSpeed":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37377}");
                        break;
                    }
                case "MeteringMode":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37383}");
                        break;
                    }
                case "FlashMode":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37385}");
                        break;
                    }
                case "FNumber":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=33437}");
                        break;
                    }
                case "ExposureProgram":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=34850}");
                        break;
                    }
                case "SpectralSense":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=34852}");
                        break;
                    }
                case "ISOSpeed":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=34855}");
                        break;
                    }
                case "OECF":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=34856}");
                        break;
                    }
                case "Version":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=36864}");
                        break;
                    }
                case "CompressionConfig":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37121}");
                        break;
                    }
                case "CompressionBitsPerPixel":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37122}");
                        break;
                    }
                case "Aperture":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37378}");
                        break;
                    }
                case "Brightness":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37379}");
                        break;
                    }
                case "ExposureCompensation":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37380}");
                        break;
                    }
                case "MaxAperture":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37381}");
                        break;
                    }
                case "SubjectDistance":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37382}");
                        break;
                    }
                case "LightSource":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37384}");
                        break;
                    }

                case "FocalLength":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=37386}");
                        break;
                    }
                case "FlashPixVersion":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=40960}");
                        break;
                    }
                case "ColorIndicates":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=40961}");
                        break;
                    }
                case "FlashEnergy":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41483}");
                        break;
                    }
                case "SpatialFrequencyResponse":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41484}");
                        break;
                    }
                case "FocalLengthIn35mmFormat":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41989}");
                        break;
                    }
                case "ExposureIndex":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41493}");
                        break;
                    }
                case "SenseMethod":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41495}");
                        break;
                    }
                case "SceneType":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41729}");
                        break;
                    }
                case "CfaPattern":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41730}");
                        break;
                    }
                case "WhiteBalance":
                    {
                        generatedQueryContentBuilder.Append("/exif/{ushort=41987}");
                        break;
                    }
                case "GPSLatitudeRef":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=1}");
                        break;
                    }
                case "GPSLatitude":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=2}");
                        break;
                    }
                case "GPSLongitudeRef":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=3}");
                        break;
                    }
                case "GPSLongitude":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=4}");
                        break;
                    }
                case "GPSAltitudeRef":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=5}");
                        break;
                    }
                case "GPSAltitude":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=6}");
                        break;
                    }
                case "GPSTimeStamp":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=7}");
                        break;
                    }
                case "GPSProcessingMethod":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=27}");
                        break;
                    }
                case "GPSDateStamp":
                    {
                        generatedQueryContentBuilder.Append("/gps/{ushort=29}");
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
            return generatedQueryContentBuilder.ToString();
        }

        /// <summary>
        /// 获取文件信息文本内容
        /// </summary>
        private async Task<string> GetFileInformationContentAsync(ReadOnlyCollection<FileInformationInfoModel> fileInformationCollection)
        {
            if (fileInformationCollection is null || fileInformationCollection.Count is 0)
            {
                return default;
            }

            return await Task.Run(() =>
            {
                StringBuilder fileInformationBuilder = new();
                foreach (FileInformationInfoModel fileInformationInfoItem in fileInformationCollection)
                {
                    fileInformationBuilder.AppendLine(string.Format("{0}\t{1}", fileInformationInfoItem.ClassName, fileInformationInfoItem.Content));
                }
                return fileInformationBuilder.ToString();
            });
        }

        /// <summary>
        /// 获取文件信息文本内容
        /// </summary>
        private async Task<string> GetFileInformationGroupContentAsync(ReadOnlyCollection<FileInformationInfoGroupModel> fileInformationInfoGroupCollection)
        {
            if (fileInformationInfoGroupCollection is null || fileInformationInfoGroupCollection.Count is 0)
            {
                return default;
            }

            return await Task.Run(() =>
            {
                StringBuilder fileInformationGroupBuilder = new();
                foreach (FileInformationInfoGroupModel fileInformationInfoGroupItem in fileInformationInfoGroupCollection)
                {
                    fileInformationGroupBuilder.AppendLine(fileInformationInfoGroupItem.GroupName);
                    if (fileInformationInfoGroupItem.FileInformationInfoList is not null && fileInformationInfoGroupItem.FileInformationInfoList.Count > 0)
                    {
                        foreach (FileInformationInfoModel fileInformationInfoItem in fileInformationInfoGroupItem.FileInformationInfoList)
                        {
                            fileInformationGroupBuilder.AppendLine(string.Format("{0}\t{1}", fileInformationInfoItem.ClassName, fileInformationInfoItem.Content));
                        }
                    }
                    fileInformationGroupBuilder.AppendLine();
                }
                return fileInformationGroupBuilder.ToString();
            });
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
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(GetDragDropSelectedFileCollectionAsync), 1, e);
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

        /// <summary>
        /// 查看文件属性
        /// </summary>
        private void OpenFileProperties(string filePath)
        {
            Task.Run(() =>
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                {
                    return;
                }

                try
                {
                    StringCollection stringCollection = [filePath];
                    DataObject data = new();
                    data.SetData("Preferred DropEffect", true, new MemoryStream([5, 0, 0, 0]));
                    data.SetData("Shell IDList Array", true, CreateShellIDList(stringCollection));
                    data.SetFileDropList(stringCollection);
                    Shell32Library.SHMultiFileProperties(data, 0);
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OpenFileProperties), 1, e);
                }
            });
        }

        /// <summary>
        /// 查看文件属性
        /// </summary>
        private void OpenFileLocation(string filePath)
        {
            Task.Run(() =>
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    return;
                }

                try
                {
                    if (File.Exists(filePath))
                    {
                        nint pidlList = Shell32Library.ILCreateFromPath(filePath);
                        if (pidlList is not 0)
                        {
                            Shell32Library.SHOpenFolderAndSelectItems(pidlList, 0, 0, 0);
                            Shell32Library.ILFree(pidlList);
                        }
                    }
                    else
                    {
                        string directoryPath = Path.GetDirectoryName(filePath);

                        if (Directory.Exists(directoryPath))
                        {
                            Process.Start(directoryPath);
                        }
                        else
                        {
                            Process.Start(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
                        }
                    }
                }
                catch (Exception e)
                {
                    LogService.WriteLog(TraceEventType.Error, nameof(ModernFormatConverter), nameof(FileInformationPage), nameof(OpenFileLocation), 1, e);
                }
            });
        }

        /// <summary>
        /// 显示分享面板
        /// </summary>
        private void ShowShareUI(ReadOnlyCollection<StorageFile> fileCollection)
        {
            if (fileCollection is null || fileCollection.Count is 0)
            {
                return;
            }

            if (dataTransferManagerInterop is not null)
            {
                dataTransferManagerInterop.GetForWindow((nint)MainWindow.Current.AppWindow.Id.Value, new("A5CAEE9B-8708-49D1-8D36-67D25A8DA00C"), out DataTransferManager dataTransferManager);
                dataTransferManager.DataRequested += (sender, args) => OnDataRequested(sender, args, fileCollection);
                dataTransferManagerInterop.ShowShareUIForWindow((nint)MainWindow.Current.AppWindow.Id.Value);
            }
        }

        private static MemoryStream CreateShellIDList(StringCollection fileNameCollection)
        {
            if (fileNameCollection is null || fileNameCollection.Count is 0)
            {
                return default;
            }

            int pos = 0;
            byte[][] pidls = new byte[fileNameCollection.Count][];
            foreach (object filename in fileNameCollection)
            {
                nint pidl = Shell32Library.ILCreateFromPath(filename.ToString());
                int pidlSize = Shell32Library.ILGetSize(pidl);
                pidls[pos] = new byte[pidlSize];
                Marshal.Copy(pidl, pidls[pos++], 0, pidlSize);
                Shell32Library.ILFree(pidl);
            }

            int pidlOffset = 4 * (fileNameCollection.Count + 2);
            MemoryStream memoryStream = new();
            BinaryWriter binaryWriter = new(memoryStream);
            binaryWriter.Write(fileNameCollection.Count);
            binaryWriter.Write(pidlOffset);
            pidlOffset += 4;
            foreach (byte[] pidl in pidls)
            {
                binaryWriter.Write(pidlOffset);
                pidlOffset += pidl.Length;
            }

            binaryWriter.Write(0);
            foreach (byte[] pidl in pidls)
            {
                binaryWriter.Write(pidl);
            }

            binaryWriter.Dispose();
            return memoryStream;
        }

        /// <summary>
        /// 获取文件信息解析是否成功
        /// </summary>
        private Visibility GetFileInformationSuccessfullyState(FileInformationResultKind fileInformationResultKind, bool isSuccessfully)
        {
            return isSuccessfully ? fileInformationResultKind is FileInformationResultKind.HasResult ? Visibility.Visible : Visibility.Collapsed : fileInformationResultKind is FileInformationResultKind.HasResult ? Visibility.Collapsed : Visibility.Visible;
        }

        /// <summary>
        /// 检查文件信息解析是否成功
        /// </summary>
        private Visibility CheckFileInformationState(FileInformationResultKind fileInformationResultKind, FileInformationResultKind comparedFileInformationResultKind)
        {
            return Equals(fileInformationResultKind, comparedFileInformationResultKind) ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// 检查文件类型解析是否成功
        /// </summary>
        private Visibility CheckFileTypeKindState(FileTypeKind fileTypeKind, FileTypeKind comparedFileTypeKind)
        {
            return Equals(fileTypeKind, comparedFileTypeKind) ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// 获取是否正在解析中
        /// </summary>
        private bool GetIsParsing(FileInformationResultKind fileInformationReusltKind)
        {
            return fileInformationReusltKind is not FileInformationResultKind.Parsing;
        }

        /// <summary>
        /// 获取 EXIF 信息的显示状态
        /// </summary>
        private Visibility GetExifInformationVisibility(int exifPartIFD0Count, int exifPartIFDCount, int exifPartGPSCount, bool needReverse)
        {
            return needReverse ? (exifPartIFD0Count + exifPartIFDCount + exifPartGPSCount) > 0 ? Visibility.Collapsed : Visibility.Visible : (exifPartIFD0Count + exifPartIFDCount + exifPartGPSCount) > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// 获取选中项对应内容显示状态
        /// </summary>
        private Visibility GetSelectedTabViewItemVisibility(int selectedIndex, int comparedIndex)
        {
            return Equals(selectedIndex, comparedIndex) ? Visibility.Visible : Visibility.Collapsed;
        }

        #endregion 第六部分：数据操作与业务逻辑
    }
}
