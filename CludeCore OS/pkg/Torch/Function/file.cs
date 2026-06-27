using System;
using System.IO;

using CludeCoreOS;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void file_make(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string filename =  Kernel.Address + Replace_Variable_With_Value(value).Trim();

                if (File.Exists(filename))
                {
                    Error.Show(Error.Message.FileAlreadyExist);
                }
                else
                {
                    try
                    {
                        File.WriteAllText(filename, "");
                    }
                    catch (IOException)
                    {
                        Error.Show(Error.Message.AddressNotFound);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Error.Show(Error.Message.ThereIsFolderWithSameName);
                    }
                    catch (NotSupportedException)
                    {
                        Error.Show(Error.Message.NamingProblem);
                    }
                    catch (ArgumentException)
                    {
                        Error.Show(Error.Message.NamingProblem);
                    }
                }
            }
        }
        public static void file_remove(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg);  }
            else
            {
                string filename = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(filename))
                {
                    if (CludeCoreOS.Security.CS_IsSpecialResources(filename) == false)
                    {
                        File.Delete(filename);
                    }
                    else
                    {
                        Error.Show(Error.Message.CSCantRemoveFile);
                    }
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                }
            }
        }
        public static void file_copy(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string old_address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(old_address) && !old_address.EndsWith(@"\"))
                {
                    FileInfo info = new FileInfo(old_address);
                    string address = info.DirectoryName + @"\";
                    string name = info.Name;
                    string[] files = Directory.GetFiles(address);
                    string[] folders = Directory.GetDirectories(address);
                    int length = folders.Length + files.Length;
                    int num = 0;
                    for (int i = 1; i < length+1; i++)
                    {
                        if (File.Exists(address + "(" + i + ")" + name)) { }
                        else
                        {
                            num = i;
                            i = length;
                            break;
                        }
                    }
                    try
                    {
                        File.Copy(old_address, address + "(" + num + ")" + name);
                    }
                    catch (IOException)
                    {
                        Error.Show(Error.Message.ThereIsFileWithSameName);
                    }
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                }
            }
        }
        public static void file_move(string value)
        {
            if (Is_Value_Empty(value)) {  Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string old_address = Kernel.Address + Replace_Variable_With_Value(parts[0]).Trim();
                    string new_address = Replace_Variable_With_Value(parts[1]).Trim();
                    if (old_address != "" && new_address != "")
                    {
                        if (File.Exists(old_address))
                        {
                            if (!File.Exists(new_address))
                            {
                                if (!Directory.Exists(new_address))
                                {
                                    if (Path.IsPathRooted(new_address))
                                    {
                                        if (CludeCoreOS.Security.CS_IsSpecialResources(old_address) == false)
                                        {
                                            File.Move(old_address, new_address);
                                        }
                                        else
                                        {
                                            Error.Show(Error.Message.CSCantMoveFile);
                                        }                                      
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.AddressNotFound);
                                    }
                                }
                                else
                                {
                                    Error.Show(Error.Message.ThereIsFolderWithSameName);
                                }

                            }
                            else
                            {
                                Error.Show(Error.Message.ThereIsFileWithSameName);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.FileNotFound);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                }
            }
        }
        public static string file_exist(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
            else
            {
                if (File.Exists(Kernel.Address + Replace_Variable_With_Value(value).Trim()))
                {
                    return "true";
                }
                else
                {
                    return "false";
                }
            }
        }
        public static string file_info_size(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "0"; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Length.ToString();
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return "0";
                }
            }
        }
        public static string file_info_creationtime(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "0"; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.CreationTime.ToString();
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return "0";
                }
            }
        }
        public static string file_info_foldername(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.DirectoryName;
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return value;
                }
            }
        }

        public static string file_info_extension(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "."; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Extension;
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return ".";
                }
            }
        }
        public static string file_info_name(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Name;
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return value;
                }
            }
        }
        public static string file_read(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    return File.ReadAllText(address);
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                    return value;
                }
            }
        }
        public static string file_read_byline(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    try
                    {
                        double line = Convert.ToDouble(Replace_Variable_With_Value(parts[0]));
                        string address = Kernel.Address + Replace_Variable_With_Value(parts[1]).Trim();
                        if (line.ToString().Trim() != "" && address != "")
                        {
                            if (File.Exists(address))
                            {
                                string[] texts = File.ReadAllText(address).Split('\n');
                                if ((int)line >= 1 && (int)line <= texts.Length)
                                {
                                    return texts[(int)line - 1];
                                }
                                else
                                {
                                    Error.Show(Error.Message.NumberLimit);
                                    return "?";
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.FileNotFound);
                                return "?";
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.ValueIsEmpty);
                            return "?";
                        }
                    }
                    catch(FormatException)
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return "?";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }

        public static void file_addtext(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string[] arg = value.Trim().Split(',');
                if (arg.Length == 2)
                {
                    string address = Kernel.Address + Replace_Variable_With_Value(arg[0].Trim());
                    arg[1] = Replace_Variable_With_Value(arg[1].Trim());
                    if (!Is_Value_Empty(address) && !Is_Value_Empty(arg[1]))
                    {
                        if (File.Exists(address))
                        {
                            File.AppendAllText(address, arg[1]);
                        }
                        else
                        {
                            Error.Show(Error.Message.FileNotFound);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                }
            }
        }
        public static void file_writetext(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string[] arg = value.Trim().Split(',');
                if (arg.Length == 2)
                {
                    string address = Kernel.Address + Replace_Variable_With_Value(arg[0].Trim());
                    arg[1] = Replace_Variable_With_Value(arg[1].Trim());
                    if (!Is_Value_Empty(address) && !Is_Value_Empty(arg[1]))
                    {
                        if (File.Exists(address))
                        {
                            File.WriteAllText(address, arg[1]);
                        }
                        else
                        {
                            Error.Show(Error.Message.FileNotFound);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                }
            }
        }

        public static void file_cleartext(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                value = Kernel.Address + Replace_Variable_With_Value(value.Trim());
                if (!Is_Value_Empty(value))
                {
                    if (File.Exists(value))
                    {
                        File.WriteAllText(value, "");
                    }
                    else
                    {
                        Error.Show(Error.Message.FileNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.ValueIsEmpty);
                }
            }
        }




    }
}
