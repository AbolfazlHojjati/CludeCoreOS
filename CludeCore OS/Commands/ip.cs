using System;
using System.Net;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void ip()
        {
            History.Add("ip");
            string text = "";
            var hostname = Dns.GetHostName();
            var ip = Dns.GetHostEntry(hostname);
            Console.WriteLine(hostname);
            text += hostname + Environment.NewLine;
            foreach (var address in ip.AddressList)
            {
                Console.WriteLine(address.ToString());
                text += address.ToString() + Environment.NewLine;
            }
            Result = text;
        }
    }
}
