using System;
using System.IO;
using System.Collections.Generic;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void notepad()
        {
            History.Add("notepad");
            List<string> text = new List<string>();
            bool exit = false;
            Console.WriteLine("Enter '.exit' To End Or Enter '.save' For Save To File.");
            Console.WriteLine();
            while (!exit)
            {
                text.Add(Console.ReadLine());
                if (text[text.Count-1].ToLower().Trim() == ".save")
                {
                    text.Remove(text[text.Count - 1]);
                    Console.Write("Enter Filename: ");
                    string filename = Console.ReadLine().Trim();
                    if (filename != "")
                    {
                        try
                        {
                            if (File.Exists(Address + filename)) { }
                            else { File.WriteAllText(Address + filename, ""); }
                            for (int i = 0; i < text.Count; i++)
                            {
                                File.AppendAllText(Address + filename, text[i] + "\n");
                            }
                            exit = true;
                            break;
                        }
                        catch (IOException)
                        {
                            Error.EnterFilenameNotDirectory();
                            exit = true;
                            break;
                        }
                        catch (UnauthorizedAccessException)
                        {
                            if (Directory.Exists(Address + filename + @"\"))
                            {
                                Error.CantEditDirectory();
                                exit = true;
                                break;
                            }
                            else
                            {
                                Error.FileIsReadOnly();
                                exit = true;
                                break;
                            }
                        }
                        catch (NotSupportedException)
                        {
                            Error.NamingProblem();
                            exit = true;
                            break;
                        }
                        catch (ArgumentException)
                        {
                            Error.NamingProblem();
                            exit = true;
                            break;
                        }
                        catch (OutOfMemoryException)
                        {
                            Error.FileIsSoBig();
                            exit = true;
                            break;
                        }
                        catch (OverflowException)
                        {
                            Error.FileIsSoBig();
                            exit = true;
                            break;
                        }
                    }
                    else
                    {
                        Error.PleaseEnterName();
                        exit = true;
                        break;
                    }
                }
                if (text[text.Count - 1].ToLower().Trim() == ".exit")
                {
                    exit = true;
                    break;
                }
            }
            EmptyResultPipe();
            foreach (var item in text)
            {
                if (item.Trim().ToLower() == ".exit") { }
                else
                {
                    Result += item + "\n";
                }
            }
            text.Clear();
        }
        public static void notepad(string filename)
        {
            History.Add("notepad");
            if (Directory.Exists(Address))
            {
                try
                {
                    filename = filename.Trim();                   
                    if (File.Exists(Address + filename)) { }
                    else { File.WriteAllText(Address + filename, ""); }
                    if (IsFileSizeValid(Address + filename, 4))
                    {
                        Console.WriteLine("Enter '.exit' To End.");
                        Console.WriteLine();
                        string old_text = File.ReadAllText(Address + filename);
                        if (old_text.Trim() == "") { }
                        else { Console.WriteLine(old_text); }
                        string textforresult = "";
                        string text = "";
                        uint i = 0;
                        while (text.ToLower().Trim() != ".exit")
                        {
                            if (i >= 1)
                            {
                                File.AppendAllText(Address + filename, text + "\n");
                            }
                            text = Console.ReadLine();
                            i++;
                            if (text.ToLower().Trim() != ".exit")
                            {
                                textforresult += text + "\n";
                            }
                        }
                        Result = textforresult;
                    }
                    else
                    {
                        Error.FileIsSoBig();
                    }
                }
                catch (IOException)
                {
                    Error.EnterFilenameNotDirectory();
                }
                catch (UnauthorizedAccessException)
                {
                    if (Directory.Exists(Address + filename + @"\"))
                    {
                        Error.CantEditDirectory();
                    }
                    else
                    {
                        Error.FileIsReadOnly();
                    }
                }
                catch (NotSupportedException)
                {
                    Error.NamingProblem();
                }
                catch (ArgumentException)
                {
                    Error.NamingProblem();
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
                Error.AddressNotFound();
            }
        }
    }
}
