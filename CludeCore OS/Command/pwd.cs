using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void pwd()
        {
            History.Add("pwd");
            Console.WriteLine(Address);
            Result = Address;
        }
    }
}
