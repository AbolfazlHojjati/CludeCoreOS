using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void dns()
        {
            History.Add("dns");
            string text = "";
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (ni.NetworkInterfaceType != NetworkInterfaceType.Ethernet && ni.NetworkInterfaceType != NetworkInterfaceType.Wireless80211)
                    continue;
                var ipProps = ni.GetIPProperties();
                var dnsAddresses = ipProps.DnsAddresses;
                if (dnsAddresses.Count > 0)
                {
                    Console.WriteLine("Adapter: " + ni.Name);
                    text += "Adapter: " + ni.Name + Environment.NewLine;
                    foreach (IPAddress dns in dnsAddresses)
                    {
                        if (dns.AddressFamily == AddressFamily.InterNetwork || (dns.AddressFamily == AddressFamily.InterNetworkV6 && !dns.IsIPv6LinkLocal))
                        {
                            Console.WriteLine("DNS: " + dns);
                            text += "DNS: " + dns + Environment.NewLine;
                        }
                    }
                    Console.WriteLine();
                }
            }
            Result = text;
        }
    }
}
