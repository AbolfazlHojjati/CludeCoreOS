using System;
using System.Net;
using System.Net.Http;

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
                    Console.WriteLine(client.GetStringAsync(link).GetAwaiter().GetResult());
                    Result = client.GetStringAsync(link).GetAwaiter().GetResult();
                }
                catch (Exception)
                {
                    Error.SomethingWrong("wssv");
                }
            }
        }      
    }
}
