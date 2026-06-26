using System;
using System.Net.NetworkInformation;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void ping(string host)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("ping");
                host = host.Trim();
                Ping ping = new Ping();
                try
                {
                    PingReply replay = ping.Send(host);
                    if (replay.Status == IPStatus.Success)
                    {
                        Console.WriteLine("Ping To '{0}' Success.", host);
                        Console.WriteLine("IP Address: " + replay.Address);
                        Console.WriteLine("Time: " + replay.RoundtripTime + " ms");
                        Result = host + Environment.NewLine + replay.Address + Environment.NewLine + replay.RoundtripTime + " ms";
                    }
                    else
                    {
                        Console.WriteLine("Ping To '{0}' Not Success.", host);
                    }
                }
                catch (Exception)
                {
                    Error.PingError(host);
                }
            }
        }
    }
}
