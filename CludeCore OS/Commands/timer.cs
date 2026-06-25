using System;
using System.Threading;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void timer(string time)
        {
            History.Add("timer");
            time = time.Trim();
            try
            {
                double second = Convert.ToDouble(time);
                for (int i = 1; i <= (int)second; i++)
                {
                    string timer = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                    Console.WriteLine(timer);
                    Thread.Sleep(1000);
                }
                Console.WriteLine("Done.");
                Result = ((int)second).ToString();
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
