using System;
using System.Runtime.InteropServices;

namespace HushBox
{
    internal static class AudioService
    {
        private static IAudioEndpointVolume? _endpointVolume;

        private static void EnsureEndpoint()
        {
            if (_endpointVolume != null) return;

            var clsidMMDeviceEnumerator = new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E");
            var iidIMMDeviceEnumerator = new Guid("A95664D2-9614-4F35-A746-DE8DB63617E6");
            var iidIAudioEndpointVolume = new Guid("5CDF2C82-841E-4546-9722-0CF74078229A");

            var type = Type.GetTypeFromCLSID(clsidMMDeviceEnumerator);
            if (type == null) throw new InvalidOperationException("MMDeviceEnumerator not available on this system.");

            var enumerator = (IMMDeviceEnumerator)Activator.CreateInstance(type)!;
            enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out var device);

            var iid = iidIAudioEndpointVolume;
            device.Activate(ref iid, CLSCTX.ALL, IntPtr.Zero, out var obj);
            _endpointVolume = (IAudioEndpointVolume)obj!;
        }

        public static bool GetMute()
        {
            try
            {
                EnsureEndpoint();
                _endpointVolume!.GetMute(out var mute);
                return mute;
            }
            catch
            {
                return false;
            }
        }

        public static void SetMute(bool mute)
        {
            EnsureEndpoint();
            Guid guid = Guid.Empty;
            _endpointVolume!.SetMute(mute, ref guid);
        }

        public static float GetMasterVolume()
        {
            EnsureEndpoint();
            _endpointVolume!.GetMasterVolumeLevelScalar(out var level);
            return level; // 0.0 - 1.0
        }

        public static void SetMasterVolume(float level)
        {
            EnsureEndpoint();
            Guid guid = Guid.Empty;
            _endpointVolume!.SetMasterVolumeLevelScalar(level, ref guid);
        }

        private const int CLSCTX_INPROC_SERVER = 0x1;
        private const int CLSCTX_INPROC_HANDLER = 0x2;
        private const int CLSCTX_LOCAL_SERVER = 0x4;

        private static class CLSCTX
        {
            public const int INPROC_SERVER = CLSCTX_INPROC_SERVER;
            public const int INPROC_HANDLER = CLSCTX_INPROC_HANDLER;
            public const int LOCAL_SERVER = CLSCTX_LOCAL_SERVER;
            public const int ALL = CLSCTX_INPROC_SERVER | CLSCTX_INPROC_HANDLER | CLSCTX_LOCAL_SERVER;
        }

        [ComImport]
        [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            int NotImpl1();
            [PreserveSig]
            int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppDevice);
            // rest not implemented
        }

        private enum EDataFlow
        {
            eRender,
            eCapture,
            eAll
        }

        private enum ERole
        {
            eConsole,
            eMultimedia,
            eCommunications
        }

        [ComImport]
        [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig]
            int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
            // rest not implemented
        }

        [ComImport]
        [Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            // many methods; we only declare ones we use
            [PreserveSig]
            int RegisterControlChangeNotify(IntPtr pNotify);
            [PreserveSig]
            int UnregisterControlChangeNotify(IntPtr pNotify);
            [PreserveSig]
            int GetChannelCount(out uint pnChannelCount);
            [PreserveSig]
            int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
            [PreserveSig]
            int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
            [PreserveSig]
            int GetMasterVolumeLevel(out float pfLevelDB);
            [PreserveSig]
            int GetMasterVolumeLevelScalar(out float pfLevel);
            [PreserveSig]
            int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
            [PreserveSig]
            int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
            [PreserveSig]
            int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
            [PreserveSig]
            int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
            [PreserveSig]
            int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
            [PreserveSig]
            int GetMute(out bool pbMute);
            // rest not declared
        }
    }
}
