using System;
using System.IO;

namespace Break_Language
{
    public class BreakCommands : Code
    {
        public static void command_use()
        {
            SetUp.banner("use", 1);
            Console.Write("Enter Break File Name: ");
            string input = Console.ReadLine().Trim();
            switch (input)
            {               
                default:
                    if (input != "")
                    {
                        if (File.Exists(CludeCoreOS.Kernel.Address + input))
                        {
                            command_code[count] = "command.break.load";
                            command_arg[count] = input;
                        }
                        else
                        {
                            CludeCoreOS.Error.FileNotFound(input);
                        }
                    }
                    else
                    {
                        Error.type_something();
                    }
                    break;
            }

        }

        public static void command_cludecore(string command)
        {
            SetUp.banner("cludecore", 1);
            command_code[count] = "command." + command;
            Console.Write("Enter Input: ");
            string input = Console.ReadLine();
            switch (input.Trim())
            {                
                case "$$pi":
                    command_arg[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;              
                default:
                    command_arg[count] = input;
                    break;
            }
        }


















    }
}
