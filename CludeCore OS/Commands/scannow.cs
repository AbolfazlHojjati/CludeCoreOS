using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void scannow()
        {
            History.Add("scannow");
            Security.CS_ShowScriptSecurity();
        }
    }
}
