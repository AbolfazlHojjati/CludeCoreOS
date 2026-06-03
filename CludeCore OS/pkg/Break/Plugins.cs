using System;
using System.IO;

namespace Break_Language
{
    class Plugins : CludeCoreOS.Kernel
    {

        public static void Break_Theme(double length, string[] break_text, string mode)
        {
            string for_result = "";
            int i;
            if (mode == "brix") { i = 1; } else { i = 0; }
            for (i = i; i < length; i++)
            {
                if (mode == "read") { }
                else
                {
                    switch (ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    Console.Write("{0}: ", i);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #region color
                if (break_text[i].StartsWith("color|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("color");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.line
                if (break_text[i].StartsWith("echo.line|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("echo.line");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.write
                if (break_text[i].StartsWith("echo.write|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("echo.write");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.empty
                if (break_text[i].StartsWith("echo.empty"))
                {
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.WriteLine("echo.empty");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region sleep
                if (break_text[i].StartsWith("sleep|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("sleep");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region open.link
                if (break_text[i].StartsWith("open.link|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("open.link");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region open.app
                if (break_text[i].StartsWith("open.app|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("open.app");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region end
                if (break_text[i].StartsWith("end"))
                {
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.WriteLine("end");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region command
                if (break_text[i].StartsWith("command|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("command");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region comments
                if (break_text[i].StartsWith("#"))
                {
                    switch (ColorCH)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    Console.WriteLine(break_text[i]);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region loop
                if (break_text[i].StartsWith("loop|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("loop");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[6]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.line
                if (break_text[i].StartsWith("draw|line|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[6]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.line.random
                if (break_text[i].StartsWith("draw|line.random|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("line.random");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.circle
                if (break_text[i].StartsWith("draw|circle|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                if (break_text[i].StartsWith("color|") == false && break_text[i].StartsWith("echo.line|") == false && break_text[i].StartsWith("echo.write|") == false && break_text[i].StartsWith("echo.empty") == false && break_text[i].StartsWith("sleep|") == false && break_text[i].StartsWith("open.link|") == false && break_text[i].StartsWith("open.app|") == false && break_text[i].StartsWith("end") == false && break_text[i].StartsWith("command|") == false && break_text[i].StartsWith("loop|") == false && break_text[i].StartsWith("#") == false && break_text[i].StartsWith("draw|line|") == false && break_text[i].StartsWith("draw|line.random|") == false && break_text[i].StartsWith("draw|circle|") == false)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine(break_text[i]);
                }
                for_result += break_text[i] + Environment.NewLine;
            }
            Result = for_result;
        }
        public static void Break_Language_Edit()
        {
            Break_Language.Code.Break();
        }
        public static void Break_Language_Load(string filename)
        {
            filename = filename.Trim();
            if (File.Exists(Address + filename))
            {
                if (filename.EndsWith(".brk"))
                {
                    if (high_security_switch == "on")
                    {
                        string scan = Break_Language.Security.Break_SecurityScan(filename);
                        string[] parts = scan.Split('|');
                        int securityLevel = Convert.ToInt32(parts[0]);
                        if (securityLevel == 0)
                        {
                            Break_Language.RunTimeEnvironment.Load(filename);
                        }
                        else 
                        {
                            string result_text = "";
                            result_text = parts[1].Trim();
                            int index = result_text.Trim().LastIndexOf(",");
                            result_text = result_text.Remove(index);
                            result_text += ".";
                            switch (ColorCH)
                            {
                                case "red":
                                    Console.ForegroundColor = ConsoleColor.DarkRed;
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    break;
                            }
                            Console.Write(" CludeCore: Cant Load This Break File When High Security Mode Is On Because This File Is Dangerous: Can " + result_text);
                            Console.WriteLine();
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }
                    else
                    {
                        Break_Language.RunTimeEnvironment.Load(filename);
                    }
                }
                else
                {
                    CludeCoreOS.Error.FormatNotSupported();
                }

            }
            else
            {
                CludeCoreOS.Error.FileNotFound(filename);
            }
        }
    }
}
