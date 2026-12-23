using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void remove(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("remove");
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < arg.Length; i++)
                {
                    string path = Address + arg[i].Trim();
                    if (File.Exists(path))
                    {
                        if (Security.CS_IsSpecialResources(path) == false)
                        {
                            try
                            {
                                File.Delete(path);
                            }
                            catch(UnauthorizedAccessException)
                            {
                                Error.CantRemoveReadOnlyFile();
                            }
                        }
                        else
                        {
                            Error.CSCantRemoveThisFile();
                        }
                    }
                    else
                    {
                        if (arg[i].Trim() != "")
                        {
                            if (Directory.Exists(Address + arg[i].Trim() + @"\") == true)
                            {
                                Error.CantRemoveDirectory();
                            }
                            else
                            {
                                Error.FileNotFound(arg[i].Trim());
                            }
                        }
                    }
                }
            }
        }
    }
}
