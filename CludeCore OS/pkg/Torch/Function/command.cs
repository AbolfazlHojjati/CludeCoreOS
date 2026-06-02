using System;
using System.Linq;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void command(string input)
        {
            input = Replace_Variable_With_Value(input);
            string[] not_run_commands =
            {
                "snap",
                "cboot",
                "cs",
                "brix",
                "reg",
                "registry",
                "notepad",
                "pipe",
                "kill",
                "reboot",
                "torch",
                ";",
                "exit"
            };
            bool found = not_run_commands.Any(cmd => input.Trim().ToLower().StartsWith(cmd));
            if (found)
            {
                Error.Show(Error.Message.CommandNotSupported);
            }
            else
            {
                CludeCoreOS.Shell.Break(input);
            }        
        }
    }
}
