using System; 
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        private static string hash64_hash(string path)
        {
            ulong hash = 0;
            StreamReader sr = new StreamReader(path);
            int c = 0;
            while ((c = sr.Read()) != -1)
            {
                hash = (hash * 131) ^ ((ulong)c << 7) ^ (hash >> 3);
            }
            sr.Dispose();
            return hash.ToString("X");
        }
        public static void hash64(string filename)
        {
            History.Add("hash64");
            filename = filename.Trim();
            try
            {
                if (File.Exists(Address + filename))
                {
                    if (filename.EndsWith(".hash64"))
                    {
                        string[] files = Directory.GetFiles(Address);
                        string orginalFileAddress = "";
                        foreach (string file in files)
                        {
                            if (Path.GetFileName(file).Equals(filename.Replace(".hash64", "")))
                            {
                                orginalFileAddress = file;
                            }
                        }
                        if (orginalFileAddress.Trim() != "")
                        {
                            string savedHash = File.ReadAllText(Address + filename).Trim();
                            string currentHash = hash64_hash(orginalFileAddress).Trim();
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
                        if (!File.Exists(Address + filename + ".hash64"))
                        {
                            File.WriteAllText(Address + filename + ".hash64", hash64_hash(Address + filename));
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





    }
}
