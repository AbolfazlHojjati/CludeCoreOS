using System;
using System.Collections.Generic;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void find(string input)
        {
            History.Add("find");
            string[] args = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 3)
            {
                if (Path.IsPathRooted(args[0]) && Directory.Exists(args[0]))
                {
                    try
                    {
                        string[] files = Directory.GetFiles(args[0].Trim(), "*", SearchOption.AllDirectories);
                        string mode = args[1].Trim().ToLower();
                        string arg = args[2].Trim();
                        sbyte check = 0;
                        List<string> output = null;

                        switch (mode)
                        {
                            default:
                                Error.OptionNotFound();
                                check++;
                                break;
                            case "*":
                            case "all":
                            case "empty":
                                Error.OptionBadUsage();
                                check++;
                                break;
                            case "name":
                                output = SearchByName(files,arg.ToLower());
                                break;
                            case "extension":
                                output = SearchByExtension(files, arg.ToLower());
                                break;
                            case "size>":
                                output = SearchBySize(files, arg.ToLower(), sizeOpMode.bigger);
                                break;
                            case "size<":
                                output = SearchBySize(files, arg.ToLower(), sizeOpMode.smaller);
                                break;
                            case "size=":
                            case "size==":
                                output = SearchBySize(files, arg.ToLower(), sizeOpMode.equal);
                                break;
                            case "size>=":
                                output = SearchBySize(files, arg.ToLower(), sizeOpMode.bigger_equal);
                                break;
                            case "size<=":
                                output = SearchBySize(files, arg.ToLower(), sizeOpMode.smaller_equal);
                                break;
                            case "content":
                                output = SearchByContent(files, arg);
                                break;
                        }

                        if (check == 0)
                        {
                            foreach (string file in output)
                            {
                                Console.WriteLine(file);
                            }
                        }

                    }
                    catch (UnauthorizedAccessException)
                    {
                        Error.DirectoryAccess();
                    }
                    catch(FormatException)
                    {
                        Error.EnterNumber();
                    }
                    catch (OverflowException) { Error.FileIsSoBig(); }
                    catch (OutOfMemoryException) { Error.FileIsSoBig(); }
                }
                else
                {
                    Error.AddressNotFound();
                }
            }
            else if (args.Length == 2)
            {
                string[] files = Directory.GetFiles(args[0].Trim(), "*", SearchOption.AllDirectories);
                string mode = args[1].Trim().ToLower();
                List<string> output = null;
                switch (mode)
                {
                    default:
                        Error.OptionNotFound();
                        break;
                    case "name":
                    case "extension":
                    case "size>":
                    case "size<":
                    case "size=":
                    case "size==":
                    case "size>=":
                    case "size<=":
                    case "content":
                        Error.OptionBadUsage();
                        break;
                    case "*":
                    case "all":
                        Show(files);
                        break;
                    case "empty":
                        output = SearchByEmpty(files);
                        Show(output.ToArray());
                        break;
                }
            }
            else
            {
                Error.BadUsage("find");
            }
        }

        private static void Show(string[] files)
        {
            foreach (string file in files)
            {
                Console.WriteLine(file);
            }
        }
        private static List<string> SearchByName(string[] files, string arg)
        {
            List<string> results = new List<string>();
            foreach (string file in files)
            {
                if (Path.GetFileName(file) == arg)
                {
                    results.Add(file);
                }
            }
            return results;
        }
        private static List<string> SearchByExtension(string[] files, string arg)
        {
            List<string> results = new List<string>();
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                if (info.Extension == arg)
                {
                    results.Add(file);
                }
                
            }
            return results;
        }
        private enum sizeOpMode
        {
            bigger,
            smaller,
            equal,
            bigger_equal,
            smaller_equal
        }
        private static List<string> SearchBySize(string[] files, string arg, sizeOpMode mode)
        {
            List<string> results = new List<string>();
            double size = 0;
            if (arg.EndsWith("gb"))
            {
                arg = arg.Remove(arg.Length - 2, 2);
                size = Convert.ToDouble(arg) * 1024 * 1024 * 1024;
            }
            else if (arg.EndsWith("mb"))
            {
                arg = arg.Remove(arg.Length - 2, 2);
                size = Convert.ToDouble(arg) * 1024 * 1024;
            }
            else if (arg.EndsWith("kb"))
            {
                arg = arg.Remove(arg.Length - 2, 2);
                size = Convert.ToDouble(arg) * 1024;
            }         
            else if (arg.EndsWith("byte"))
            {
                arg = arg.Remove(arg.Length - 4, 4);
                size = Convert.ToDouble(arg);
            }
            else
            {
                size = Convert.ToDouble(arg);
            }

            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                long fileSize = info.Length;
                switch (mode)
                {
                    case sizeOpMode.bigger:
                        if (fileSize > size)
                        {
                            results.Add(file);
                        }
                        break;
                    case sizeOpMode.smaller:
                        if (fileSize < size)
                        {
                            results.Add(file);
                        }
                        break;
                    case sizeOpMode.equal:
                        if (fileSize == size)
                        {
                            results.Add(file);
                        }
                        break;
                    case sizeOpMode.bigger_equal:
                        if (fileSize >= size)
                        {
                            results.Add(file);
                        }
                        break;
                    case sizeOpMode.smaller_equal:
                        if (fileSize <= size)
                        {
                            results.Add(file);
                        }
                        break;
                }
            }
            return results;
        }
        private static List<string> SearchByContent(string[] files, string arg)
        {
            List<string> results = new List<string>();
            foreach (string file in files)
            {
                string text = File.ReadAllText(file);
                if (text.Contains(arg))
                {
                    results.Add(file);
                }
            }
            return results;
        }
        private static List<string> SearchByEmpty(string[] files)
        {
            List<string> results = new List<string>();
            foreach (string file in files)
            {
                string text = File.ReadAllText(file).Trim();
                if (text == "" || text == null)
                {
                    results.Add(file);
                }
            }
            return results;
        }
    }
}
