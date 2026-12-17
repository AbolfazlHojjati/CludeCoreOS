using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void ishere(string input)
        {
            History.Add("ishere");
            string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < arg.Length; i++)
            {
                if (File.Exists(Address + arg[i].ToLower()))
                {
                    Console.WriteLine("File '{0}' Is Here.", arg[i]);
                    Result = "true";
                }
                else
                {
                    if (arg[i].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[i].ToLower() + @"\"))
                        {
                            Console.WriteLine("Directory '{0}' Is Here.", arg[i]);
                            Result = true.ToString();
                        }
                        else
                        {
                            Console.WriteLine("Directory '{0}' Not Found.", arg[i]);
                            Result = "false";
                        }
                    }
                }
            }
        }
    }
}
