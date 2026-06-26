using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void renamedir(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("renamedir");
                input = input.Trim();
                string[] arg = input.Split(' ');
                if (arg.Length == 2)
                {
                    string oldname = arg[0];
                    string newname = arg[1];
                    if (Directory.Exists(Address + oldname + @"\"))
                    {
                        if (Directory.Exists(Address + newname + @"\"))
                        {
                            Error.FolderWithSameName();
                        }
                        else
                        {
                            if (File.Exists(Address + newname))
                            {
                                Error.FileWithSameName();
                            }
                            else
                            {
                                if (Security.CS_IsSpecialResources(Address + oldname.Trim() + @"\") == false)
                                {
                                    try
                                    {
                                        newname = Address + newname.Trim() + @"\";
                                        oldname = Address + oldname.Trim() + @"\";
                                        Directory.Move(oldname, newname);
                                        Result = arg[0] + " " + arg[1];
                                    }
                                    catch (Exception)
                                    {
                                        Error.SomethingWrong("renamedir");
                                    }
                                }
                                else
                                {
                                    Error.CSCantRenameThisDirectory();
                                }
                            }
                        }
                    }
                    else
                    {
                        Error.DirectoryNotFound(oldname.Trim());
                    }
                }
                else
                {
                    Error.BadUsage("renamedir");
                }
            }
        }
    }
}
