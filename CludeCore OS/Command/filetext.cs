using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void filetext_add(string input)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(' ');
                if (arg.Length == 2)
                {
                    if (File.Exists(Address + arg[0].Trim()))
                    {
                        File.AppendAllText(Address + arg[0].Trim(), arg[1]);
                    }
                    else
                    {
                        try
                        {
                            File.WriteAllText(Address + arg[0].Trim().Trim(), "");
                            File.AppendAllText(Address + arg[0].Trim(), arg[1]);
                        }
                        catch (Exception)
                        {
                            Error.SomethingWrong("filetext");
                        }
                    }
                }
                else
                {
                    Error.BadUsage("filetext");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void filetext_write(string input)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(' ');
                if (arg.Length == 2)
                {

                    File.WriteAllText(Address + arg[0].Trim(), arg[1]);
                }
                else
                {
                    Error.BadUsage("filetext");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void filetext_clear(string filename)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                if (File.Exists(Address + filename.Trim()))
                {
                    File.WriteAllText(Address + filename.Trim(), "");
                }
                else
                {
                    Error.FileNotFound(filename.Trim());
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
    }
}
