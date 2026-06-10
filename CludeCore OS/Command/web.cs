using System;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void web(string link)
        {
            History.Add("web");
            link = link.Trim();
            Process.Start("chrome.exe", link);
            Result = link;
        }
    }
}
