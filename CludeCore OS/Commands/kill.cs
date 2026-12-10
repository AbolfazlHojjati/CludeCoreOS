using System;
using System.ComponentModel;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void kill(string pid)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("kill");
                try
                {
                    double id = Convert.ToDouble(pid.Trim());
                    Process proc = Process.GetProcessById((int)id);
                    string name = proc.ProcessName.ToLowerInvariant();
                    string[] protectedProcesses =
                    {
                        "system",
                        "smss",
                        "csrss",
                        "wininit",
                        "winlogon",
                        "services",
                        "lsass",
                        "registry",
                        "svchost",
                        "fontdrvhost",
                        "dwm",
                        "explorer",
                        "sihost",
                        "ctfmon",
                        "taskhostw",
                        "securityhealthservice",
                        "securityhealthsystray",
                        "msmpeng",
                        "nissrv",
                        "smartscreen",
                        "runtimebroker",
                        "shellexperiencehost",
                        "startmenuexperiencehost",
                        "searchhost",
                        "searchindexer",
                        "logonui",
                        "userinit"
                    };

                    if (Array.IndexOf(protectedProcesses, name) >= 0)
                    {
                        Error.CantKillThisProcess();
                    }
                    else
                    {
                        proc.Kill();
                    }
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (ArgumentException)
                {
                    Error.ProcessNotFound(pid);
                }
                catch(Win32Exception)
                {
                    Error.SomethingWrong("kill");
                }
                catch(InvalidOperationException)
                {
                    Error.SomethingWrong("kill");
                }
            }
        }
    }
}
