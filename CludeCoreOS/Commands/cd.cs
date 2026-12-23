using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void cd(string path)
        {
            History.Add("cd");
            try
            {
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
                }
                else if (path.Trim().ToLower() == "@desktop")
                {
                    Address = @"C:\Users\" + Environment.UserName + @"\Desktop\";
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
                    }
                    else
                    {
                        Error.DirectoryNotFound(info.Name);
                    }
                }
            }
            catch (ArgumentException)
            {
                Error.SomethingWrong("cd");
            }
            catch (NotSupportedException)
            {
                Error.AddressNotFound();
            }
        }
        public static void cd()
        {
            History.Add("cd");
            Address = Home_Address;
        }
    }
}
