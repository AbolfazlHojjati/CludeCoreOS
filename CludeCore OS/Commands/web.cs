using System;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void web(string link)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("web");
                Process.Start("chrome.exe", link.Trim());
                Result = link.Trim();
            }
        }
    }
}
