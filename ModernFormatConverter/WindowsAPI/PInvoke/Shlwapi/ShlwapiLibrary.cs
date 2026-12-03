using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

// 抑制 CA1401 警告
#pragma warning disable CA1401

namespace ModernFormatConverter.WindowsAPI.PInvoke.Shlwapi
{
    /// <summary>
    /// Shlwapi.dll 函数库
    /// </summary>
    internal static class ShlwapiLibrary
    {
        private const string Shlwapi = "shlwapi.dll";

        /// <summary>
        /// 根据文件的扩展名检索文件的感知类型。
        /// </summary>
        /// <param name="pszExt">指向包含文件扩展名的缓冲区的指针。 这应包括前导句点，例如“.txt”。</param>
        /// <param name="ptype">指向指示感知类型的 PERCEIVED 值的指针。</param>
        /// <param name="pflag">指向值的指针，该值指示感知到的类型信息的源。 以下一个或多个值。</param>
        /// <param name="ppszType">如果函数返回成功代码，则包含指向接收感知类型字符串（例如“text”或“video”）的缓冲区的指针的地址。 此值可以为 NULL。</param>
        /// <returns>如果此函数成功，则返回 S_OK。 否则，将返回 HRESULT 错误代码。</returns>
        [DllImport(Shlwapi, CharSet = CharSet.Unicode, EntryPoint = "AssocGetPerceivedType", PreserveSig = true)]
        internal static extern int AssocGetPerceivedType([MarshalAs(UnmanagedType.LPWStr)] string pszExt, out PERCEIVED ptype, out PERCEIVEDFLAG pflag, out nint ppszType);

        /// <summary>
        /// 打开或创建文件，并检索要读取或写入该文件的流。
        /// </summary>
        /// <param name="pszFile">指向以 null 结尾的字符串的指针，该字符串指定文件名。</param>
        /// <param name="grfMode">用于指定文件访问模式以及如何创建和删除公开流的对象的一个或多个 STGM 值。</param>
        /// <param name="dwAttributes">一个或多个标志值，用于在创建新文件时指定文件属性。 有关可能值的完整列表，请参阅 CreateFile 函数的 dwFlagsAndAttributes 参数。</param>
        /// <param name="fCreate">一个 BOOL 值，可帮助与 grfMode 一起指定在创建流时应如何处理现有文件。 有关详细信息，请参阅“备注”。</param>
        /// <param name="pstmTemplate">保留。</param>
        /// <param name="ppstm">接收与文件关联的流的 IStream 接口指针。</param>
        /// <returns>如果此函数成功，则返回 S_OK。 否则，将返回 HRESULT 错误代码。</returns>
        [DllImport(Shlwapi, CharSet = CharSet.Unicode, EntryPoint = "SHCreateStreamOnFileEx", PreserveSig = true)]
        internal static extern int SHCreateStreamOnFileEx([MarshalAs(UnmanagedType.LPWStr)] string pszFile, STGM grfMode, uint dwAttributes, bool fCreate, [MarshalAs(UnmanagedType.Interface)] IStream pstmTemplate, [MarshalAs(UnmanagedType.Interface)] out IStream ppstm);
    }
}
