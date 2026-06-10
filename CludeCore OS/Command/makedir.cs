using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void makedir(string input)
        {
            History.Add("makedir");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (arg[i].Trim() != "")
                {
                    if (Directory.Exists(Address + arg[i].Trim() + @"\"))
                    {
                        Error.FolderWithSameName();
                    }
                    else
                    {
                        try
                        {
                            Directory.CreateDirectory(Address + arg[i].Trim() + @"\");
                            Result = input.Trim();
                        }
                        catch (Exception)
                        {
                            Error.CantCreateFolder();
                        }
                    }
                }
            }
        }
    }
}
