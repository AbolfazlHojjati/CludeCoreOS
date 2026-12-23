using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void read(string filename, string start_end)
        {
            History.Add("read");
            filename = filename.Trim();
            if (File.Exists(Address + filename))
            {
                if (IsFileSizeValid(Address + filename, 4))
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    try
                    {
                        if (start_end == "start")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            for (int i = 0; i < text_length; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + "\n";
                            }
                            Result = for_result;
                        }
                        else if (start_end == "end")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            if (text_length < 1) { text_length = 0; }
                            for (int i = text_length; i < text.Count; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + "\n";
                            }
                            Result = for_result;
                        }
                        else
                        {
                            string text = File.ReadAllText(Address + filename);
                            if (text.Trim() == "") { }
                            else
                            {
                                Console.WriteLine(text);
                                Result = text;
                            }
                        }
                    }
                    catch (IndexOutOfRangeException) { }
                    catch (OverflowException) { Error.FileIsSoBig(); }
                    catch (OutOfMemoryException) { Error.FileIsSoBig(); }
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
        public static void read_line(string filename)
        {
            History.Add("read");
            try
            {
                if (File.Exists(Address + filename.Trim()))
                {
                    int lines = File.ReadAllLines(Address + filename.Trim()).Count();
                    Console.WriteLine("File '{0}' Have {1} Lines.",filename.Trim(), lines);
                    Result = lines.ToString();
                }
                else
                {
                    Error.FileNotFound(filename.Trim());
                }
            }
            catch (IndexOutOfRangeException) { }
            catch (OverflowException) { Error.FileIsSoBig(); }
            catch (OutOfMemoryException) { Error.FileIsSoBig(); }
        }
    }
}
