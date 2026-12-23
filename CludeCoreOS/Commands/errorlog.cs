using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void errorlog()
        {
            History.Add("errorlog");
            if (File.Exists(Core_Address + "error.txt") == true)
            {
                try
                {
                    if (IsFileSizeValid(Core_Address + "error.txt",2))
                    {
                        string text = File.ReadAllText(Core_Address + "error.txt");
                        if (text != "")
                        {
                            Console.WriteLine(text);
                            Result = text;
                        }
                    }
                    else
                    {
                        Error.FileIsSoBig();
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
        }
    }
}
