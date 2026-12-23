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
                    int filesLength = Directory.GetFiles(Address).Length;
                    int foldersLength = Directory.GetDirectories(Address).Length;                 
                    int length = foldersLength + filesLength;
                    int num = 0;                  
                    for (int i = 1; i < length+1; i++)
                    {
                        FileInfo info = new FileInfo(Address + arg[j].Trim());
                        if (File.Exists(Address + info.Name.Remove(info.Name.Length - info.Extension.Length, info.Extension.Length) + "(" + i + ")" + info.Extension)) { }
                        else
                        {
                            num = i;
                            i = length;
                            break;
                        }
                    }
                    try
                    {
                        FileInfo info = new FileInfo(Address + arg[j].Trim());
                        File.Copy(Address + arg[j].Trim(), Address + info.Name.Remove(info.Name.Length - info.Extension.Length, info.Extension.Length) + "(" + num + ")" + info.Extension);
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
