using System;
using System.IO;
using System.IO.Compression;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void unzip(string filename)
        {
            History.Add("unzip");
            filename = filename.Trim();
            string path = Address + filename;
            if (File.Exists(path))
            {
                if (path.EndsWith(".zip"))
                {
                    try
                    {
                        string extract = path.Replace(".zip", "");
                        ZipFile.ExtractToDirectory(path, extract);
                        Result = filename;
                    }
                    catch (Exception)
                    {
                        Error.FileWithSameName();
                    }
                }
                else
                {
                    Error.FormatNotSupported();
                }
            }
            else
            {
                Error.FileNotFound(filename);
            }
        }
    }
}
