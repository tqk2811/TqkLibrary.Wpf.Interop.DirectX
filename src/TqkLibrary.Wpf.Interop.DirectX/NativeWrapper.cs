using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TqkLibrary.Wpf.Interop.DirectX
{
    internal static class NativeWrapper
    {
        const string _dllName = "TqkLibrary.Wpf.Interop.DirectX.Native.dll";
#if DEBUG
        static NativeWrapper()
        {
            // GetEntryAssembly() is null under the VS XAML designer / some test hosts, and
            // Location is empty for single-file publish; fall back so we never NRE here.
            Assembly asm = Assembly.GetEntryAssembly() ?? typeof(NativeWrapper).Assembly;
            string baseDir = string.IsNullOrEmpty(asm.Location)
                ? AppContext.BaseDirectory
                : Path.GetDirectoryName(asm.Location);

            string path = Path.Combine(
                baseDir,
                Environment.Is64BitProcess ? "x64" : "x86");

            // Don't throw from the static ctor: that would turn every native call into a
            // TypeInitializationException. The DLL may still be found via the default search path.
            if (!SetDllDirectory(path))
                System.Diagnostics.Debug.WriteLine($"SetDllDirectory('{path}') failed: {Marshal.GetLastWin32Error()}");
        }

        // Kernel32 exports are stdcall (WINAPI), not cdecl.
        [DllImport("Kernel32.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Winapi, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetDllDirectory(string PathName);
#endif


        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ReleaseInterface(ref IntPtr pointer);


        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int InitD3D10(ref SurfaceQueueInterop surfaceQueueInterop);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int InitD3D9(ref SurfaceQueueInterop surfaceQueueInterop);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int InitSurfaces(ref SurfaceQueueInterop surfaceQueueInterop);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int _IDirect3DDevice9Ex_CheckDeviceState(IntPtr pointer);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int QueueHelper_GetDXGISurface(ref SurfaceQueueInterop surfaceQueueInterop, ref QueueHelperStruct queueHelperStruct);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int QueueHelper_GetSurface9(ref SurfaceQueueInterop surfaceQueueInterop, ref QueueHelperStruct queueHelperStruct);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int QueueHelper_ABProducerEnqueueTexture9(ref SurfaceQueueInterop surfaceQueueInterop, ref QueueHelperStruct queueHelperStruct);

        [DllImport(_dllName, CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        internal static extern void QueueHelper_Release(ref QueueHelperStruct queueHelperStruct);
    }
}
