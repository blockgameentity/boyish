using System.Runtime.InteropServices;
// ReSharper disable InconsistentNaming

namespace boyish;

public static partial class Native
{
    [LibraryImport("User32.dll", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)] 
    public static partial int MessageBox(
        IntPtr hWnd,
        string lpText,
        string lpCaption,
        long uType
    );

    public const long MB_ICONWARNING = 0x00000030L;
    public const long MB_YESNO = 0x00000004L;

    public const int IDYES = 6;
}