using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void rename(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("rename");
                input = input.Trim();
                string[] arg = input.Split(' ');
                if (arg.Length == 2)
                {
                    string oldname = arg[0];
                    string newname = arg[1];
                    if (File.Exists(Address + oldname))
                    {
                        if (File.Exists(Address + newname))
                        {
                            Error.FileWithSameName();
                        }
                        else
                        {
                            if (Directory.Exists(Address + newname + @"\"))
                            {
                                Error.FolderWithSameName();
                            }
                            else
                            {
                                if (Security.CS_IsSpecialResources(Address + oldname.Trim()) == false)
                                {
                                    newname = Address + newname.Trim();
                                    oldname = Address + oldname.Trim();
                                    File.Move(oldname, newname);
                                    Result = arg[0] + " " + arg[1];
                                }
                                else
                                {
                                    Error.CSCantRenameThisFile();
                                }
                            }
                        }
                    }
                    else
                    {
                        Error.FileNotFound(oldname.Trim());
                    }
                }
                else
                {
                    Error.BadUsage("rename");
                }
            }
        }
    }
}
