using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void uptime()
        {
            History.Add("uptime");
            try
            {
                int sec, h, m, s;
                sec = Environment.TickCount / 1000;
                if (sec < 3600)
                {
                    h = 0;
                    m = sec / 60;
                    s = sec % 60;
                }
                else
                {
                    h = sec / 3600;
                    m = (sec % 3600) / 60;
                    s = (sec % 3600) % 60;
                }
                Console.WriteLine("{0}:{1}:{2}", h, m, s);
                Result = h + ":" + m + ":" + s;
            }
            catch (Exception)
            {
                Error.SomethingWrong("uptime");
            }
        }
    }
}
