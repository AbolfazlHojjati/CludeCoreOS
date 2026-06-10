using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void hello()
        {
            History.Add("hello");
            Console.WriteLine("Hello World!");
            Result = "Hello World!";
        }
    }
}
