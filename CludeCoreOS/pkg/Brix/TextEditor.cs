using System;
using System.Collections.Generic;
using System.IO;

using CludeCoreOS;

namespace Brix
{
    public class TextEditor : Kernel
    {
        public static string[] text_list = new string[999999];
        public static int pointer = 1;
        public static int pointer_cache = 1;
        public static bool loop_on;
        public static string copy { get; set; }

        public static void new_file_setup(string filename)
        {
            Array.Clear(text_list,0,999999);
            pointer = 1;
            pointer_cache = 1;
            Editor(filename.Trim());
        }

        public static void Editor(string filename)
        {
            try
            {
                loop_on = true;
                text_list[0] = "";
                string input = "";
                if (File.Exists(Address + filename))
                {
                    if (Directory.Exists(Address + filename + @"\"))
                    {
                        CludeCoreOS.Error.CantEditDirectory();
                    }
                    else
                    {
                        if (IsFileSizeValid(Address + filename, 4))
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename));
                            int length = text.Count;
                            for (int i = 0; i < length; i++)
                            {
                                text_list[pointer] = text[i];
                                pointer++;
                            }
                            pointer_cache = pointer;
                            EditorPackage.list_for_textedfile_cmd();
                            EditorPackage.Edit(input, filename);
                        }
                        else
                        {
                            Error.FileIsSoBig();
                        }
                    }
                }
                else
                {
                    if (Directory.Exists(Address + filename + @"\"))
                    {
                        CludeCoreOS.Error.CantEditDirectory();
                    }
                    else
                    {
                        EditorPackage.Edit(input, filename);
                    }
                }
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
            catch(NotSupportedException)
            {
                CludeCoreOS.Error.NamingProblem();
            }
            catch (ArgumentException)
            {
                CludeCoreOS.Error.NamingProblem();
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
        }
    }

    public class EditorPackage : TextEditor
    {
        public static void Edit(string input, string filename)
        {
            while (loop_on)
            {
                switch (CludeCoreOS.Kernel.ColorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                Console.Write("{0}: ", pointer);
                Console.ForegroundColor = ConsoleColor.White;
                input = Console.ReadLine();
                switch (input.ToLower().Trim())
                {
                    default:
                        if (input.ToLower().Trim().StartsWith(";") == true)
                        {
                            string arg = input.Substring(1);
                            EditorPackage.goto_cmd(arg);
                        }
                        else if (input.ToLower().Trim().StartsWith(".ll ") == true)
                        {
                            string arg = input.Substring(4);
                            EditorPackage.loop_line_cmd(arg);
                        }
                        else if (input.ToLower().Trim().StartsWith(".lw ") == true)
                        {
                            string arg = input.Substring(4);
                            EditorPackage.loop_write_cmd(arg);
                        }
                        else if (input.ToLower().Trim().StartsWith(".as ") == true)
                        {
                            string arg = input.Substring(4);
                            EditorPackage.add_tostart_text_cmd(arg);
                        }
                        else if (input.ToLower().Trim().StartsWith(".ae ") == true)
                        {
                            string arg = input.Substring(4);
                            EditorPackage.add_toend_text_cmd(arg);
                        }
                        else
                        {
                            text_list[pointer] = input;
                            pointer++;
                        }
                        break;
                    case ".s":
                        try 
                        {
                            if (Directory.Exists(Kernel.Address))
                            {
                                File.WriteAllText(Address + filename, "");
                                for (int i = 1; i <= pointer_cache; i++)
                                {
                                    File.AppendAllText(Address + filename, text_list[i] + "\n");
                                }
                                Console.WriteLine("File '{0}' Saved.", filename.Trim());
                            }
                            else
                            {
                                CludeCoreOS.Error.AddressNotFound();
                            }
                        }
                        catch(IOException)
                        {
                            CludeCoreOS.Error.EnterFilenameNotDirectory();
                        }
                        catch (ArgumentException)
                        {
                            CludeCoreOS.Error.NamingProblem();
                        }
                        catch(UnauthorizedAccessException)
                        {
                            CludeCoreOS.Error.FileIsReadOnly();
                        }
                        catch (OutOfMemoryException)
                        {
                            CludeCoreOS.Error.FileIsSoBig();
                        }
                        catch (OverflowException)
                        {
                            CludeCoreOS.Error.FileIsSoBig();
                        }
                        break;
                    case ".se":
                        try
                        {
                            if (Directory.Exists(Kernel.Address))
                            {
                                File.WriteAllText(Address + filename, "");
                                for (int i = 1; i <= pointer_cache; i++)
                                {
                                    File.AppendAllText(Address + filename, text_list[i] + "\n");
                                }
                                Console.WriteLine("File '{0}' Saved.", filename.Trim());
                                loop_on = false;
                            }
                            else
                            {
                                CludeCoreOS.Error.AddressNotFound();
                            }
                        }
                        catch (IOException)
                        {
                            CludeCoreOS.Error.EnterFilenameNotDirectory();
                            loop_on = false;
                        }
                        catch (ArgumentException)
                        {
                            CludeCoreOS.Error.NamingProblem();
                            loop_on = false;
                        }
                        catch (UnauthorizedAccessException)
                        {
                            CludeCoreOS.Error.FileIsReadOnly();
                            loop_on = false;
                        }
                        catch (OutOfMemoryException)
                        {
                            CludeCoreOS.Error.FileIsSoBig();
                            loop_on = false;
                        }
                        catch (OverflowException)
                        {
                            CludeCoreOS.Error.FileIsSoBig();
                            loop_on = false;
                        }
                        break;
                    case ";end":
                        EditorPackage.goto_end_cmd();
                        break;
                    case ";start":
                        EditorPackage.goto_start_cmd();
                        break;
                    case ";mid":
                        EditorPackage.goto_mid_cmd();
                        break;
                    case ".ls":
                        EditorPackage.list_cmd();
                        break;
                    case ".e":
                        loop_on = false;
                        break;
                    case ".cp":
                        EditorPackage.copy_cmd();
                        break;
                    case ".p":
                        EditorPackage.paste_cmd();
                        break;
                    case ".ch":
                        EditorPackage.character_count_cmd();
                        break;
                    case ".run":
                        EditorPackage.run_torch_cmd(filename.Trim());
                        break;


                }
                if (pointer_cache <= pointer)
                {
                    pointer_cache = pointer;
                }
                if (pointer_cache >= pointer) { }               
            }
        }


        public static void help()
        {
            string line = "";
            for (int i = 0; i < Console.WindowWidth - 1; i++)
            {
                line += "*";
            }
            Console.WriteLine(line);
            Console.WriteLine(".s                    save file content                   ");
            Console.WriteLine(".e                    exit brix without save              ");
            Console.WriteLine(".se                   exit brix and save file content     ");
            Console.WriteLine(".cp                   copy text of line                   ");
            Console.WriteLine(".p                    paste copyed text in line           ");
            Console.WriteLine(".ch                   show file all character number      ");
            Console.WriteLine(".ls                   show file content                   ");
            Console.WriteLine(";<line>               change number line                  ");
            Console.WriteLine(";start                change number line to first of text ");
            Console.WriteLine(";end                  change number line to end of text   ");
            Console.WriteLine(";mid                  change number line to midle of text ");
            Console.WriteLine(".as <text>            add text to start of line           ");
            Console.WriteLine(".ae <text>            add text to end of line             ");
            Console.WriteLine(".ll <range> <text>    loop a line of text in range        ");
            Console.WriteLine(".lw <range> <text>    loop text in range in one line      ");
            Console.WriteLine(".run                  run script in torch                 ");
            Console.WriteLine(line);
        }
        public static void character_count_cmd()
        {
            int c = 0;
            for (int i = 1; i <= pointer_cache; i++)
            {
                try
                {
                    c += text_list[i].Length;
                }
                catch(Exception)
                {
                    c += 0;
                }
            }
            Console.WriteLine($"File Have {c} Character.");
        }
        public static void add_tostart_text_cmd(string arg)
        {
            text_list[pointer] = arg + text_list[pointer];
            pointer++;
        }
        public static void add_toend_text_cmd(string arg)
        {
            text_list[pointer] += arg;
            pointer++;
        }
        public static void goto_cmd(string arg)
        {
            try
            {
                int num = Convert.ToInt32(arg);
                if (num <= 0)
                {
                    pointer = 1;
                }
                else
                {
                    pointer = num;
                }
            }
            catch(FormatException)
            {
                CludeCoreOS.Error.EnterNumber();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.NumberNotLimited();
            }
        }
        public static void copy_cmd()
        {
            copy = text_list[pointer];
        }
        public static void paste_cmd()
        {
            text_list[pointer] = copy;
            pointer++;
        }
        public static void list_cmd()
        {
            Console.WriteLine();
            for (int i = 1; i < pointer_cache; i++)
            {
                switch (ColorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                Console.Write("{0}: ", i);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(text_list[i]);
            }
            Console.WriteLine();
        }
        public static void list_for_textedfile_cmd()
        {
            Console.WriteLine();
            for (int i = 1; i < pointer_cache; i++)
            {
                switch (ColorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                Console.Write("{0}: ", i);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(text_list[i]);
            }
        }
        public static void goto_start_cmd()
        {
            pointer = 1;
        }
        public static void goto_end_cmd()
        {
            pointer = pointer_cache;
        }
        public static void goto_mid_cmd()
        {
            double mid = pointer_cache / 2;
            if (mid == 0) { pointer = 1; }
            else
            {
                pointer = Convert.ToInt32(Math.Round(mid));
            }
        }

        public static void loop_line_cmd(string input)
        {
            string[] arg = input.Trim().Split(' ');
            try
            {
                int range = Convert.ToInt32(arg[0]);
                if (range <= 0)
                {
                    CludeCoreOS.Error.NumberNotLimited();
                }
                else
                {
                    string text = "";
                    for (int i = 1; i < arg.Length; i++)
                    {
                        text += arg[i] + " ";
                    }
                    for (int i = 1; i <= range; i++)
                    {
                        text_list[pointer] = text;                        
                        switch (CludeCoreOS.Kernel.ColorCH)
                        {
                            case "cyan":
                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                break;
                        }
                        Console.Write("{0}: ", pointer);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(text_list[pointer]);
                        Console.WriteLine();                       
                        pointer++;
                    }
                }
            }
            catch(FormatException)
            {
                CludeCoreOS.Error.EnterNumber();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.NumberNotLimited();
            }
        }
        public static void loop_write_cmd(string input)
        {
            string[] arg = input.Trim().Split(' ');
            try
            {
                int range = Convert.ToInt32(arg[0]);
                if (range <= 0)
                {
                    CludeCoreOS.Error.NumberNotLimited();
                }
                else
                {
                    string text = "";
                    for (int i = 1; i < arg.Length; i++)
                    {
                        if (arg.Length == 2)
                        {
                            text += arg[i];
                        }
                        else
                        {
                            text += arg[i] + " ";
                        }
                    }
                    for (int i = 1; i <= range; i++)
                    {
                        text_list[pointer] += text;                       
                    }
                    switch (CludeCoreOS.Kernel.ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    Console.Write("{0}: ", pointer);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(text_list[pointer]);
                    Console.WriteLine();
                    pointer++;
                }
            }
            catch (FormatException)
            {
                CludeCoreOS.Error.EnterNumber();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.NumberNotLimited();
            }
        }

        public static void run_torch_cmd(string filename)
        {
            Console.ResetColor();
            Console.WriteLine();
            try
            {
                int rnd = Kernel.RandomNumberGeneratorSystem(1, 64000);
                filename = rnd + filename;
                File.WriteAllText(Address + filename, "");
                for (int i = 1; i <= pointer_cache; i++)
                {
                    File.AppendAllText(Address + filename, text_list[i] + "\n");
                }
                Command.Torch_Commands_Managar(filename, false);
                Console.WriteLine();
                if (File.Exists(Address + filename))
                {
                    File.Delete(Address + filename);
                }
            }
            catch (UnauthorizedAccessException)
            {
                CludeCoreOS.Error.BrixCantRunReadOnlyScripts();
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }

        }
      
























    }
}

