using System;
using System.Net;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void nslookup(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("nslookup");
                input = input.Trim();
                IPAddress ip;
                if (IPAddress.TryParse(input, out ip))
                {
                    try
                    {
                        IPHostEntry entry = Dns.GetHostEntry(ip);
                        Console.WriteLine($"HostName: {entry.HostName}");
                        Result = entry.HostName;
                    }
                    catch
                    {
                        Console.WriteLine("HostName Not Found For This IP.");
                    }
                }
                else
                {
                    try
                    {
                        IPAddress[] addresses = Dns.GetHostAddresses(input);
                        EmptyResultPipe();
                        foreach (var address in addresses)
                        {
                            Console.WriteLine($"IP: " + address);
                            Result += address + "\n";
                        }
                    }
                    catch
                    {
                        Console.WriteLine("IP Not Found For This HostName.");
                    }
                }
            }
        }
    }
}
