using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void tree()
        {
            History.Add("tree");
            tree_engine(Address, "", true);
        }
        private static void tree_engine(string path, string indent, bool last)
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            Console.Write(indent);
            if (last)
            {
                Console.Write("└── ");
                indent += "    ";
            }
            else
            {
                Console.Write("├── ");
                indent += "│   ";
            }
            Console.WriteLine(dir.Name);
            DirectoryInfo[] dirs;
            FileInfo[] files;
            try
            {
                dirs = dir.GetDirectories();
                files = dir.GetFiles();
            }
            catch
            {
                return;
            }
            for (int i = 0; i < dirs.Length; i++)
            {
                bool isLast = (i == dirs.Length - 1 && files.Length == 0);
                tree_engine(dirs[i].FullName, indent, isLast);
            }
            for (int i = 0; i < files.Length; i++)
            {
                Console.Write(indent);
                if (i == files.Length - 1)
                {
                    Console.Write("└── ");
                }
                else
                {
                    Console.Write("├── ");
                }
                Console.WriteLine(files[i].Name);
            }
        }



    }
}
