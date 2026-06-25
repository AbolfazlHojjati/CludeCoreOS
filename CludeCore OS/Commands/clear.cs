using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void clear()
        {
            History.Add("clear");
            Console.ResetColor();
            Console.Clear();
            Console.WriteLine();
        }
    }
}
