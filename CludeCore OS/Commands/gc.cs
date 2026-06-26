using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void gc()
        {
            History.Add("gc");
            Kernel.RunGC();
        }
    }
}
