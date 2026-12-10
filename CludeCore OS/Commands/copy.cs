using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void copy(string input)
        {
            History.Add("copy");
            string[] arg = input.Trim().Split(' ');
            for (int j = 0; j < arg.Length; j++)
            {
                if (File.Exists(Address + arg[j].Trim()))
                {
                    string[] files = Directory.GetFiles(Address);
                    string[] folders = Directory.GetDirectories(Address);
                    int length = folders.Length + files.Length;
                    int num = 0;
                    for (int i = 1; i < length+1; i++)
                    {
                        if (File.Exists(Address + "(" + i + ")" + arg[j].Trim())) { }
                        else
                        {
                            num = i;
                            i = length;
                            break;
                        }
                    }
                    try
                    {
                        File.Copy(Address + arg[j].Trim(), Address + "(" + num + ")" + arg[j].Trim());
                    }
                    catch (IOException)
                    {
                        Error.FileWithSameName();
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
                    if (arg[j].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[j] + @"\") == true)
                        {
                            Error.CantCopyDirectory();
                        }
                        else
                        {
                            Error.FileNotFound(arg[j].Trim());
                        }
                    }
                }
            }
        }
    }
}
