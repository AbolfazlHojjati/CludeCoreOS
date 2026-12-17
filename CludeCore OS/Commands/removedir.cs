using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void removedir(string input)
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
                                    Directory.Delete(Address + arg[i].Trim());
                                    Result = input.Trim();
                                }
                                else
                                {
                                    Error.CSCantRemoveThisDirectory();
                                }
                            }
                            catch (Exception)
                            {
                                Error.DirectoryIsNotEmpty(arg[i].Trim());
                            }
                        }
                        else
                        {
                            if (File.Exists(Address + arg[i].Trim()) == true)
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
        public static void removedir_all(string input)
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
                            if (Security.CS_IsSpecialResources(Address + arg[i].Trim() + @"\") == false)
                            {
                                Kernel.SafeDeleteDirectory(Address + arg[i]);
                            }
                            else
                            {
                                Error.CSCantRemoveThisDirectory();
                            }
                        }
                        else
                        {
                            if (File.Exists(Address + arg[i].Trim()) == true)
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
