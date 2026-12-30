using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
internal static class Cores {
    internal static void Apply(System.Diagnostics.Process p) {
        if(Environment.ProcessorCount!=32)return;
        var cpu=Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString",null) as string;
        if(cpu==null || !System.Text.RegularExpressions.Regex.IsMatch(cpu,@"\bi9-14900K\b"))return;
        int mask=Choose(false);
        if(mask!=0 && (p.ProcessorAffinity.ToInt64()&mask)==mask)p.ProcessorAffinity=new IntPtr(mask);
    }
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetSystemCpuSetInformation([Out] byte[] buffer, uint size,
        out uint bytes, IntPtr process, uint flags);
    public static int Choose(bool physicalOnly) {
        uint n;
        GetSystemCpuSetInformation(null, 0, out n, IntPtr.Zero, 0);
        if (n < 32 || n > 1048576) return 0;
        byte[] data = new byte[n];
        if (!GetSystemCpuSetInformation(data, n, out n, IntPtr.Zero, 0)) return 0;
        int mask = 0, logical = 0, efficiency = 0;
        var cores = new HashSet<byte>();
        for (int i = 0; i < n; ) {
            if (n - i < 8) return 0;
            int size = BitConverter.ToInt32(data, i);
            if (size < 8 || size > n - i) return 0;
            if (BitConverter.ToInt32(data, i+4) == 0) {
                if (size < 20 || BitConverter.ToUInt16(data, i+12) != 0) return 0;
                int lp = data[i+14], kind = data[i+18];
                if (kind == 1 && lp < 16) {
                    bool first = cores.Add(data[i+15]);
                    if (first || !physicalOnly) mask |= 1 << lp;
                    logical++;
                } else if (kind == 0 && lp >= 16 && lp < 32) {
                    efficiency++;
                } else return 0;
            }
            i += size;
        }
        if (logical != 16 || efficiency != 16 || cores.Count != 8) return 0;
        return mask == (physicalOnly ? 0x5555 : 0xffff) ? mask : 0;
    }
}
