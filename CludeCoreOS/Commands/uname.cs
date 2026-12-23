using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void uname()
        {
            History.Add("uname");
            Console.WriteLine(Environment.OSVersion.Platform);
            Result = Environment.OSVersion.Platform.ToString();
        }
    }
}
