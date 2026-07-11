using System;
using System.IO;
using System.Linq;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void stat(string name)
        {
            History.Add("stat");
            name = name.Trim();
            if (Directory.Exists(Address + name + @"\"))
            {
                name = name + @"\";
                DirectoryInfo info = new DirectoryInfo(Address + name);
                Console.WriteLine("Type: Directory");
                Console.WriteLine("DirectoryName: " + info.Name);
                Console.WriteLine("ParentName: " + info.Parent);
                Console.WriteLine("RootAddress: "+info.Root);
                Console.WriteLine("FullAddress: " + info.FullName);
                Console.WriteLine("CreationTime: " + info.CreationTime);
                string[] files = Directory.GetFiles(info.FullName);
                string[] folders = Directory.GetDirectories(info.FullName);
                if ((files.Length+folders.Length) == 0)
                {
                    Console.WriteLine("IsEmpty: True");
                }
                else
                {
                    Console.WriteLine("IsEmpty: False");
                }
                Console.WriteLine("DirectoryContentsCount: "+(files.Length+folders.Length));
            }
            else if (File.Exists(Address + name))
            {
                FileInfo info = new FileInfo(Address + name);
                Console.WriteLine("Type: File");
                Console.WriteLine("FileName: "+info.Name);
                Console.WriteLine("FolderName: "+info.DirectoryName);
                Console.WriteLine("FullAddress: "+Address+name);
                long filesize = info.Length;
                string size_formate = " byte";
                if (filesize > 1024 && filesize < 1000000)
                {
                    filesize = filesize / 1024;
                    size_formate = " kilobyte";
                }
                if (filesize >= 1000000)
                {
                    filesize = filesize / (1024 * 1024);
                    size_formate = " megabyte";
                }
                Console.WriteLine("Size: "+filesize + size_formate);
                Console.WriteLine("CreationTime: "+info.CreationTime);
                if (info.Extension.Trim() == "") { }
                else
                {
                    Console.WriteLine("Extension: " + info.Extension);
                }
                if (File.ReadAllText(Address+name).Length == 0)
                {
                    Console.WriteLine("IsEmpty: True");
                }
                else
                {
                    Console.WriteLine("IsEmpty: False");
                }
                Console.WriteLine("Lines: "+File.ReadAllLines(Address+name).Count());
                Console.WriteLine("Characters: " + File.ReadAllText(Address + name).Length);
            }
            else
            {
                Error.FileNotFound(name);
            }
        }
    }
}
