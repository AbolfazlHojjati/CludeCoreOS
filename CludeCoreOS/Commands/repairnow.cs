using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void repairnow()
        {
            History.Add("repairnow");
            Security.RealTime_Scan_Repair();
            if (Directory.Exists(Default_Address + @"Backup\")) { }
            else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
        }
    }
}
