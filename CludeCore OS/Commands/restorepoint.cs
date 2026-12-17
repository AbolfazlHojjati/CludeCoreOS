using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void restorepoint(string input)
        {
            History.Add("restorepoint");
            string[] args = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 3)
            {
                if (args[0].Trim().ToLower() == "save")
                {
                    string backup = "";
                    switch (args[1].Trim().ToLower())
                    {
                        case "on":
                        case "1":
                        case "true":
                        case "t":
                        case "y":
                        case "yes":
                            backup = "y";
                            break;
                        case "off":
                        case "0":
                        case "false":
                        case "f":
                        case "n":
                        case "no":
                            backup = "n";
                            break;
                        case "":
                        default:
                            Error.PleaseEnterOption();
                            break;
                    }
                    if (backup == "y" || backup == "n")
                    {
                        Security.CS_API_SaveRestorePoint(args[2], backup);
                    }
                }
                else
                {
                    Error.PleaseEnterOption();
                }
            }
            else if (args.Length == 2)
            {
                if (args[0].Trim().ToLower() == "load")
                {
                    Security.CS_API_LoadRestorePoint(args[1].Trim());
                }
                else
                {
                    Error.PleaseEnterOption();
                }
            }
            else
            {
                Error.BadUsage("restorepoint");
            }
        }

        public static void restorepoint()
        {
            History.Add("restorepoint");
            Console.WriteLine("Clude Security v" + Kernel.ver_cs);
            Console.WriteLine();
            Console.WriteLine("[1]: Save Restore Point");
            Console.WriteLine("[2]: Load Restore Point");
            Console.WriteLine("[Q]: Exit");
            Console.WriteLine();
            Console.Write("Enter: ");
            string select = Console.ReadLine().Trim().ToLower();
            switch (select)
            {
                case "1":
                    Security.CS_Cmd_SaveRestorePoint();
                    break;
                case "2":
                    Security.CS_Cmd_LoadRestorePoint();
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
