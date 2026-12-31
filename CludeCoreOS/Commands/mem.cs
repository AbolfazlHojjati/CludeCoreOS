using System;
using System.Diagnostics;
using System.Management;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void mem()
        {
            History.Add("mem");
            if (OperatingSystem.IsWindows())
            {
                long cludecoreUsed = Process.GetCurrentProcess().WorkingSet64;
                Console.WriteLine("CludeCore Used: " + cludecoreUsed / 1024 / 1024 + " MB");
                ulong totalRam = 0;
                var seracher1 = new ManagementObjectSearcher("Select TotalPhysicalMemory From Win32_ComputerSystem");
                foreach (ManagementObject obj in seracher1.Get())
                {
                    totalRam = (ulong)obj["TotalPhysicalMemory"];
                }
                totalRam /= 1024 * 1024;
                Console.WriteLine("Total Ram: {0} MB", totalRam);

                ulong freeRam = 0;
                var seracher2 = new ManagementObjectSearcher("Select FreePhysicalMemory From Win32_OperatingSystem");
                foreach (ManagementObject obj in seracher2.Get())
                {
                    freeRam = (ulong)obj["FreePhysicalMemory"];
                }
                freeRam /= 1024;
                Console.WriteLine("Used Ram: {0} MB", (totalRam - freeRam));
                Console.WriteLine("Free Ram: {0} MB", freeRam);
                Result = freeRam.ToString();
            }
            else
            {
                Error.ThisFeatureOnlySupportedOnWindows();
            }
        }
    }
}
