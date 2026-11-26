using System;
using System.Net;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void wssv(string link)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("wssv");
                link = link.Trim();
                try
                {
                    WebClient client = new WebClient();
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    Console.WriteLine(client.DownloadString(link));
                    Result = client.DownloadString(link);
                }
                catch (Exception)
                {
                    Error.SomethingWrong("wssv");
                }
            }
        }
    }
}
