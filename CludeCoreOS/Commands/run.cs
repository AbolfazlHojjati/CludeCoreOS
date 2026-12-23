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
                if (appname.Trim() == "new")
                {
                    try
                    {
                        Process.Start(Assembly.GetExecutingAssembly().Location);
                    }
                    catch (Exception)
                    {
                        Error.SomethingWrong("run");
                    }                   
                }
                else
                {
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
}
