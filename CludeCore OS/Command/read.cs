using System;
using System.IO;
using System.Collections.Generic;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void read(string filename, string start_end)
        {
            History.Add("read");
            filename = filename.Trim();
            if (File.Exists(Address + filename.ToLower()))
            {
                if (filename.EndsWith(".brk"))
                {
                    try
                    {
                        if (start_end == "start")
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = Convert.ToInt32(break_text.Count / 2);
                            Break_Language.Plugins.Break_Theme(length, break_text.ToArray(), "read");
                        }
                        else if (start_end == "end")
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = Convert.ToInt32(break_text.Count / 2);
                            if (length < 1) { length = 0; }
                            Break_Language.Plugins.Break_Theme(length, break_text.ToArray(), "read");
                        }
                        else
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = break_text.Count;
                            Break_Language.Plugins.Break_Theme(length, break_text.ToArray(), "read");
                        }
                    }
                    catch (IndexOutOfRangeException) { }
                    catch (OverflowException) { Error.FileIsSoBig(); }
                }
                else
                {
                    try
                    {
                        if (start_end == "start")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            for (int i = 0; i < text_length; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + Environment.NewLine;
                            }
                            Result = for_result;
                        }
                        else if (start_end == "end")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            if (text_length < 1) { text_length = 0; }
                            for (int i = text_length; i < text.Count; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + Environment.NewLine;
                            }
                            Result = for_result;
                        }
                        else
                        {
                            string text = File.ReadAllText(Address + filename.ToLower());
                            Console.WriteLine(text);
                            Result = text;
                        }
                    }
                    catch (IndexOutOfRangeException) { }
                    catch (OverflowException) { Error.FileIsSoBig(); }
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
                if (File.Exists(Address + filename.ToLower()))
                {
                    int counter = 0;
                    List<string> text = new List<string>();
                    text.AddRange(File.ReadAllLines(Address + filename));
                    for (int i = 0; i < text.Count; i++) { counter++; }
                    Console.WriteLine(filename.Trim() + " Have " + counter + " Line.");
                    Result = counter.ToString();
                }
                else
                {
                    Error.FileNotFound(filename.Trim());
                }
            }
            catch (IndexOutOfRangeException) { }
            catch (OverflowException) { Error.FileIsSoBig(); }
        }
    }
}
