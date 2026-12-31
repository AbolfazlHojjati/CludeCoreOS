using System;
using System.Management;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void devlist()
        {
            History.Add("devlist");
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity");
                    EmptyResultPipe();
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        Console.WriteLine("Device: " + obj["Name"]);
                        Result += obj["Name"] + "\n";
                    }
                }
                catch (Exception)
                {
                    Error.SomethingWrong("devlist");
                }
            }
            else
            {
                Error.ThisFeatureOnlySupportedOnWindows();
            }
        }
    }
}
