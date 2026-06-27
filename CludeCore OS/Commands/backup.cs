using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void backup(string name)
        {
           Security.CS_Engine_Backup(name.Trim());
        }
        public static void restore_backup(string name)
        {
            Security.CS_Engine_RestoreBackup(name.Trim(), Address);
        }
    }
}
