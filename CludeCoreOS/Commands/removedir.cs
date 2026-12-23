using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public enum removedirMode
        {
            normal,
            all
        };
        public static void removedir(string input, removedirMode mode)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("removedir");
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < arg.Length; i++)
                {
                    if (arg[i].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[i].Trim() + @"\"))
                        {
                            try
                            {
                                if (Security.CS_IsSpecialResources(Address + arg[i].Trim() + @"\") == false)
                                {
                                    switch (mode)
                                    {
                                        case removedirMode.normal:
                                            Directory.Delete(Address + arg[i].Trim());
                                            break;
                                        case removedirMode.all:
                                            Kernel.SafeDeleteDirectory(Address + arg[i]);
                                            break;
                                    }
                                }
                                else
                                {
                                    Error.CSCantRemoveThisDirectory();
                                }
                            }
                            catch (IOException)
                            {
                                Error.DirectoryIsNotEmpty(arg[i].Trim());
                            }
                        }
                        else
                        {
                            if (File.Exists(Address + arg[i].Trim()))
                            {
                                Error.CantRemoveFile();
                            }
                            else
                            {
                                Error.DirectoryNotFound(arg[i].Trim());
                            }
                        }
                    }
                }
            }
        }
        
        
    }
}
