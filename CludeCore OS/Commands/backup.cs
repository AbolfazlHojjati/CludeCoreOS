using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void backup_save(string name)
        {
            History.Add("backup");
            Security.CS_Engine_Backup(name.Trim());
        }
        public static void backup_restore(string name)
        {
            History.Add("backup");
            Security.CS_Engine_RestoreBackup(name.Trim(), Default_Address + @"Backup\");
        }
    }
}
