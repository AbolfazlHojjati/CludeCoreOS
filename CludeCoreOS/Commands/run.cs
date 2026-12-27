using System;
using System.Diagnostics;
using System.Reflection;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void run(string appname)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("run");
                appname = appname.Trim();
                try
                {
                    Process.Start(appname);
                }
                catch (Exception)
                {
                    Error.CantFindApp(appname);
                }
            }
        }
    }
}
