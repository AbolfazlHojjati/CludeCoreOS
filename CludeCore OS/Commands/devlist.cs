using System;
using System.Management;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void devlist()
        {
            History.Add("devlist");
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity");
                foreach (ManagementObject obj in searcher.Get())
                {
                    Console.WriteLine("Device: " + obj["Name"]);
                }
            }
            catch (Exception)
            {
                Error.SomethingWrong("devlist");
            }
        }
    }
}
