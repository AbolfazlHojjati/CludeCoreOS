using System;
using System.IO;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void file_make(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string filename = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(filename))
                {
                    Console.WriteLine("error file already exist");
                }
                else
                {
                    try
                    {
                        File.WriteAllText(filename, "");
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("error ");
                    }
                }
            }
        }
        public static void file_remove(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string filename = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(filename))
                {
                    File.Delete(filename);
                }
                else
                {
                    Console.WriteLine("error file not found");
                }
            }
        }
        public static void file_copy(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string old_address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(old_address) && !old_address.EndsWith(@"\"))
                {
                    FileInfo info = new FileInfo(old_address);
                    string address = info.DirectoryName + @"\";
                    string name = info.Name;
                    string[] files = Directory.GetFiles(address);
                    string[] folders = Directory.GetDirectories(address);
                    int length = folders.Length + files.Length;
                    int num = 0;
                    for (int i = 1; i < length; i++)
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
                        Console.WriteLine("error there is file with same name");
                    }
                }
                else
                {
                    Console.WriteLine("error file not found");
                }
            }
        }
        public static void file_move(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    string old_address = Replace_Variable_With_Value(parts[0]).Trim();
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
                                        File.Move(old_address, new_address);
                                    }
                                    else
                                    {
                                        Console.WriteLine("error address not found");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("error there is folder with same name");
                                }

                            }
                            else
                            {
                                Console.WriteLine("error there is file with same name");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error file not found");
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
        public static string file_exist(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "false"; }
            else
            {
                if (File.Exists(Replace_Variable_With_Value(value).Trim()))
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
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "0"; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Length.ToString();
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return "0";
                }
            }
        }
        public static string file_info_creationtime(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "0"; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.CreationTime.ToString();
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return "0";
                }
            }
        }
        public static string file_info_foldername(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.DirectoryName.ToString();
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return value;
                }
            }
        }

        public static string file_info_extension(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "."; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Extension.ToString();
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return ".";
                }
            }
        }
        public static string file_info_name(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    FileInfo info = new FileInfo(address);
                    return info.Name.ToString();
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return value;
                }
            }
        }
        public static string file_read(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return value; }
            else
            {
                string address = Replace_Variable_With_Value(value).Trim();
                if (File.Exists(address))
                {
                    return File.ReadAllText(address);
                }
                else
                {
                    Console.WriteLine("error file not found");
                    return value;
                }
            }
        }
        public static string file_read_byline(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "?"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    try
                    {
                        double line = Convert.ToDouble(Replace_Variable_With_Value(parts[0]));
                        string address = Replace_Variable_With_Value(parts[1]).Trim();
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
                                    Console.WriteLine("error num limit");
                                    return "?";
                                }
                            }
                            else
                            {
                                Console.WriteLine("error file not found");
                                return "?";
                            }
                        }
                        else
                        {
                            Console.WriteLine("error ");
                            return "?";
                        }
                    }
                    catch(FormatException)
                    {
                        Console.WriteLine("error enter number");
                        return "?";
                    }
                }
                else
                {
                    Console.WriteLine("error 2 var need");
                    return "?";
                }
            }
        }



    }
}
