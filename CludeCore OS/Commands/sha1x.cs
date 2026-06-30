using System; 
using System.IO;
using System.Linq;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        private static ulong sha1x_hash(string path)
        {
            ulong hash = 0;
            StreamReader sr = new StreamReader(path);
            int c = 0;
            while ((c = sr.Read()) != -1)
            {
                hash = (hash * 131) ^ ((ulong)c << 7) ^ (hash >> 3);
            }
            sr.Dispose();
            return hash;
        }
        public static void sha1x(string filename)
        {
            filename = filename.Trim();
            if (File.Exists(Address + filename))
            {
                if (filename.EndsWith(".sha1x"))
                {
                    string[] files = Directory.GetFiles(Address);
                    string orginalFileAddress = "";
                    foreach (string file in files)
                    {
                        if (Path.GetFileName(file).Equals(filename.Replace(".sha1x", "")))
                        {
                            orginalFileAddress = file;
                        }
                    }
                    if (orginalFileAddress.Trim() != "")
                    {
                        string savedHash = File.ReadAllText(Address + filename);
                        string currentHash = sha1x_hash(orginalFileAddress).ToString();
                        if (savedHash == currentHash)
                        {
                            Console.WriteLine("Verified");
                        }
                        else
                        {
                            Console.WriteLine("Verification Failed");
                        }
                    }
                    else
                    {
                        Error.HashFileNotFound();
                    }
                }
                else
                {
                    ulong hash = sha1x_hash(Address + filename);
                    if (!File.Exists(Address + filename + ".sha1x"))
                    {
                        File.WriteAllText(Address + filename + ".sha1x", hash.ToString());
                    }
                    else
                    {
                        Error.FileWithSameName();
                    }
                }
            }
            else
            {
                Error.FileNotFound(filename);
            }
        }
    }
}
