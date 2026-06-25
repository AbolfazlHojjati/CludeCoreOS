using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void whoami()
        {
            History.Add("whoami");
            Console.WriteLine(Environment.UserName);
            Result = Environment.UserName;
        }
    }
}
