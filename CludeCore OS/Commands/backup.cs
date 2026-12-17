using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void backup_save(string name)
        {
            History.Add("backup");
            Security.CS_API_Backup(name.Trim());
        }
        public static void backup_restore(string name)
        {
            History.Add("backup");
            Security.CS_API_RestoreBackup(name.Trim(), Default_Address + @"Backup\");
        }

        public static void backup()
        {
            History.Add("backup");
            Console.WriteLine("Clude Security v" + Kernel.ver_cs);
            Console.WriteLine();
            Console.WriteLine("[1]: Backup");
            Console.WriteLine("[2]: Restore Backup");
            Console.WriteLine("[Q]: Exit");
            Console.WriteLine();
            Console.Write("Enter: ");
            string select = Console.ReadLine().Trim().ToLower();
            switch (select)
            {
                case "1":
                    Security.CS_Cmd_Backup();
                    break;
                case "2":
                    Security.CS_Cmd_RestoreBackup();
                    break;
                case "q":
                case "!":
                case "exit":
                    Console.WriteLine();
                    break;
                case "":
                default:
                    Error.PleaseSelectOption();
                    break;
            }
        }
    }
}
