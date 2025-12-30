using System;
using System.IO;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void folder_make(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string foldername = Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(foldername))
                {
                    Console.WriteLine("error folder already exist");
                }
                else
                {
                    Directory.CreateDirectory(foldername);
                }
            }
        }
        public static void folder_remove(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string address = Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    string key = Replace_Variable_With_Value(parts[1]).Trim();
                    if (Directory.Exists(address))
                    {
                        if (key == "true")
                        {
                            Directory.Delete(address, true);
                        }
                        else if (key == "false")
                        {
                            try
                            {
                                Directory.Delete(address);
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("error folder is not empty");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error unvalid key");
                        }
                    }
                    else
                    {
                        Console.WriteLine("error folder not found");
                    }
                }
                else if (parts.Length == 1)
                {
                    string address = Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    if (Directory.Exists(address))
                    {
                        try
                        {
                            Directory.Delete(address);
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("error folder is not empty");
                        }
                    }
                    else
                    {
                        Console.WriteLine("error folder not found");
                    }
                }
                else
                {
                    Console.WriteLine("error 2 var need");
                }
            }
        }

        public static void folder_move(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string old_address = Replace_Variable_With_Value(parts[0]).Trim() + @"\";
                    string new_address = Replace_Variable_With_Value(parts[1]).Trim() + @"\";
                    if (old_address != "" && new_address != "")
                    {
                        if (Directory.Exists(old_address))
                        {
                            if (!Directory.Exists(new_address))
                            {
                                if (!File.Exists(new_address))
                                {
                                    if (Path.IsPathRooted(new_address))
                                    {
                                        Directory.Move(old_address, new_address);
                                    }
                                    else
                                    {
                                        Console.WriteLine("error address not found");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("error there is file with same name");
                                }

                            }
                            else
                            {
                                Console.WriteLine("error there is folder with same name");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error folder not found");
                        }
                    }
                    else
                    {
                        Console.WriteLine("error");
                    }
                }
                else
                {
                    Console.WriteLine("error 2 var need");
                }
            }
        }
        public static string folder_exist(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "false"; }
            else
            {
                if (Directory.Exists(Replace_Variable_With_Value(value).Trim() + @"\"))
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
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "0"; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.CreationTime.ToString();
                }
                else
                {
                    Console.WriteLine("error folder not found");
                    return "0";
                }
            }
        }
        public static string folder_info_name(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Name.ToString();
                }
                else
                {
                    Console.WriteLine("error folder not found");
                    return value;
                }
            }
        }
        public static string folder_info_parentname(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Parent.ToString();
                }
                else
                {
                    Console.WriteLine("error folder not found");
                    return value;
                }
            }
        }
        public static string folder_info_drivename(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim() + @"\";
                if (Directory.Exists(address))
                {
                    DirectoryInfo info = new DirectoryInfo(address);
                    return info.Root.ToString();
                }
                else
                {
                    Console.WriteLine("error folder not found");
                    return value;
                }
            }
        }
   



    }
}
