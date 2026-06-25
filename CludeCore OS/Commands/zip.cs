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
            int tmp_name = Kernel.RandomNumberGeneratorSystem(100000, 999999);
            if (File.Exists(zip_file) == false)
            {
                if (File.Exists(Address + filename) == true)
                {
                    try
                    {                        
                        Directory.CreateDirectory(Address + tmp_name.ToString() + @"\");
                        File.Copy(source_file, Address + tmp_name.ToString() + @"\" + filename);
                        ZipFile.CreateFromDirectory(Address + tmp_name.ToString() + @"\", zip_file);
                        Result = filename;
                    }
                    catch (Exception)
                    {
                        Error.SomethingWrong("zip");
                    }
                    finally
                    {
                        if (Directory.Exists(Address + tmp_name.ToString() + @"\"))
                        {
                            Directory.Delete(Address + tmp_name.ToString() + @"\", true);
                        }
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
