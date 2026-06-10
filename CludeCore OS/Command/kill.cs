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
                int id = Convert.ToInt32(pid.Trim());
                Process proc = Process.GetProcessById(id);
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
