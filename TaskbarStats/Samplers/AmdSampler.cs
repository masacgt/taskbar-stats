using System.Runtime.InteropServices;
using TaskbarStats.Utils;

namespace TaskbarStats.Samplers;

// Windows supplies adapter-wide counters. ADL2 adds optional Radeon telemetry.
internal sealed class AmdSampler : IDisposable
{
    private const string Dll = "atiadlxx.dll";
    private static readonly Allocate Allocator = AllocateMemory;
    private IntPtr _context;
    private int _index;
    private bool _activity = true;
    private bool _temperature = true;

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr Allocate(int bytes);

    private static IntPtr AllocateMemory(int bytes)
    {
        try { return bytes > 0 ? Marshal.AllocHGlobal(bytes) : IntPtr.Zero; }
        catch (OutOfMemoryException) { return IntPtr.Zero; }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
    private struct AdapterInfo
    {
        public int Size, Index;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Udid;
        public int Bus, Device, Function, Vendor;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Display;
        public int Present, Exists;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Driver;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string DriverExt;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Pnp;
        public int DisplayIndex;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Activity
    {
        public int Size, EngineClock, MemoryClock, Voltage, Percent, Level, Speed, Lanes, MaxLanes, Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Temperature { public int Size, MilliCelsius; }

    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Main_Control_Create(Allocate allocate, int connected, out IntPtr context);
    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Main_Control_Destroy(IntPtr context);
    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Adapter_NumberOfAdapters_Get(IntPtr context, out int count);
    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Adapter_AdapterInfo_Get(IntPtr context, [In, Out] AdapterInfo[] adapters, int bytes);
    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Overdrive5_CurrentActivity_Get(IntPtr context, int index, ref Activity activity);
    [DllImport(Dll, ExactSpelling = true)]
    private static extern int ADL2_Overdrive5_Temperature_Get(IntPtr context, int index, int controller, ref Temperature temp);

    public static AmdSampler? TryCreate(string name)
    {
        var sampler = new AmdSampler();
        try
        {
            if (sampler.Initialize(name)) return sampler;
            CrashLog.Write("gpu: no matching ADL2 device, using Windows counters");
        }
        catch (Exception ex)
        {
            CrashLog.Write("gpu: ADL2 unavailable, using Windows counters", ex);
        }
        sampler.Dispose();
        return null;
    }

    private bool Initialize(string name)
    {
        if (ADL2_Main_Control_Create(Allocator, 1, out var context) != 0 || context == IntPtr.Zero)
            return false;
        _context = context;
        if (ADL2_Adapter_NumberOfAdapters_Get(context, out int count) != 0 || count is < 1 or > 256)
            return false;

        var adapters = new AdapterInfo[count];
        int size = Marshal.SizeOf<AdapterInfo>();
        for (int i = 0; i < count; i++) adapters[i].Size = size;
        if (ADL2_Adapter_AdapterInfo_Get(context, adapters, count * size) != 0) return false;
        foreach (var adapter in adapters)
        {
            if (adapter.Present == 0 || !string.Equals(adapter.Name?.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;
            _index = adapter.Index;
            CrashLog.Write($"gpu: ADL2 {name} index={_index}");
            return true;
        }
        return false;
    }

    public void Enrich(GpuSnapshot sample)
    {
        if (_activity)
        {
            try
            {
                var data = new Activity { Size = Marshal.SizeOf<Activity>() };
                if (ADL2_Overdrive5_CurrentActivity_Get(_context, _index, ref data) == 0)
                {
                    if (data.EngineClock > 0) sample.ClockMHz = data.EngineClock / 100;
                    if (data.Percent is >= 0 and <= 100) sample.UtilizationPercent ??= data.Percent;
                }
            }
            catch (EntryPointNotFoundException) { _activity = false; }
        }
        if (_temperature)
        {
            try
            {
                var data = new Temperature { Size = Marshal.SizeOf<Temperature>() };
                if (ADL2_Overdrive5_Temperature_Get(_context, _index, 0, ref data) == 0
                    && data.MilliCelsius is > 0 and < 150000)
                    sample.TemperatureC = data.MilliCelsius / 1000;
            }
            catch (EntryPointNotFoundException) { _temperature = false; }
        }
    }

    public void Dispose()
    {
        if (_context == IntPtr.Zero) return;
        try { ADL2_Main_Control_Destroy(_context); }
        catch (Exception ex) { CrashLog.Write("gpu: ADL2 cleanup failed", ex); }
        _context = IntPtr.Zero;
    }
}
