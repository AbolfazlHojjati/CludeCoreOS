using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void notepad(string filename)
        {
            History.Add("notepad");
            if (Directory.Exists(Address))
            {
                try
                {
                    filename = filename.Trim();
                    Console.WriteLine("Enter '$exit' To End.");
                    Console.WriteLine();
                    if (File.Exists(Address + filename)) { }
                    else { File.WriteAllText(Address + filename, ""); }
                    string old_text = File.ReadAllText(Address + filename);
                    if (old_text.Trim() == "") { }
                    else { Console.WriteLine(old_text); }
                    string textforresult = "";
                    string text = "";
                    uint i = 0;
                    while (text.ToLower().Trim() != "$exit")
                    {
                        if (i >= 1)
                        {
                            File.AppendAllText(Address + filename, text + Environment.NewLine);
                        }
                        text = Console.ReadLine();
                        i++;
                        if (text.ToLower().Trim() != "$exit")
                        {
                            textforresult += text + Environment.NewLine;
                        }
                    }
                    Result = textforresult;
                }
                catch (Exception)
                {
                    Error.SomethingWrong("notepad");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
    }
}
