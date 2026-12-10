using System;
using System.IO;
using System.Linq;
using System.Net;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void stat(string name)
        {
            History.Add("stat");
            name = name.Trim();
            try
            {
                if (Directory.Exists(Address + name + @"\"))
                {
                    name = name + @"\";
                    DirectoryInfo info = new DirectoryInfo(Address + name);
                    Console.WriteLine("Type: Directory");
                    Console.WriteLine("DirectoryName: " + info.Name);
                    Console.WriteLine("ParentName: " + info.Parent);
                    Console.WriteLine("RootAddress: " + info.Root);
                    Console.WriteLine("FullAddress: " + info.FullName);
                    Console.WriteLine("CreationTime: " + info.CreationTime);

                    Result = "Type: Directory" + "\n" +
                        $"DirectoryName: {info.Name}" + "\n" +
                        $"ParentName: {info.Parent}" + "\n" +
                        $"RootAddress: {info.Root}" + "\n" +
                        $"FullAddress: {info.FullName}" + "\n" +
                        $"CreationTime: {info.CreationTime}" + "\n";

                    string[] files = Directory.GetFiles(info.FullName);
                    string[] folders = Directory.GetDirectories(info.FullName);
                    if ((files.Length + folders.Length) == 0)
                    {
                        Console.WriteLine("IsEmpty: True");
                        Result += "IsEmpty: True" + "\n";
                    }
                    else
                    {
                        Console.WriteLine("IsEmpty: False");
                        Result += "IsEmpty: False" + "\n";
                    }
                    Console.WriteLine("DirectoryContentsCount: " + (files.Length + folders.Length));
                    Result += "DirectoryContentsCount: " + (files.Length + folders.Length);
                }
                else if (File.Exists(Address + name))
                {
                    FileInfo info = new FileInfo(Address + name);
                    Console.WriteLine("Type: File");
                    Console.WriteLine("FileName: " + info.Name);
                    Console.WriteLine("FolderName: " + info.DirectoryName);
                    Console.WriteLine("FullAddress: " + Address + name);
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
                    Console.WriteLine("Size: " + filesize + size_formate);
                    Console.WriteLine("CreationTime: " + info.CreationTime);

                    Result = $"Type: File" + "\n" +
                        $"FileName: {info.Name}" + "\n" +
                        $"FolderName: {info.DirectoryName}" + "\n" +
                        $"FullAddress: {Address + name}" + "\n" +
                        $"Size: {filesize + size_formate}" + "\n" +
                        $"CreationTime: {info.CreationTime}" + "\n";


                    if (info.Extension.Trim() == "") { }
                    else
                    {
                        Console.WriteLine("Extension: " + info.Extension);
                        Result += "Extension: " + info.Extension + "\n";
                    }
                    if (File.ReadAllText(Address + name).Length == 0)
                    {
                        Console.WriteLine("IsEmpty: True");
                        Result += "IsEmpty: True" + "\n";
                    }
                    else
                    {
                        Console.WriteLine("IsEmpty: False");
                        Result += "IsEmpty: False" + "\n";
                    }
                    FileAttributes attributes = File.GetAttributes(Address + name);
                    if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        Console.WriteLine("IsReadOnly: True");
                        Result += "IsReadOnly: True" + "\n";
                    }
                    else
                    {
                        Console.WriteLine("IsReadOnly: False");
                        Result += "IsReadOnly: False" + "\n";
                    }
                    Console.WriteLine("Lines: " + File.ReadAllLines(Address + name).Count());
                    Result += "Line: " + File.ReadAllLines(Address + name).Count() + "\n";
                    Console.WriteLine("Characters: " + File.ReadAllText(Address + name).Length);
                    Result += "Characters: " + File.ReadAllText(Address + name).Length;
                }
                else
                {
                    Error.FileNotFound(name);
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
