using System;
using System.Net;
using System.Net.Sockets;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void ip()
        {
            History.Add("ip");
            try
            {
                string text = "";
                var hostname = Dns.GetHostName();
                var ip = Dns.GetHostEntry(hostname);
                Console.WriteLine(hostname);
                text += hostname + "\n";
                foreach (var address in ip.AddressList)
                {
                    Console.WriteLine(address.ToString());
                    text += address.ToString() + "\n";
                }
                Result = text;
            }
            catch(SocketException)
            {
                Error.SomethingWrong("ip");
            }
        }
    }
}
