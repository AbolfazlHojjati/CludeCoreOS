using System.Linq;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {

        public static void shell(string input, string program_name)
        {
            if (program_name != "shell")
            {
                if (Required_ExecuteShell == null)
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                }
                else
                {
                    input = Replace_Variable_With_Value(input);
                    string[] Parts = input.TrimStart().Split('&');
                    uint check = 0;
                    for (int i = 0; i < Parts.Length; i++)
                    {
                        Parts[i] = Parts[i].Trim();
                        if (Core.Optional_GetShellRules().Any(cmd => Parts[i].Trim().ToLower().StartsWith(cmd.Trim().ToLower())))
                        {
                            check++;
                        }
                    }
                    if (check != 0)
                    {
                        Error.Show(Error.Message.CommandExecutionBlocked);
                    }
                    else
                    {
                        Core.Required_ExecuteShell(input);
                    }
                }
            }
            else
            {
                Error.Show(Error.Message.Syntax);
            }
        }
    }
}
