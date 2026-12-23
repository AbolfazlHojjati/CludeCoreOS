using System; 
using System.IO;
using System.Text.RegularExpressions;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void grep(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(new[] { ' ' },2);
            if (arg.Length == 2 && arg[0].Trim() != "" && arg[1].Trim() != "")
            {
                string key = arg[1].Trim();
                string filename = arg[0].Trim();
                try
                {
                    if (File.Exists(Address + filename))
                    {
                        if (IsFileSizeValid(Address + filename, 4))
                        {
                            string text = File.ReadAllText(Address + filename);
                            int index = 0;
                            int keyline = key.Length;
                            while (index < text.Length)
                            {
                                int nextindex = text.IndexOf(key, index);
                                if (nextindex == -1)
                                {
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.Write(text.Substring(index));
                                    break;
                                }

                                Console.Write(text.Substring(index, nextindex - index));
                                switch (ColorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                Console.Write(text.Substring(nextindex, keyline));
                                Console.ForegroundColor = ConsoleColor.White;
                                index = nextindex + keyline;
                            }
                            Result = text.ToString();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Error.FileIsSoBig();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(filename);
                    }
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
            else
            {
                Error.BadUsage("grep");
            }
        }
        public static void grep_outbool(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(new[] { ' ' },2);
            if (arg.Length == 2 && arg[0].Trim() != "" && arg[1].Trim() != "")
            {
                string key = arg[1].Trim();
                string filename = arg[0].Trim();
                try
                {
                    if (File.Exists(Address + filename))
                    {
                        if (IsFileSizeValid(Address + filename, 4))
                        {
                            string text = File.ReadAllText(Address + filename);
                            if (text.Contains(key))
                            {
                                Console.WriteLine("{0} Found In File {1}.", key, filename);
                                Result = "true";
                            }
                            else
                            {
                                Console.WriteLine("{0} Not Found In File {1}.", key, filename);
                                Result = "false";
                            }
                        }
                        else
                        {
                            Error.FileIsSoBig();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(filename);
                    }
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
            else
            {
                Error.BadUsage("grep");
            }
        }

        public static void grep_outline(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(new[] { ' ' },2);
            if (arg.Length == 2 && arg[0].Trim() != "" && arg[1].Trim() != "")
            {
                string key = arg[1].Trim();
                string filename = arg[0].Trim();
                if (File.Exists(Address + filename))
                {
                    if (IsFileSizeValid(Address + filename, 4))
                    {
                        string[] lines = File.ReadAllLines(Address + filename);
                        try
                        {
                            EmptyResultPipe();
                            for (int i = 0; i < lines.Length; i++)
                            {
                                string line = lines[i];
                                int index = 0;
                                bool found = false;
                                while (index < line.Length)
                                {
                                    int nextindex = line.IndexOf(key, index);
                                    if (nextindex == -1) { break; }
                                    found = true;
                                    Console.ForegroundColor = ConsoleColor.White;
                                    if (index == 0)
                                    {
                                        Console.Write(i + 1 + ": ");
                                        Result += i + 1 + ": ";
                                    }
                                    Console.Write(line.Substring(index, nextindex - index));
                                    Result += line.Substring(index, nextindex - index);
                                    switch (ColorCH)
                                    {
                                        case "red":
                                            Console.ForegroundColor = ConsoleColor.DarkRed;
                                            break;
                                        default:
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            break;
                                    }
                                    Console.Write(line.Substring(nextindex, key.Length));
                                    Result += line.Substring(nextindex, key.Length);
                                    index = nextindex + key.Length;
                                }
                                if (found)
                                {
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.WriteLine(line.Substring(index));
                                    Result += line.Substring(index) + "\n";
                                }
                                Console.ForegroundColor = ConsoleColor.White;
                            }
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
                    else
                    {
                        Error.FileIsSoBig();
                    }
                }
                else
                {
                    Error.FileNotFound(filename);
                }
            }
            else
            {
                Error.BadUsage("grep");
            }
        }
        public static void grep_outcount(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(new[] { ' ' },2);
            if (arg.Length == 2 && arg[0].Trim() != "" && arg[1].Trim() != "")
            {
                string key = arg[1].Trim();
                string filename = arg[0].Trim();
                try
                {
                    if (File.Exists(Address + filename))
                    {
                        if (IsFileSizeValid(Address + filename, 4))
                        {
                            string text = File.ReadAllText(Address + filename);
                            int count = Regex.Matches(text, Regex.Escape(key)).Count;
                            if (count == 0)
                            {
                                Console.WriteLine("{0} Not Found In File {1}.", key, filename);
                                Result = "0";
                            }
                            else
                            {
                                Console.WriteLine("Find {0} In File {1} {2} Times.", key, filename, count);
                                Result = count.ToString();
                            }
                        }
                        else
                        {
                            Error.FileIsSoBig();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(filename);
                    }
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
            else
            {
                Error.BadUsage("grep");
            }
        }
    }
}
