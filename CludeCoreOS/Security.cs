using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace CludeCoreOS
{
    public class Security : Kernel
    {
        public static void CS_Menu()
        {
            History.Add("cs");
            Console.WriteLine("Clude Security v" + Kernel.ver_cs);
            Console.WriteLine();
            if (high_security_switch == "on")
            {
                Console.WriteLine("[1]: Turn Off High Security Mode");
            }
            else
            {
                Console.WriteLine("[1]: Turn On High Security Mode");
            }
            Console.WriteLine("[2]: Show Last Error Log");
            Console.WriteLine("[3]: Show History Save");
            Console.WriteLine("[4]: Scan Security Of Script Files");
            Console.WriteLine("[5]: Save Restore Point");
            Console.WriteLine("[6]: Load Restore Point");
            Console.WriteLine("[7]: Backup Home Directory");
            Console.WriteLine("[8]: Restore Backup");
            Console.WriteLine("[Q]: Exit");
            Console.WriteLine();
            Console.Write("Enter: ");
            string select = Console.ReadLine().Trim().ToLower();
            switch (select)
            {
                case "1":
                    if (high_security_switch == "on")
                    {
                        CS_Switch_HSM("off");
                    }
                    else
                    {
                        CS_Switch_HSM("on");
                    }
                    break;
                case "2":
                    CS_ShowError();
                    break;
                case "3":
                    CS_ShowHistory();
                    break;
                case "4":
                    CS_ShowScriptSecurity();
                    break;
                case "5":
                    CS_Cmd_SaveRestorePoint();
                    break;
                case "6":
                    CS_Cmd_LoadRestorePoint();
                    break;
                case "7":
                    CS_Cmd_Backup();
                    break;
                case "8":
                    CS_Cmd_RestoreBackup();
                    break;
                case "q":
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
        public static void CS_Shortcut(string num)
        {
            switch (num.Trim().ToLower())
            {
                case "1":
                    if (high_security_switch == "on")
                    {
                        CS_Switch_HSM("off");
                    }
                    else
                    {
                        CS_Switch_HSM("on");
                    }
                    break;
                case "2":
                    CS_ShowError();
                    break;
                case "3":
                    CS_ShowHistory();
                    break;
                case "4":
                    CS_ShowScriptSecurity();
                    break;
                case "5":
                    CS_Cmd_SaveRestorePoint();
                    break;
                case "6":
                    CS_Cmd_LoadRestorePoint();
                    break;
                case "7":
                    CS_Cmd_Backup();
                    break;
                case "8":
                    CS_Cmd_RestoreBackup();
                    break;
                case "":
                default:
                    Error.PleaseEnterOption();
                    break;
            }
        }
       

        public static void CS_Cmd_RestoreBackup()
        {
            if (Directory.Exists(Default_Address + @"Backup\")) { }
            else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
            string address = Default_Address + @"Backup\";
            string[] files = Directory.GetFiles(address);
            int check = 0;
            foreach (var item in files)
            {
                if (item.Trim().EndsWith(".bak"))
                {
                    check++;
                }
            }
            if (check != 0)
            {
                Console.WriteLine("Backups:");
                foreach (var item in files)
                {
                    if (item.Trim().EndsWith(".bak"))
                    {
                        Console.WriteLine("-" + Path.GetFileName(item));
                    }
                }
                Console.WriteLine();
                Console.Write("Enter Backup Name: ");
                string name = Console.ReadLine().Trim();
                CS_API_RestoreBackup(name, address);
            }
            else
            {
                Console.WriteLine("No Backup Find In {0}.", address);
                Console.WriteLine();
            }
        }     
        public static void CS_Cmd_Backup()
        {
            Console.Write("Enter Backup Name: ");
            string name = Console.ReadLine().Trim();
            CS_API_Backup(name);
        }                  
        public static void CS_Cmd_LoadRestorePoint()
        {
            Console.WriteLine();
            string[] files = Directory.GetFiles(Address);
            int check = 0;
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
                CS_API_LoadRestorePoint(name);
            }
            else
            {
                Console.WriteLine("No Restore Point File Find In Address: " + Address);
                Console.WriteLine();
            }
        }   
        public static void CS_Cmd_SaveRestorePoint()
        {
            Console.WriteLine();
            Console.Write("Enter Restore Point Name: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Make Backup Of Home Address: ");
            string backup = Console.ReadLine().Trim().ToLower();
            CS_API_SaveRestorePoint(name,backup);
        }


        public static void CS_API_LoadRestorePoint(string name)
        {
            if (Directory.Exists(Address))
            {
                if (name != "")
                {
                    if (File.Exists(Address + name))
                    {
                        if (name.EndsWith(".crp"))
                        {
                            int a = Kernel.RandomNumberGeneratorSystem(100000, 999999);
                            string name_without_crp = name.Replace(".crp", "");
                            string work_address1 = Address + name_without_crp + a.ToString() + ".zip";
                            string work_address = Address + name_without_crp + a.ToString() + @"\";
                            try
                            {
                                File.Copy(Address + name, work_address1);
                                ZipFile.ExtractToDirectory(work_address1, work_address);
                                File.Delete(work_address1);
                                string[] files_in_work_address = Directory.GetFiles(work_address);
                                string[] files_name_in_work_address = files_in_work_address.Select(Path.GetFileName).ToArray();
                                int count = 0;

                                foreach (var item in Restore_Points_Parts)
                                {
                                    if (files_name_in_work_address.Contains(item))
                                    {
                                        count++;
                                    }
                                }
                                if (count == Restore_Points_Parts.Length)
                                {
                                    if (CS_RestorePointCompatibilityCheck(work_address) == true)
                                    {
                                        try
                                        {
                                            List<string> reg_in_file = new List<string>();
                                            reg_in_file.AddRange(File.ReadAllLines(work_address + "reg"));
                                            if (reg_in_file.Count == Registry_List.Length)
                                            {
                                                Registry.Registry_Create();
                                                for (int i = 0; i < reg_in_file.Count; i++)
                                                {
                                                    Registry.Registry_Add(Registry_List[i], reg_in_file[i]);
                                                }
                                                Kernel.RemoveReadOnly(breakrc_Address);
                                                File.Delete(breakrc_Address);
                                                File.Copy(work_address + "breakrc.tch", breakrc_Address);
                                                Kernel.RemoveReadOnly(Core_Address + "error.txt");
                                                File.Delete(Core_Address + "error.txt");
                                                File.Copy(work_address + "error", Core_Address + "error.txt");
                                                Kernel.RemoveReadOnly(Core_Address + "history.txt");
                                                File.Delete(Core_Address + "history.txt");
                                                File.Copy(work_address + "saved_history", Core_Address + "history.txt");
                                                if (IsFileSizeValid(work_address + "history", 1))
                                                {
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
                                                }
                                                else
                                                {
                                                    History.Clear();
                                                }

                                                if (Directory.Exists(Default_Address + @"Backup\")) { }
                                                else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
                                                Kernel.RemoveReadOnly(work_address + "main.zip");
                                                if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                else
                                                {
                                                    string extract = (work_address + "main.zip").Replace(".zip", "");
                                                    ZipFile.ExtractToDirectory(work_address + "main.zip", extract);
                                                    Directory.Move(work_address + @"main\", Default_Address + @"Backup\Home" + a + @"\");
                                                }

                                                if (IsFileSizeValid(work_address + "result", 1))
                                                {
                                                    Result = File.ReadAllText(work_address + "result");
                                                }
                                                else
                                                {
                                                    Result = "";
                                                }
                                                DateTime time;
                                                if (IsFileSizeValid(work_address + "time", 0.1))
                                                {
                                                    time = Convert.ToDateTime(File.ReadAllText(work_address + "time"));
                                                }
                                                else
                                                {
                                                    time = DateTime.Now;
                                                }
                                                string ver = Patch_Version;
                                                if (IsFileSizeValid(work_address + "ver", 0.1))
                                                {
                                                    ver = File.ReadAllText(work_address + "ver");
                                                }
                                                else
                                                {

                                                    ver = Patch_Version;
                                                }
                                                if (ver.Length == 2)
                                                {
                                                    Console.WriteLine();
                                                    Console.WriteLine("Your Restore Point Is Loaded.");
                                                    Console.WriteLine("Restore Point Time: " + time);
                                                    Console.WriteLine("Restore Point Patch Version: " + ver);
                                                    Console.WriteLine();
                                                    if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                    else
                                                    {
                                                        ZipFile.CreateFromDirectory(work_address, Default_Address + @"Backup\Home" + a + @"\" + name);
                                                    }
                                                    if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                    else
                                                    {
                                                        Kernel.SafeDeleteDirectory(Home_Address);
                                                        Directory.Move(Default_Address + @"Backup\Home" + a + @"\", Home_Address);
                                                    }
                                                    if (Directory.Exists(work_address))
                                                    {
                                                        Kernel.SafeDeleteDirectory(work_address);
                                                    }

                                                    Registry.Registry_OneTimeLoad();
                                                    Registry.Registry_Load();
                                                }
                                                else
                                                {
                                                    Error.RestorePointBroken();
                                                    Kernel.SafeDeleteDirectory(work_address);
                                                }
                                            }
                                            else
                                            {
                                                Error.RestorePointBroken();
                                                Kernel.SafeDeleteDirectory(work_address);
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Error.RestorePointBroken();
                                            if (Directory.Exists(work_address))
                                            {
                                                Kernel.SafeDeleteDirectory(work_address);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Error.RestorePointNotCompatible();
                                        Kernel.SafeDeleteDirectory(work_address);
                                    }
                                }
                                else
                                {
                                    Error.RestorePointBroken();
                                    Kernel.SafeDeleteDirectory(work_address);
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Error.RestorePointBroken();
                                Kernel.SafeDeleteDirectory(work_address);
                            }
                            catch(InvalidDataException)
                            {
                                Error.RestorePointBroken();
                                if (File.Exists(work_address1))
                                {
                                    RemoveReadOnly(work_address1);
                                    File.Delete(work_address1);
                                }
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
                Error.AddressNotFound();
            }
        }
        public static void CS_API_SaveRestorePoint(string name, string backup)
        {
            if (Directory.Exists(Address))
            {
                Console.WriteLine();
                int a = Kernel.RandomNumberGeneratorSystem(100000, 999999);
                string address = Default_Address + a.ToString() + @"\";
                try
                {
                    if (name.Replace(".crp", "") != "")
                    {
                        if (name.EndsWith(".crp")) { name = name.Replace(".crp", ""); }
                        if (File.Exists(Address + name + ".crp") || Directory.Exists(address))
                        {
                            Error.FileWithSameName();
                        }
                        else
                        {
                            Directory.CreateDirectory(address);
                            File.WriteAllText(address + "reg", "");
                            foreach (var item in Registry_List)
                            {
                                File.AppendAllText(address + "reg", File.ReadAllText(Registry_Address + item) + "\n");
                            }
                            File.WriteAllText(address + "history", "");
                            foreach (var item in History)
                            {
                                File.AppendAllText(address + "history", item + "\n");
                            }
                            File.WriteAllText(address + "result", Result);
                            File.Copy(Core_Address + "error.txt", address + "error");
                            File.Copy(Core_Address + "history.txt", address + "saved_history");
                            File.WriteAllText(address + "time", DateTime.Now.ToLongTimeString());
                            File.WriteAllText(address + "ver", Patch_Version);
                            File.Copy(breakrc_Address, address + "breakrc.tch");
                            
                            switch (backup)
                            {
                                case "on":
                                case "1":
                                case "true":
                                case "t":
                                case "y":
                                case "yes":
                                    ZipFile.CreateFromDirectory(Home_Address, address + "main.zip");
                                    break;
                                default:
                                    File.WriteAllText(address + "main.zip", "no");
                                    break;
                            }

                            ZipFile.CreateFromDirectory(address, Address + name + ".crp");
                            Directory.Delete(address, true);
                            Console.WriteLine("Restore Point Create Successfully.");
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Error.PleaseEnterName();
                    }
                }
                catch (IOException)
                {
                    Error.EnterFilenameNotDirectory();
                    Directory.Delete(address, true);
                }
                catch(NotSupportedException)
                {
                    Error.NamingProblem();
                    Directory.Delete(address, true);
                }
                catch (ArgumentException)
                {
                    Error.NamingProblem();
                    Directory.Delete(address, true);
                }
                catch (OutOfMemoryException)
                {
                    Error.FileIsSoBig();
                    Directory.Delete(address, true);
                }
                catch (OverflowException)
                {
                    Error.FileIsSoBig();
                    Directory.Delete(address, true);
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void CS_API_Backup(string name)
        {
            if (Directory.Exists(Default_Address + @"Backup\")) { }
            else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
            if (name.Replace(".bak", "") != "")
            {
                try
                {
                    if (Directory.Exists(Default_Address + @"Backup\")) { }
                    else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
                    if (File.Exists(Default_Address + @"Backup\" + name + ".bak"))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        ZipFile.CreateFromDirectory(Home_Address, Default_Address + @"Backup\" + name + ".bak");
                        Console.WriteLine(@"Backup Compeleted Successfully, Saved On {0}Backup\{1}.bak Address.", Default_Address, name);
                        Console.WriteLine();
                    }
                }
                catch (IOException)
                {
                    Error.EnterFilenameNotDirectory();
                }
                catch (UnauthorizedAccessException)
                {
                    Error.FolderWithSameName();
                }
                catch(NotSupportedException)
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
            else
            {
                Error.PleaseEnterName();
            }
        }
        public static void CS_API_RestoreBackup(string name, string address)
        {
            if (Directory.Exists(Default_Address + @"Backup\")) { }
            else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
            if (name != "")
            {
                if (File.Exists(address + name))
                {
                    string name_withzip = name.Replace(".bak", ".zip");
                    if (File.Exists(address + name_withzip))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        File.Move(address + name, address + name_withzip);
                        string extract = (address + name_withzip).Replace(".zip", "");
                        try
                        {
                            ZipFile.ExtractToDirectory(address + name_withzip, extract);
                            Kernel.SafeDeleteDirectory(Home_Address);
                            Directory.Move(extract, Home_Address);
                            File.Move(address + name_withzip, address + name);
                            Console.WriteLine("Backup Restored Successfully.");
                            Console.WriteLine();
                        }
                        catch (InvalidDataException)
                        {
                            Error.BackupIsBroken();
                            if (File.Exists(address + name_withzip))
                            {
                                RemoveReadOnly(address + name_withzip);
                                File.Delete(address + name_withzip);
                            }
                        }
                    }
                }
                else
                {
                    Error.BackupNotFound();
                }
            }
            else
            {
                Error.PleaseEnterName();
                Console.WriteLine();
            }
        }
        public static void CS_ShowError()
        {
            if (File.Exists(Core_Address + "error.txt") == true)
            {
                try
                {
                    if (IsFileSizeValid(Core_Address + "error.txt", 2))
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
                        Error.FileIsSoBig();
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
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error History Not Found.");
            }
            Console.WriteLine();
        }
        public static void CS_ShowHistory()
        {
            if (File.Exists(Core_Address + "history.txt") == true)
            {
                try
                {
                    if (IsFileSizeValid(Core_Address + "history.txt", 1))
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
                        Error.FileIsSoBig(); 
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
            else
            {
                Console.WriteLine();
                Console.WriteLine("Saved History Not Found.");
            }
            Console.WriteLine();
        }
        public static void CS_ShowScriptSecurity()
        {
            if (Directory.Exists(Address))
            {
                Console.WriteLine();
                Console.WriteLine("Path: " + CludeCoreOS.Kernel.Address);
                Console.WriteLine();
                string[] files = Directory.GetFiles(CludeCoreOS.Kernel.Address);
                if (files.Length == 0)
                {
                    Console.WriteLine("No Script File Find In Address: " + Address);
                }
                else
                {
                    string output = "";
                    foreach (var file in files)
                    {
                        if (file.EndsWith(".tch") == false) { }
                        else
                        {
                            if (file.EndsWith(".tch"))
                            {
                                output = Torch.Security.Torch_SecurityScan(file, false);
                            }
                            string[] arg = output.Split('|');
                            int securityLevel = Convert.ToInt32(arg[0]);
                            string result_text = " This File Can Be Dangerous Because: Can " + arg[1];
                            if (securityLevel >= 1)
                            {
                                if (securityLevel == 1)
                                {
                                    switch (ColorCH)
                                    {
                                        case "yellow":
                                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                                            break;
                                        default:
                                            Console.ForegroundColor = ConsoleColor.Yellow;
                                            break;
                                    }
                                }
                                if (securityLevel == 2 || securityLevel == 3)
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
                                }
                                if (securityLevel >= 4)
                                {
                                    switch (ColorCH)
                                    {
                                        case "darkred":
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            break;
                                        default:
                                            Console.ForegroundColor = ConsoleColor.DarkRed;
                                            break;
                                    }
                                }
                                Console.Write(Path.GetFileName(file));
                                Console.ForegroundColor = ConsoleColor.White;
                                int index = result_text.Trim().LastIndexOf(",");
                                result_text = result_text.Remove(index + 1);
                                result_text += ".";
                                string space = "";
                                for (int i = 0; i < 10 - Path.GetFileName(file).Length; i++)
                                {
                                    space += " ";
                                }
                                Console.Write("{0}|{1}", space, result_text);
                                Console.WriteLine();
                            }
                            else
                            {
                                switch (ColorCH)
                                {
                                    case "green":
                                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                }
                                Console.Write(Path.GetFileName(file));
                                string space = "";
                                for (int i = 0; i < 10 - Path.GetFileName(file).Length; i++)
                                {
                                    space += " ";
                                }
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write("{0}| This File Is Safe.", space);
                                Console.WriteLine();
                            }
                        }
                    }
                }
                Console.WriteLine();
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        private static void CS_Switch_HSM(string mode)
        {
            Registry.Registry_Create();
            switch (mode)
            {
                case "on":
                    Registry.Registry_Add("high_security", "on");
                    Console.WriteLine("High Security Mode Is Turned On.");
                    break;
                case "off":
                    Registry.Registry_Add("high_security", "off");
                    Console.WriteLine("High Security Mode Is Turned Off.");
                    break;
            }
            Console.WriteLine();
            Registry.Registry_Load();
        }


        public static void RealTime_Protection(string error_text)
        {
            Console.ResetColor();
            Console.WriteLine();
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            if (History.Max() == null)
            {
                Console.WriteLine("Error Not Supported, Last Command(?), Time: {0}, Info: {1}", DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Supported, Last Command(?), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + "\n" + "\n");
            }
            else
            {
                Console.WriteLine("Error Not Supported, Last Command({0}), Time: {1}, Info: {2}", History.Max(), DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Supported, Last Command(" + History.Max() + "), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + "\n" + "\n");
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("Press Any Key To Reboot.");
            Console.WriteLine("Press '1' To Reset Registry To Default Value And Reboot.");
            Console.WriteLine("Press '2' To Reset Startup File And Reboot.");
            Console.WriteLine("Press '3' To Reset Startup File And Registry To Default Value And Reboot.");
            string input = Console.ReadKey().Key.ToString().Trim();
            if (input == ConsoleKey.D1.ToString())
            {
                Registry.Registry_AllDefaultTool();
            }
            if (input == ConsoleKey.D2.ToString())
            {
                Kernel.RemoveReadOnly(breakrc_Address);
                File.Delete(breakrc_Address);
                File.WriteAllText(breakrc_Address, "");
            }
            if (input == ConsoleKey.D3.ToString())
            {
                Registry.Registry_AllDefaultTool();
                Kernel.RemoveReadOnly(breakrc_Address);
                File.Delete(breakrc_Address);
                File.WriteAllText(breakrc_Address, "");
            }
            Kernel.Reboot();
        }
        public static void RealTime_Scan_Repair()
        {
            if (!Directory.Exists(Default_Address)) { Security.Repair(Default_Address); }
            if (!Directory.Exists(Home_Address)) { Security.Repair(Home_Address); }
            if (!Directory.Exists(Core_Address)) { Security.Repair(Core_Address); }
            if (!File.Exists(breakrc_Address)) { Security.Repair(breakrc_Address); }
            if (!File.Exists(Core_Address + "error.txt")) { Security.Repair(Core_Address + "error.txt"); }
            if (!File.Exists(Core_Address + "history.txt")) { Security.Repair(Core_Address + "history.txt"); }
            Registry.Registry_Create();
        }
        public static bool CS_IsSpecialResources(string input)
        {
            if (input.EndsWith(@"\"))
            {
                DirectoryInfo info = new DirectoryInfo(input.Trim());
                if (info.FullName.EndsWith(@"\"))
                {
                    input = info.FullName;
                }
                else
                {
                    input = info.FullName + @"\";
                }
            }
            else
            {
                FileInfo info = new FileInfo(input.Trim());

                input = info.FullName;
            }

            int check = 0;
            if (string.Equals(input, Default_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Home_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, breakrc_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"error.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"history.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Registry_Address, StringComparison.OrdinalIgnoreCase)) { check++; }

            if (check == 0) { return false; }
            else { return true; }
        }
        private static bool CS_RestorePointCompatibilityCheck(string address)
        {
            bool output = false;
            if (IsFileSizeValid(address + "ver", 0.000002))
            {
                string ver = File.ReadAllText(address + "ver");
                string[] os_rp_ver = Kernel.RestorePoint_Compatibility_Version.Split('|');
                if (os_rp_ver.Length == 1)
                {
                    if (ver.Trim() == Kernel.RestorePoint_Compatibility_Version) { output = true; }
                    else { output = false; }
                }
                else
                {
                    foreach (var item in os_rp_ver)
                    {
                        if (ver.Trim() == item) { output = true; break; }
                        else { output = false; }
                    }
                }
                return output;
            }
            else
            {
                return false;
            }
        }
      

        // PROGRESS BAR CODE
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
    }
    public class Error 
    {
        private static void redcolor()
        {
            switch (Kernel.ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
        }
        public static void Command_Not_Found(string input)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" Break: '{0}' Not Found. Please Try 'Help'.", input.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void Command_Not_Found_Did_You_Mean(string input)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" Break: '{0}' Not Found.", input.Trim());
                Console.WriteLine(" Did You Mean: " + string.Join(", ", Shell.suggestions) + " ?");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void BadUsage(string command)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" Break: '{0}' Command Bad Usage!", command.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void SyntaxError()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" Break: Syntax Error!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ColorNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Color Not Found!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void PleaseSelectOption()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Please Select An Option!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void PleaseEnterOption()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Please Enter An Option!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void DirectoryAccess()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Access This Directory!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void DirectoryNotFound(string dir)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Directory '{0}' Not Found!", dir.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FileNotFound(string file)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: File '{0}' Not Found!", file.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void DriveNotFound(string drive)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Drive '{0}' Not Found!", drive.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FileWithSameName()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: There Is A File With The Same Name!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FolderWithSameName()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: There Is A Folder With The Same Name!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }       
        public static void CantRemoveDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Remove A Directory!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantEditDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Edit A Directory!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantRemoveFile()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Remove A File!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void DirectoryIsNotEmpty(string dirname)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Remove Directory '{0}' Because Is Not Empty!", dirname);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantCopyDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Copy A Directory!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }          
        public static void EnterNumber()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Please Enter Number!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void EnterDate()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Please Enter Date!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void NumberNotLimited()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Number Not Limited!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void SomethingWrong(string command)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Something Wrong In '{0}'!", command);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantFindApp(string appname)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Find App '{0}' To Run!", appname);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FormatNotSupported()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Format Not Supported!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void PingError(string sitename)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Ping '{0}' Site!", sitename);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void VersionNotFound(string command)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Version For Command '{0}' Not Found!", command);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void HelpNotFound(string command)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Command '{0}' Not Found.", command);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void AddressNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Address Not Found!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantRemoveThisFile()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Remove!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantRemoveThisDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Remove!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantRenameThisFile()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Rename!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantRenameThisDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Rename!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantMoveThisFile()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Move!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CSCantMoveThisDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Move!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ZipAlreadyExists()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Zip Already Exists!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void RegistryNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Registry Not Found!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FileIsEmpty(string filename)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: File '{0}' Is Empty!", filename);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ResultIsEmpty()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Result Is Empty!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ProcessNotFound(string pid)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: No Process Found With PID {0}!", pid);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FileIsSoBig()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: File Size Is So Big!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void PleaseEnterName()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Please Enter Name!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }         
        public static void RestorePointNotCompatible()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Restore Point Is Not Compatible With Patch {0}!", Kernel.Patch_Version);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void RestorePointBroken()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Restore Point Is Broken!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void HighSecurityIsOn()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: This Feature In Not Available Because High Security Mode Is On!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void NotEnoughMemory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Not Enough Memory To Do Process!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ResourceDeleted()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Resource Is Deleted And Cant Move!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantMoveFolderInSameFolder()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Move Folder Into Same Folder!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void BackupNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(@" CludeCore: Backup Not Found!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CommandNotSupportedInLoop(string command)
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(@" CludeCore: Command '{0}' Not Supported In Loop!", command.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void RegistryIsBroken()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Registry File Is Broken!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void NoExportedFileFound(string address)
        {           
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(@" CludeCore: No Exported File Found In Address '{0}'!", address.Trim());
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void ScriptHighSecurityError(string result_text)
        {           
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.Write(" CludeCore: Cant Load This Torch File When High Security Mode Is On Because This File Is Dangerous: Can "+result_text);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.WriteLine();
            }
        }
        public static void EnterFilenameNotDirectory()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Enter Filename Not Directory!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void NamingProblem()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Naming Problem, Try Another Name!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void HashFileNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Orginal File For Scan Not Found In Address '{0}'!",Kernel.Address);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void LoopIsTerminateBecauseItertion()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Loop Process Is Terminated Because It Reached Max Itertions!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void LoopIsTerminateToPreventInfinite()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Loop Process Is Terminated To Prevent Infinite Loop!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void RandomOnlyNumberOptionWorkForRange()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Only Number Option Work With Ranged Arg, Cant Mix Options!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantKillThisProcess()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: This Process Is Protected By System And Cannot Be Kill!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantSolveThisMathFunction()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Solve This Math Function!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void FileIsReadOnly()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Edit This File Because Its ReadOnly!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void CantRemoveReadOnlyFile()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Cant Remove ReadOnly File!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void BrixCantRunReadOnlyScripts()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Brix Cant Run ReadOnly Scripts!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void OptionNotFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Option Not Found!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void OptionBadUsage()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Option Bad Usage!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void BackupIsBroken()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Backup Is Broken!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void InvalidLink()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: Invalid Link!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
        public static void NoBrowserFound()
        {
            if (Kernel.error_show_switch == "on")
            {
                redcolor();
                Console.WriteLine(" CludeCore: No Browser Found In This System!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
        }
    }
}

