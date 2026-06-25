using System;
using System.Diagnostics;


namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void kill(string pid)
        {
            History.Add("kill");
            try
            {
                double id = Convert.ToDouble(pid.Trim());
                Process proc = Process.GetProcessById((int)id);
                proc.Kill();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (ArgumentException)
            {
                Error.ProcessNotFound(pid);
            }
        }
    }
}
