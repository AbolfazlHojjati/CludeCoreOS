using System;
using System.IO;

namespace Torch
{
    internal class UtilityLibrary
    {
        public static void pwd()
        {
            if (Core.Required_GetCurrentAddress() != null)
            {
                Console.WriteLine(Core.Required_GetCurrentAddress());
            }
            else
            {
                Error.Show(Error.Message.CallbackNotInitialized);
            }
        }
        public static void ls()
        {
            if (Core.Required_GetCurrentAddress() != null)
            {
                string[] files = Directory.GetFiles(Core.Required_GetCurrentAddress());
                string[] folders = Directory.GetDirectories(Core.Required_GetCurrentAddress());
                foreach (var folder in folders)
                {               
                    Console.WriteLine(Path.GetFileName(folder));
                }
                foreach (var file in files)
                {
                    Console.WriteLine(Path.GetFileName(file));
                }
            }
            else
            {
                Error.Show(Error.Message.CallbackNotInitialized);
            }
        }
        public static void cd(string path)
        {
            if (Core.Is_Value_Empty(path)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (Core.Required_GetCurrentAddress() != null)
                {

                    try
                    {
                        path = Core.Replace_Variable_With_Value(path);
                        if (path.Trim() == "..")
                        {
                            DirectoryInfo info = new DirectoryInfo(Core.Required_GetCurrentAddress());
                            string address = Core.Required_GetCurrentAddress().Remove(Core.Required_GetCurrentAddress().LastIndexOf(info.Name));
                            if (Directory.Exists(address))
                            {
                                Core.Required_GetCurrentAddress = () => address;
                            }
                            else
                            {
                                Error.Show(Error.Message.DirectoryAccess);
                                Core.Required_GetCurrentAddress = () => info.Root.ToString();
                            }
                        }
                        else
                        {
                            DirectoryInfo info = new DirectoryInfo(Core.Required_GetCurrentAddress() + path.Trim());
                            if (Directory.Exists(info.FullName))
                            {
                                if (info.FullName.EndsWith(@"\"))
                                {
                                    Core.Required_GetCurrentAddress = () => info.FullName;
                                }
                                else
                                {
                                    Core.Required_GetCurrentAddress = () => info.FullName + @"\";
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.FolderNotFound);
                            }
                        }
                    }
                    catch (ArgumentException)
                    {
                        Error.Show(Error.Message.SomethingWrongInMethod);
                    }
                    catch (NotSupportedException)
                    {
                        Error.Show(Error.Message.AddressNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                }
            }
        }

        public static void exit()
        {
            Environment.Exit(0);
        }
        public static void cat(string filename)
        {
            filename = filename.Trim();
            filename = Core.Replace_Variable_With_Value(filename);
            if (Core.Is_Value_Empty(filename)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                string address = Core.AddressGenerator(filename);
                if (File.Exists(address))
                {
                    if (Core.IsFileSizeValid(address, 4))
                    {
                        try
                        {
                            string text = File.ReadAllText(address);
                            if (text.Trim() == "") { }
                            else
                            {
                                Console.WriteLine(text);
                            }

                        }
                        catch (IndexOutOfRangeException) { }
                        catch (OverflowException) { Error.Show(Error.Message.FileIsSoBig); }
                        catch (OutOfMemoryException) { Error.Show(Error.Message.FileIsSoBig); }
                    }
                    else
                    {
                        Error.Show(Error.Message.FileIsSoBig);
                    }
                }
                else
                {
                    Error.Show(Error.Message.FileNotFound);
                }
            }
        }
        public static void clear()
        {
            Console.Clear();
        }
        public static void time()
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            Console.WriteLine(time);
        }
        public static void date()
        {
            string date = DateTime.Now.Year + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
            Console.WriteLine(date);
        }








    }
}
