using System;
using System.IO;
using System.IO.Compression;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void zip(string filename)
        {
            History.Add("zip");
            filename = filename.Trim();
            string source_file = Address + filename;
            string zip_file = Address + filename + ".zip";
            if (File.Exists(zip_file) == false)
            {
                if (File.Exists(Address + filename) == true)
                {
                    try
                    {
                        Random rnd = new Random();
                        int name = rnd.Next(1000, 999999);
                        Directory.CreateDirectory(Address + name.ToString() + @"\");
                        File.Copy(source_file, Address + name.ToString() + @"\" + filename);
                        ZipFile.CreateFromDirectory(Address + name.ToString() + @"\", zip_file);
                        Directory.Delete(Address + name.ToString() + @"\", true);
                    }
                    catch (Exception)
                    {
                        Error.SomethingWrong("zip");
                    }
                }
                else
                {
                    if (Directory.Exists(Address + filename + @"\"))
                    {
                        ZipFile.CreateFromDirectory(source_file, zip_file);
                        Result = filename;
                    }
                    else
                    {
                        Error.FileNotFound(filename);
                    }
                }
            }
            else
            {
                Error.ZipAlreadyExists();
            }
        }
    }
}
