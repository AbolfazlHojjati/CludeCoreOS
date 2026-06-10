using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void cd(string path)
        {
            History.Add("cd");
            if (path.Trim() == "..")
            {
                DirectoryInfo info = new DirectoryInfo(Address);
                string address = Address.Remove(Address.LastIndexOf(info.Name));
                if (Directory.Exists(address))
                {
                    Address = address;
                }
                else
                {
                    Error.DirectoryAccess();
                    Address = info.Root.ToString();
                }
                Result = Address;
            }
            else if (path.Trim().ToLower() == "@desktop")
            {
                Address = @"C:\Users\" + Environment.UserName + @"\Desktop\";
                Result = Address;
            }
            else
            {
                DirectoryInfo info = new DirectoryInfo(Address + path.Trim());
                if (Directory.Exists(info.FullName))
                {
                    if (info.FullName.EndsWith(@"\"))
                    {
                        Address = info.FullName;
                    }
                    else
                    {
                        Address = info.FullName + @"\";
                    }
                    Result = Address;
                }
                else
                {
                    Error.DirectoryNotFound(info.Name);
                }
            }
        }
        public static void cd()
        {
            History.Add("cd");
            Address = Home_Address;
            Result = Home_Address;
        }
    }
}
