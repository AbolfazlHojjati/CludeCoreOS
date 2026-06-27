using System;
using System.IO;

using CludeCoreOS;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void folder_make(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                try
                {
                    string foldername = Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\";
                    if (Directory.Exists(foldername))
                    {
                        Error.Show(Error.Message.FolderAlreadyExist);
                    }
                    else
                    {
                        Directory.CreateDirectory(foldername);
                    }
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
        public static void folder_remove(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string address = Kernel.Address + Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    string key = Replace_Variable_With_Value(parts[1]).Trim();
                    if (Directory.Exists(address))
                    {
                        if (key == "true")
                        {
                            if (CludeCoreOS.Security.CS_IsSpecialResources(address) == false)
                            {
                                Directory.Delete(address, true);
                            }
                            else
                            {
                                Error.Show(Error.Message.CSCantRemoveFolder);
                            }                            
                        }
                        else if (key == "false")
                        {
                            try
                            {
                                if (CludeCoreOS.Security.CS_IsSpecialResources(address) == false)
                                {
                                    Directory.Delete(address);
                                }
                                else
                                {
                                    Error.Show(Error.Message.CSCantRemoveFolder);
                                }
                            }
                            catch (Exception)
                            {
                                Error.Show(Error.Message.FolderIsNotEmpty);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.EnterBool);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.FolderNotFound);
                    }
                }
                else if (parts.Length == 1)
                {
                    string address = Kernel.Address + Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    if (Directory.Exists(address))
                    {
                        try
                        {
                            if (CludeCoreOS.Security.CS_IsSpecialResources(address) == false)
                            {
                                Directory.Delete(address);
                            }
                            else
                            {
                                Error.Show(Error.Message.CSCantRemoveFolder);
                            }
                        }
                        catch (Exception)
                        {
                            Error.Show(Error.Message.FolderIsNotEmpty);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.FolderNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                }
            }
        }

        public static void folder_move(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string old_address = Kernel.Address + Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    string new_address = Replace_Variable_With_Value(parts[1]).Trim() + @"\";
                    if (old_address != "" && new_address != "")
                    {
                        try
                        {
                            if (Directory.Exists(old_address))
                            {
                                if (!Directory.Exists(new_address))
                                {
                                    if (!File.Exists(new_address))
                                    {
                                        if (Path.IsPathRooted(new_address))
                                        {
                                            if (CludeCoreOS.Security.CS_IsSpecialResources(old_address) == false)
                                            {
                                                Directory.Move(old_address, new_address);
                                            }
                                            else
                                            {
                                                Error.Show(Error.Message.CSCantMoveFolder);
                                            }
                                        }
                                        else
                                        {
                                            Error.Show(Error.Message.AddressNotFound);
                                        }
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.ThereIsFileWithSameName);
                                    }
                                }
                                else
                                {
                                    Error.Show(Error.Message.ThereIsFolderWithSameName);
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.FolderNotFound);
                            }
                        }
                        catch(IOException)
                        {
                            Error.Show(Error.Message.ThereIsFileWithSameName);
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
        public static string folder_exist(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
            else
            {
                if (Directory.Exists(Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\"))
                {
                    return "true";
                }
                else
                {
                    return "false";
                }
            }
        }
        public static string folder_info_creationtime(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "0"; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.CreationTime.ToString();
                }
                else
                {
                    Error.Show(Error.Message.FolderNotFound);
                    return "0";
                }
            }
        }
        public static string folder_info_name(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Name;
                }
                else
                {
                    Error.Show(Error.Message.FolderNotFound);
                    return value;
                }
            }
        }
        public static string folder_info_parentname(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Parent.ToString();
                }
                else
                {
                    Error.Show(Error.Message.FolderNotFound);
                    return value;
                }
            }
        }
        public static string folder_info_drivename(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string address = Kernel.Address + Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Root.ToString();
                }
                else
                {
                    Error.Show(Error.Message.FolderNotFound);
                    return value;
                }
            }
        }
   



    }
}
