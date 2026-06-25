using System;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void web(string link)
        {
            History.Add("web");
            Process.Start("chrome.exe", link.Trim());
            Result = link.Trim();
        }
    }
}
