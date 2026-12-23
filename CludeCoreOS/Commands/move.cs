using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void move(string file)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("move");
                file = file.Trim();
                if (File.Exists(Address + file))
                {
                    if (Security.CS_IsSpecialResources(Address + file) == false)
                    {
                        Paste = Address + file;
                    }
                    else
                    {
                        Error.CSCantMoveThisFile();
                    }
                }
                else
                {
                    if (Directory.Exists(Address + file + @"\"))
                    {
                        if (Security.CS_IsSpecialResources(Address + file + @"\") == false)
                        {
                            Paste = Address + file + @"\";
                        }
                        else
                        {
                            Error.CSCantMoveThisDirectory();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(file);
                    }
                }
            }
        }
        public static void paste()
        {
            History.Add("paste");
            if (Directory.Exists(Address))
            {
                if (Paste == "") { }
                else
                {
                    if (File.Exists(Paste))
                    {
                        FileInfo info = new FileInfo(Paste);
                        if (File.Exists(Address + info.Name))
                        {
                            Error.FileWithSameName();
                        }
                        else
                        {
                            File.Move(Paste, Address + info.Name);
                            Paste = "";
                        }
                    }
                    else
                    {
                        if (Directory.Exists(Paste))
                        {
                            DirectoryInfo info = new DirectoryInfo(Paste);
                            if (Directory.Exists(Address + info.Name))
                            {
                                Error.FolderWithSameName();
                            }
                            else
                            {
                                try
                                {
                                    Directory.Move(Paste, Address + info.Name);
                                    Paste = "";
                                }
                                catch (IOException)
                                {
                                    Error.CantMoveFolderInSameFolder();
                                }
                                catch (OutOfMemoryException)
                                {
                                    Error.FileIsSoBig();
                                }
                                catch (OverflowException)
                                {
                                    Error.FileIsSoBig();
                                }
                            }
                        }
                        else
                        {
                            Error.ResourceDeleted();
                            Paste = "";
                        }
                    }
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }











    }
}
