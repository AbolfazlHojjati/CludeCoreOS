using System;
using System.Threading;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;

namespace CludeCoreOS
{
    public class Security : Kernel
    {
        #region Security Menu
        public static void CS_menu()
        {
            History.Add("cs");
            Console.WriteLine("Clude Security v"+Kernel.ver_cs);
            Console.WriteLine();
            if (high_security_switch == "on")
            {
                Console.WriteLine("[1]: Turn Off High Security Mode.");
            }
            else
            {
                Console.WriteLine("[1]: Turn On High Security Mode.");
            }
            Console.WriteLine("[2]: Show Last Error Log.");
            Console.WriteLine("[3]: Show History Save.");
            Console.WriteLine("[4]: Scan Security Of Script Files.");
            Console.WriteLine("[5]: Save Restore Point.");
            Console.WriteLine("[6]: Load Restore Point.");           
            Console.WriteLine("[7]: Exit.");
            Console.WriteLine();
            Console.Write("Enter: ");
            string select = Console.ReadLine().Trim().ToLower();
            switch(select)
            {
                case "1":
                    if (high_security_switch == "on")
                    {
                        CS_on_off_hsm("off");
                    }
                    else
                    {
                        CS_on_off_hsm("on");
                    }
                    break;
                case "2":
                    CS_show_last_error();
                    break;
                case "3":
                    CS_show_last_history();
                    break;
                case "4":
                    Break_Language.Security.Break_ShowScriptSecurity();
                    break;
                case "5":
                    CS_Save_Restore_Point();
                    break;
                case "6":
                    CS_Load_Restore_Point();
                    break;           
                case "7":
                case "!":
                case "exit":
                    Console.WriteLine();
                    break;
                case "":
                default:
                    Error.PleaseSelectOption();
                    break;
            }
        }
        #endregion
        #region Security Tools

        private static bool CS_Restore_Point_Compatibility_Check(string address)
        {
            string ver = File.ReadAllText(address + "ver");
            if (ver.Trim() == "23") { return true; }
            else { return false; }
        }
        private static void CS_on_off_hsm(string mode)
        {
            Registry_Create();
            switch (mode)
            {
                case "on":
                    Registry_Add("high_security", "on");
                    Console.WriteLine("High Security Mode Is Turned On.");
                    break;
                case "off":
                    Registry_Add("high_security", "off");
                    Console.WriteLine("High Security Mode Is Turned Off.");
                    break;
            }
            Console.WriteLine();
            Registry_Load();
        }
        
        public static void RealTime_Protection(string error_text)
        {
            Console.ResetColor();
            Console.WriteLine();
            if (History.Max() == null)
            {
                Console.WriteLine(" Error Not Found, Last Command(?), Time: {0}, Info: {1}", DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Found, Last Command(?), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + Environment.NewLine + Environment.NewLine);
            }
            else
            {
                Console.WriteLine(" Error Not Found, Last Command({0}), Time: {1}, Info: {2}", History.Max(), DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Found, Last Command(" + History.Max() + "), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + Environment.NewLine + Environment.NewLine);
            }
            Console.ReadKey();
            Kernel.Reboot();
        }
        public static void CS_Load_Restore_Point()
        {
            Console.WriteLine();
            string[] files = Directory.GetFiles(Address);
            sbyte check = 0;
            foreach (var item in files)
            {
                if (item.Trim().EndsWith(".crp"))
                {
                    check++;
                }
            }
            if (check != 0)
            {
                Console.WriteLine("Files:");
                foreach (var item in files)
                {
                    if (item.Trim().EndsWith(".crp"))
                    {
                        Console.WriteLine("-" + Path.GetFileName(item));
                    }
                }
                Console.WriteLine();
                Console.Write("Enter Name: ");
                string name = Console.ReadLine().Trim();
                if (name != "")
                {
                    if (File.Exists(Address + name))
                    {
                        if (name.EndsWith(".crp"))
                        {
                            Random rnd = new Random();
                            int a = rnd.Next(1000, 999999);
                            string name_without_crp = name.Replace(".crp", "");
                            string work_address1 = Address + name_without_crp + a.ToString() + ".zip";
                            string work_address = Address + name_without_crp + a.ToString() + @"\";
                            File.Copy(Address + name, work_address1);
                            ZipFile.ExtractToDirectory(work_address1, work_address);
                            File.Delete(work_address1);                            
                            string[] files_in_work_address = Directory.GetFiles(work_address);
                            string[] files_name_in_work_address = files_in_work_address.Select(Path.GetFileName).ToArray();
                            sbyte count = 0;
                            try
                            {
                                foreach (var item in Restore_Points_Parts)
                                {
                                    if (item == files_name_in_work_address[count])
                                    {
                                        count++;
                                    }
                                }
                                if (count == Restore_Points_Parts.Length)
                                {
                                    if (CS_Restore_Point_Compatibility_Check(work_address) == true)
                                    {
                                        try
                                        {
                                            List<string> reg_in_file = new List<string>();
                                            reg_in_file.AddRange(File.ReadAllLines(work_address + "reg"));
                                            if (reg_in_file.Count == Registry_List.Length)
                                            {
                                                Registry_Create();
                                                for (int i = 0; i < reg_in_file.Count; i++)
                                                {
                                                    Registry_Add(Registry_List[i], reg_in_file[i]);
                                                }
                                                File.Delete(breakrc_Address);
                                                File.Copy(work_address + "breakrc.tch", breakrc_Address);
                                                File.Delete(Core_Address + "error.txt");
                                                File.Copy(work_address + "error", Core_Address + "error.txt");
                                                File.Delete(Core_Address + "history.txt");
                                                File.Copy(work_address + "saved_history", Core_Address + "history.txt");
                                                History.Clear();
                                                List<string> history_in_file = new List<string>();
                                                history_in_file.AddRange(File.ReadAllLines(work_address + "history"));
                                                if (history_in_file.Count == 0) { }
                                                else
                                                {
                                                    for (int i = 0; i < history_in_file.Count; i++)
                                                    {
                                                        History.Add(history_in_file[i]);
                                                    }
                                                }
                                                Result = File.ReadAllText(work_address + "result");
                                                DateTime time = Convert.ToDateTime(File.ReadAllText(work_address + "time"));
                                                string ver = File.ReadAllText(work_address + "ver");
                                                if (ver.Length == 2)
                                                {
                                                    Console.WriteLine();
                                                    Console.WriteLine("Your Restore Point Is Loaded.");
                                                    Console.WriteLine("Restore Point Time: " + time);
                                                    Console.WriteLine("Restore Point Patch Version: " + ver);
                                                    Console.WriteLine();
                                                    Directory.Delete(work_address, true);
                                                    Registry_OneTime_Load();
                                                    Registry_Load();
                                                }
                                                else
                                                {
                                                    Error.RestorePointBroken();
                                                    Directory.Delete(work_address, true);
                                                }
                                            }
                                            else
                                            {
                                                Error.RestorePointBroken();
                                                Directory.Delete(work_address, true);
                                            }
                                        }
                                        catch(Exception)
                                        {
                                            Error.RestorePointBroken();
                                            Directory.Delete(work_address, true);
                                        }
                                    }
                                    else
                                    {
                                        Error.RestorePointNotCompatible();
                                        Directory.Delete(work_address, true);
                                    }
                                }
                                else
                                {
                                    Error.RestorePointBroken();
                                    Directory.Delete(work_address, true);
                                }
                            }
                            catch(IndexOutOfRangeException)
                            {
                                Error.RestorePointBroken();
                                Directory.Delete(work_address, true);
                            }                          
                        }
                        else
                        {
                            Error.FormatNotSupported();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(name);
                    }
                }
                else
                {
                    Error.PleaseEnterName();
                }
            }
            else
            {
                Console.WriteLine("No Restore Point File Find In Address: "+Address);
                Console.WriteLine();
            }
        }
        public static void CS_Save_Restore_Point()
        {
            Console.WriteLine();
            Random rnd = new Random();
            int a = rnd.Next(1000, 999999);
            string address = Address + a.ToString() + @"\";
            Console.Write("Enter Restore Point Name: ");
            string name = Console.ReadLine().Trim();
            if (name != "")
            {
                if (name.EndsWith(".crp")) { name = name.Replace(".crp", ""); }
                if (File.Exists(Address + name + ".crp"))
                {
                    Error.FileWithSameName();
                }
                else
                {                    
                    Directory.CreateDirectory(address);
                    File.WriteAllText(address + "reg", "");
                    foreach (var item in Registry_Default_Value_List)
                    {
                        File.AppendAllText(address + "reg", item + Environment.NewLine);
                    }
                    File.WriteAllText(address + "history", "");
                    foreach (var item in History)
                    {
                        File.AppendAllText(address + "history", item + Environment.NewLine);
                    }
                    File.WriteAllText(address + "result", Result);
                    File.Copy(Core_Address + "error.txt", address + "error");
                    File.Copy(Core_Address + "history.txt", address + "saved_history");
                    File.WriteAllText(address + "time", DateTime.Now.ToLongTimeString());
                    File.WriteAllText(address + "ver", Patch_Version);
                    File.Copy(breakrc_Address, address + "breakrc.tch");
                    ZipFile.CreateFromDirectory(address, Address + name + ".crp");
                    Directory.Delete(address , true);
                    Console.WriteLine();
                }
            }
            else
            {
                Error.PleaseEnterName();
            }
        }
        
        public static bool CS_is_special_resources(string input)
        {
            input = input.Trim().ToLower();
            if (input.EndsWith(@"\") == true)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    if (input.EndsWith(@"\") == true)
                    {
                        input = input.Remove(input.Length - 1);
                    }
                }
                input = input + @"\";
            }
            sbyte check = 0;
            if (string.Equals(input, Default_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Home_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, breakrc_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"error.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"history.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Registry_Address, StringComparison.OrdinalIgnoreCase)) { check++; }

            if (check == 0) { return true; }
            else { return false; }
        }
       
              
        public static void CS_show_last_error()
        {
            if (File.Exists(Core_Address + "error.txt") == true)
            {
                Console.WriteLine();
                string text = File.ReadAllText(Core_Address + "error.txt");
                if (text != "")
                {
                    Console.WriteLine(text);
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Error History Is Empty.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error History Not Found.");
            }
            Console.WriteLine();
        }
        public static void CS_show_last_history()
        {
            if (File.Exists(Core_Address + "history.txt") == true)
            {
                Console.WriteLine();
                string text = File.ReadAllText(Core_Address + "history.txt");
                if (text != "")
                {
                    Console.WriteLine(text);
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Saved History Is Empty.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Saved History Not Found.");
            }
            Console.WriteLine();
        }
        #endregion
        #region Security Scan And Repair
        public static void RealTime_Scan_Repair()
        {
            if (Directory.Exists(Default_Address) == false) { Security.Repair(Default_Address); }
            if (Directory.Exists(Home_Address) == false) { Security.Repair(Home_Address); }
            if (Directory.Exists(Core_Address) == false) { Security.Repair(Core_Address); }
            if (File.Exists(breakrc_Address) == false) { Security.Repair(breakrc_Address); }
            if (File.Exists(Core_Address + "error.txt") == false) { Security.Repair(Core_Address + "error.txt"); }
            if (File.Exists(Core_Address + "history.txt") == false) { Security.Repair(Core_Address + "history.txt"); }
            if (Directory.Exists(Registry_Address) == false) { Security.Repair(Registry_Address); }
            Registry_Create();
            Registry_Load();
        }
        public static string[] Scan_Resources()
        {
            List<string> address_list = new List<string>();
            if (Directory.Exists(Default_Address) == false) { address_list.Add(Default_Address); }
            if (Directory.Exists(Home_Address) == false) { address_list.Add(Home_Address); }
            if (Directory.Exists(Core_Address) == false) { address_list.Add(Core_Address); }
            if (File.Exists(breakrc_Address) == false) { address_list.Add(breakrc_Address); }
            if (File.Exists(Core_Address + "error.txt") == false) { address_list.Add(Core_Address + "error.txt"); }
            if (File.Exists(Core_Address + "history.txt") == false) { address_list.Add(Core_Address + "history.txt"); }
            if (Directory.Exists(Registry_Address) == false) { address_list.Add(Registry_Address); }
            Registry_Create();
            Registry_Load();
            return address_list.ToArray();
        }

        public static void Repair(string path)
        {
            //string text = "";
            //Console.Write(" Repairing: ");
            //switch (ColorCH)
            //{
            //    case "green":
            //        Console.ForegroundColor = ConsoleColor.DarkGreen;
            //        break;
            //    default:
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        break;
            //}
            //for (int i = 0; i < 10; i++)
            //{
            //    Thread.Sleep(110);
            //    text += "\u2551";
            //    Console.Write(text);
            //}
            //Console.WriteLine();

            //if (path.EndsWith(@"/") == true)  //for android you need do this
            if (path.EndsWith(@"\") == true)
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                File.WriteAllText(path, "");
            }
        }
        #endregion
    }
    public class Error : Kernel
    {
        public static void Command_Not_Found(string input)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Not Found. Please Try 'Help'.", input.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void Command_Not_Found_Did_You_Mean(string input)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Not Found.", input.Trim());
            Console.WriteLine(" Did You Mean: " + string.Join(", ", Shell.suggestions) + " ?");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void ColorNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Color Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PleaseSelectOption()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Select An Option!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void BadUsage(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Command Bad Usage!", command.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryAccess()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Access This Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryNotFound(string dir)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Directory '{0}' Not Found!", dir.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileNotFound(string file)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File '{0}' Not Found!", file.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DriveNotFound(string drive)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Drive '{0}' Not Found!", drive.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileWithSameName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: There Is A File With The Same Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FolderWithSameName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: There Is A Folder With The Same Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        
        public static void CantRemoveDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantEditDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Edit A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRemoveFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove A File!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryIsNotEmpty(string dirname)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove Directory '{0}' Because Is Not Empty!",dirname);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantCopyDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Copy A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantCreateFolder()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Create Folder!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
            
        public static void EnterNumber()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Number!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void EnterDate()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Date!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void NumberNotLimited()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Number Not Limited!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void SomethingWrong(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Something Wrong In '{0}'!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantFindApp(string appname)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Find App '{0}' To Run!", appname);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FormatNotSupported()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: Format Not Supported!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void BreakFileError()
        {
            Console.WriteLine(" Break: Somethings Wrong In This Script!");
        }
        public static void PingError(string sitename)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Ping '{0}' Site!", sitename);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void VersionNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Version For Command '{0}' Not Found!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PipeCommandNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Command '{0}' Not Defined In Pipe!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void HelpNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Command '{0}' Not Found.",command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantPipeInPipe()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Pipe In Pipe!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void AddressNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Address Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRemoveThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove This File Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRemoveThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove This Directory Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRenameThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Rename This File Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRenameThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Rename This Directory Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantMoveThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Move This File Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantMoveThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Move This Directory Because Security Problem!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void ZipAlreadyExists()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Zip Already Exists!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void RegistryNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Registry Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void FileIsEmpty(string filename)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File '{0}' Is Empty!",filename);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void ResultIsEmpty()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Result Is Empty!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void ProcessNotFound(string pid)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: No Process Found With PID {0}!",pid);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileIsSoBig()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File Size Is So Big!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PleaseEnterName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
       
      
        public static void RestorePointNotCompatible()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Restore Point Is Not Compatible With Patch {0}!",Patch_Version);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void RestorePointBroken()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Restore Point Is Broken!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void HighSecurityIsOn()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: This Feature In Not Available Because High Security Mode Is On!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void NotEnoughMemory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Not Enough Memory To Do Process!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
    }
}

