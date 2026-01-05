using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void command(string input)
        {
            //input = Replace_Variable_With_Value(input);
            //sbyte check = 0;            
            //if (input.Trim().ToLower().Equals("snap")) { check++; }
            //else if (input.Trim().ToLower().Equals("cboot")) { check++; }
            //else if (input.Trim().ToLower().Equals("cs")) { check++; }
            //else if (input.Trim().ToLower().Equals("brix")) { check++; }
            //else if (input.Trim().ToLower().Equals("registry")) { check++; }
            //else if (input.Trim().ToLower().Equals("reg")) { check++; }
            //else if (input.Trim().ToLower().Equals("registry.default")) { check++; }
            //else if (input.Trim().ToLower().Equals("reg.default")) { check++; }
            //else if (input.Trim().ToLower().Equals("notepad")) { check++; }
            //else if (input.Trim().ToLower().Equals("prompt")) { check++; }
            //else if (input.Trim().ToLower().Equals("beep")) { check++; }
            //else if (input.Trim().ToLower().Equals("reboot")) { check++; }
            //else if (input.Trim().ToLower().StartsWith("registry ")) { check++; }
            //else if (input.Trim().ToLower().StartsWith("reg ")) { check++; }
            //else if (input.Trim().ToLower().StartsWith("snap ")) { check++; }
            //else if (input.Trim().ToLower().StartsWith("notepad ")) { check++; }           
            //else if (input.Trim().ToLower().StartsWith("brix ")) { check++; }       
            //else if (input.Trim().ToLower().StartsWith("pipe ")) { check++; }

            //if (check == 0)
            //{
            //    CludeCoreOS.Shell.Break(input);
            //}
            //else
            //{
            //    Console.WriteLine("error command not support");
            //}


            Error.Show(Error.Message.FeatureNotAvailable);
        }
    }
}
