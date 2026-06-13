using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void ls(string address, string mode)
        {
            switch (mode)
            {
                case "noarg":
                    address = Address;
                    break;
                case "arg":
                    address = Address + address.Trim() + @"\";
                    break;
            }
            if (Directory.Exists(address))
            {
                History.Add("ls");
                string text = "";
                string[] files = Directory.GetFiles(address);
                string[] folders = Directory.GetDirectories(address);
                foreach (var folder in folders)
                {
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    Console.WriteLine(Path.GetFileName(folder));
                    Console.ForegroundColor = ConsoleColor.White;
                    text += Path.GetFileName(folder) + Environment.NewLine;
                }
                foreach (var file in files)
                {
                    if (file.EndsWith(".brk") || file.EndsWith(".tch"))
                    {
                        switch (ColorCH)
                        {
                            case "darkyellow":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                        }
                        Console.WriteLine(Path.GetFileName(file));
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.WriteLine(Path.GetFileName(file));
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    text += Path.GetFileName(file) + Environment.NewLine;
                }
                Result = text;
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void ls_info(string address, string mode)
        {
            switch (mode)
            {
                case "noarg":
                    address = Address;
                    break;
                case "arg":
                    address = Address + address.Trim() + @"\";
                    break;
            }
            if (Directory.Exists(address))
            {
                History.Add("ls");
                string text = "";
                sbyte size_of_space = 24;
                string[] files = Directory.GetFiles(address);
                string[] folders = Directory.GetDirectories(address);
                foreach (var folder in folders)
                {
                    DirectoryInfo info = new DirectoryInfo(address + Path.GetFileName(folder));
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    string space = "";
                    for (int i = 1; i <= size_of_space - Path.GetFileName(folder).ToString().Length; i++)
                    {
                        space += " ";
                    }
                    Console.Write(Path.GetFileName(folder) + space);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(info.CreationTime);
                    Console.WriteLine();
                    text += Path.GetFileName(folder) + space + info.CreationTime + Environment.NewLine;
                }
                foreach (var file in files)
                {
                    FileInfo info = new FileInfo(address + Path.GetFileName(file));
                    long filesize = info.Length;
                    string size_formate = " byte ";
                    if (filesize > 1024 && filesize < 1000000)
                    {
                        filesize = filesize / 1024;
                        size_formate = " kilobyte ";
                    }
                    if (filesize >= 1000000)
                    {
                        filesize = filesize / (1024 * 1024);
                        size_formate = " megabyte ";
                    }
                    string space1 = "", space2 = "";
                    for (int i = 1; i <= size_of_space - Path.GetFileName(file).Length; i++)
                    {
                        space1 += " ";
                    }
                    for (int i = 1; i <= size_of_space - info.Length.ToString().Length; i++)
                    {
                        space2 += " ";
                    }
                    if (file.EndsWith(".brk") || file.EndsWith(".tch"))
                    {
                        switch (ColorCH)
                        {
                            case "darkyellow":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                        }
                        Console.Write(Path.GetFileName(file) + space1);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(filesize + size_formate + space2 + info.CreationTime);
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine(Path.GetFileName(file) + space1 + filesize + size_formate + space2 + info.CreationTime);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    text += Path.GetFileName(file) + space1 + filesize + size_formate + space2 + info.CreationTime + Environment.NewLine;
                }
                Result = text;
            }
            else
            {
                Error.AddressNotFound();
            }
        }
    }
}
