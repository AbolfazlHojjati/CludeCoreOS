using System;
using System.Diagnostics;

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
                if (appname.Trim() == "new")
                {
                    Process.Start("cludecoreos.exe");
                }
                else
                {
                    try
                    {
                        Process.Start(appname);
                        Result = appname;
                    }
                    catch (Exception)
                    {
                        Error.CantFindApp(appname);
                    }
                }
            }
        }
    }
}
