using System.Reflection;
using System.Resources;

namespace ModernFormatConverter.Services.Root
{
    /// <summary>
    /// 应用资源服务
    /// </summary>
    internal static class ResourceService
    {
        private static Assembly CurrentAssembly { get; } = Assembly.GetExecutingAssembly();

        internal static ResourceManager AppInformationResource { get; } = new("ModernFormatConverter.Strings.AppInformation", CurrentAssembly);

        internal static ResourceManager AudioConversionResource { get; } = new("ModernFormatConverter.Strings.AudioConversion", CurrentAssembly);

        internal static ResourceManager AudioConversionOutputConfigurationResource { get; } = new("ModernFormatConverter.Strings.AudioConversionOutputConfiguration", CurrentAssembly);

        internal static ResourceManager AudioEditResource { get; } = new("ModernFormatConverter.Strings.AudioEdit", CurrentAssembly);

        internal static ResourceManager AudioListResource { get; } = new("ModernFormatConverter.Strings.AudioList", CurrentAssembly);

        internal static ResourceManager ConversionToolsResource { get; } = new("ModernFormatConverter.Strings.ConversionTools", CurrentAssembly);

        internal static ResourceManager CustomCommandResource { get; } = new("ModernFormatConverter.Strings.CustomCommand", CurrentAssembly);

        internal static ResourceManager FileInformationResource { get; } = new("ModernFormatConverter.Strings.FileInformation", CurrentAssembly);

        internal static ResourceManager HATestResource { get; } = new("ModernFormatConverter.Strings.HATest", CurrentAssembly);

        internal static ResourceManager HomeResource { get; } = new("ModernFormatConverter.Strings.Home", CurrentAssembly);

        internal static ResourceManager LicenseResource { get; } = new("ModernFormatConverter.Strings.License", CurrentAssembly);

        internal static ResourceManager NotificationTipResource { get; } = new("ModernFormatConverter.Strings.NotificationTip", CurrentAssembly);

        internal static ResourceManager PhotoConversionResource { get; } = new("ModernFormatConverter.Strings.PhotoConversion", CurrentAssembly);

        internal static ResourceManager PhotoConversionOutputConfigurationResource { get; } = new("ModernFormatConverter.Strings.PhotoConversionOutputConfiguration", CurrentAssembly);

        internal static ResourceManager PhotoListResource { get; } = new("ModernFormatConverter.Strings.PhotoList", CurrentAssembly);

        internal static ResourceManager RestartAppsResource { get; } = new("ModernFormatConverter.Strings.RestartApps", CurrentAssembly);

        internal static ResourceManager SettingsAboutResource { get; } = new("ModernFormatConverter.Strings.SettingsAbout", CurrentAssembly);

        internal static ResourceManager SettingsAdvancedResource { get; } = new("ModernFormatConverter.Strings.SettingsAdvanced", CurrentAssembly);

        internal static ResourceManager SettingsGeneralResource { get; } = new("ModernFormatConverter.Strings.SettingsGeneral", CurrentAssembly);

        internal static ResourceManager SettingsResource { get; } = new("ModernFormatConverter.Strings.Settings", CurrentAssembly);

        internal static ResourceManager TaskManagerResource { get; } = new("ModernFormatConverter.Strings.TaskManager", CurrentAssembly);

        internal static ResourceManager TextToAudioOutputConfigurationResource { get; } = new("ModernFormatConverter.Strings.TextToAudioOutputConfiguration", CurrentAssembly);

        internal static ResourceManager UpdateAppResource { get; } = new("ModernFormatConverter.Strings.UpdateApp", CurrentAssembly);

        internal static ResourceManager VideoConversionResource { get; } = new("ModernFormatConverter.Strings.VideoConversion", CurrentAssembly);

        internal static ResourceManager VideoConversionOutputConfigurationResource { get; } = new("ModernFormatConverter.Strings.VideoConversionOutputConfiguration", CurrentAssembly);

        internal static ResourceManager VideoEditResource { get; } = new("ModernFormatConverter.Strings.VideoEdit", CurrentAssembly);

        internal static ResourceManager VideoListResource { get; } = new("ModernFormatConverter.Strings.VideoList", CurrentAssembly);

        internal static ResourceManager VideoExportPictureOutputConfigurationResource { get; } = new("ModernFormatConverter.Strings.VideoExportPictureOutputConfiguration", CurrentAssembly);

        internal static ResourceManager WindowResource { get; } = new("ModernFormatConverter.Strings.Window", CurrentAssembly);
    }
}
