using System;
using System.Threading;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void sleep(string time)
        {
            History.Add("sleep");
            time = time.Trim();
            try
            {
                double second = Convert.ToDouble(time);
                if (second > 0)
                {
                    Thread.Sleep(Convert.ToInt32(second) * 1000);
                    Result = time;
                }
                else
                {
                    Error.NumberNotLimited();
                }
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
    }
}
