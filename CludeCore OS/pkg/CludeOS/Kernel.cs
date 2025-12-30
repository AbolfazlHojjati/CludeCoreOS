using System;
using Shell;       //Break Shell
using Helps;       //Help,MoreHelps
using Home_Clear;  //Home,Clear
using ShortCut;    //ShortCut
using Security;    //CS Security
using Version_Info;//Vereion,Version Note
using Error;       //Errors,Did
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Diagnostics;

using CludeCoreOS;

namespace CludeOS_Alpha
{
    public class Kernel : Commands
    {
        public static void CludeOS()
        {
            //Booting Clude OS Code.		   
            Kernel Bios = new Kernel();
            CludeCoreOS.Security.RealTime_Scan_Repair();
            if (Directory.Exists(storage_address)) { } else { Directory.CreateDirectory(storage_address); }
            Bios.Boot();
        }
    }
}

//case\short\proposal\help\helpcase\did\folder\reboot\ver var\ver code\ver case\
public class Commands
{
    public void Boot() { Security.CS.Security(); }
    public static List<string> history = new List<string>();
    public static List<string> note = new List<string>();
    public static ushort count = 0;
    public static sbyte botCheck = 0;
    public static string storage_address = CludeCoreOS.Kernel.CludeOS_Address;
    public static string Shell_Prompt { get; set; } = "  > ";
    public static string tag_text;
    public static ushort note_name = 0;
    public static string colorCH = "white";
    public static string prompt_color = "white";
    public static string CludeOS_Version = "2.5";
    public static string Patch_Version = "6.5";
    public static string Shell_Version = "3.1";
    public static string Security_Version = "1.3.2";
   

    public static void Time()
    {
        ++count;
        history.Add(" -Time");
        Console.WriteLine();
        string hour = Convert.ToString(DateTime.Now.Hour);
        string minute = Convert.ToString(DateTime.Now.Minute);
        string second = Convert.ToString(DateTime.Now.Second);
        string time = hour + ":" + minute + ":" + second;
        Console.WriteLine(" Time: " + time);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Date()
    {
        ++count;
        history.Add(" -Date");
        Console.WriteLine();
        int Day = DateTime.Now.Day;
        int Month = DateTime.Now.Month;
        Console.WriteLine(" Date: " + DateTime.Now.ToLongDateString() + "/" + Month + "/" + Day);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Invalid()
    {
        switch (colorCH)
        {
            case "red":
                Console.ForegroundColor = ConsoleColor.DarkRed;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
        }
        Random rnd = new Random();
        byte n = Convert.ToByte(rnd.Next(3));
        switch (n)
        {
            case 0:
            case 1:
                Console.Write(" Command Not Found. Please Try 'Help'.");
                break;
            case 2:
                Console.Write(" Bad Command. Please Try 'Help'.");
                break;
        }
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Shell.Shell.Break();
    }
    public static void Hello()
    {
        ++count;
        history.Add(" -Hello");
        Console.WriteLine();
        Console.WriteLine(" Hello World!");
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Echo()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        Commands.Random_Color_Sys();
        switch (text)
        {            
            default:
                Console.WriteLine(" " + text);
                break;
            case "":
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(" ?");
                break;
        }
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkred()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkred":
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkRed;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_cyan()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "cyan":
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Cyan;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkyellow()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkyellow":
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkgray()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkmagenta()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkmagenta":
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkcyan()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkcyan":
                Console.ForegroundColor = ConsoleColor.Cyan;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_gray()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkblue()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkblue":
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_white()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" " + text);
        Shell.Shell.Break();
    }
    public static void echo_green()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "green":
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Green;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Math_Command()
    {
        ++count;
        history.Add(" -Math");
        Console.WriteLine();
        Console.Write(" Enter Math Mode(32,64,128): ");
        string bit = Console.ReadLine().Trim().ToLower();
        switch (bit)
        {
            case "32":
            case "32bit":
            case "32 bit":
            case "32_bit":
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.Write(" Enter Number A: ");
                float AA;
                bool flag5 = float.TryParse(Console.ReadLine(), out AA);
                if (flag5 == true)
                {
                    Console.WriteLine();
                    Console.Write(" Enter Number B: ");
                    float BB;
                    bool flag6 = float.TryParse(Console.ReadLine(), out BB);
                    if (flag6 == true)
                    {
                        float sum = AA + BB;
                        float multi = AA * BB;
                        float minus1 = AA - BB;
                        float minus2 = BB - AA;
                        float div1 = AA / BB;
                        float div2 = BB / AA;
                        Console.WriteLine();
                        Console.WriteLine(" (A+B) = " + sum);
                        Console.WriteLine();
                        Console.WriteLine(" (A-B) = " + minus1);
                        Console.WriteLine();
                        Console.WriteLine(" (B-A) = " + minus2);
                        Console.WriteLine();
                        Console.WriteLine(" (A*B) = " + multi);
                        Console.WriteLine();
                        Console.WriteLine(" (A/B) = " + div1);
                        Console.WriteLine();
                        Console.WriteLine(" (B/A) = " + div2);
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Errors.error_TypeNumber();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                break;
            case "64":
            case "64bit":
            case "64 bit":
            case "64_bit":
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.Write(" Enter Number A: ");
                double a;
                bool flag1 = double.TryParse(Console.ReadLine(), out a);
                if (flag1 == true)
                {
                    Console.WriteLine();
                    Console.Write(" Enter Number B: ");
                    double b;
                    bool flag2 = double.TryParse(Console.ReadLine(), out b);
                    if (flag2 == true)
                    {
                        double sum = a + b;
                        double multi = a * b;
                        double minus1 = a - b;
                        double minus2 = b - a;
                        double div1 = a / b;
                        double div2 = b / a;
                        double aPOWERb = Math.Pow(a, b);
                        double bPOWERa = Math.Pow(b, a);
                        Console.WriteLine();
                        Console.WriteLine(" (A+B) = " + sum);
                        Console.WriteLine();
                        Console.WriteLine(" (A-B) = " + minus1);
                        Console.WriteLine();
                        Console.WriteLine(" (B-A) = " + minus2);
                        Console.WriteLine();
                        Console.WriteLine(" (A*B) = " + multi);
                        Console.WriteLine();
                        Console.WriteLine(" (A/B) = " + div1);
                        Console.WriteLine();
                        Console.WriteLine(" (B/A) = " + div2);
                        Console.WriteLine();
                        Console.WriteLine(" (A Power B) = " + aPOWERb);
                        Console.WriteLine();
                        Console.WriteLine(" (B Power A) = " + bPOWERa);
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Errors.error_TypeNumber();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                break;
            case "128":
            case "128bit":
            case "128 bit":
            case "128_bit":
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.Write(" Enter Number A: ");
                decimal A;
                bool flag3 = decimal.TryParse(Console.ReadLine(), out A);
                if (flag3 == true)
                {
                    Console.WriteLine();
                    Console.Write(" Enter Number B: ");
                    decimal B;
                    bool flag4 = decimal.TryParse(Console.ReadLine(), out B);
                    if (flag4 == true)
                    {
                        decimal sum = A + B;
                        decimal multi = A * B;
                        decimal minus1 = A - B;
                        decimal minus2 = B - A;
                        decimal div1 = A / B;
                        decimal div2 = B / A;
                        Console.WriteLine();
                        Console.WriteLine(" (A+B) = " + sum);
                        Console.WriteLine();
                        Console.WriteLine(" (A-B) = " + minus1);
                        Console.WriteLine();
                        Console.WriteLine(" (B-A) = " + minus2);
                        Console.WriteLine();
                        Console.WriteLine(" (A*B) = " + multi);
                        Console.WriteLine();
                        Console.WriteLine(" (A/B) = " + div1);
                        Console.WriteLine();
                        Console.WriteLine(" (B/A) = " + div2);
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Errors.error_TypeNumber();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Math_Plus()
    {
        ++count;
        history.Add(" -Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double sum = a + b;
                Console.WriteLine();
                Console.WriteLine(" (A+B) = " + sum);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Math_Minus()
    {
        ++count;
        history.Add(" -Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double minus1 = a - b;
                double minus2 = b - a;
                Console.WriteLine();
                Console.WriteLine(" (A-B) = " + minus1);
                Console.WriteLine();
                Console.WriteLine(" (B-A) = " + minus2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Math_Division()
    {
        ++count;
        history.Add(" -Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double div1 = a / b;
                double div2 = b / a;
                Console.WriteLine();
                Console.WriteLine(" (A/B) = " + div1);
                Console.WriteLine();
                Console.WriteLine(" (B/A) = " + div2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Math_Multiplication()
    {
        ++count;
        history.Add(" -Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double multi = a * b;
                Console.WriteLine();
                Console.WriteLine(" (A*B) = " + multi);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Math_Command_Power()
    {
        ++count;
        history.Add(" -Math");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double aPOWERb = Math.Pow(a, b);
                double bPOWERa = Math.Pow(b, a);
                Console.WriteLine();
                Console.WriteLine(" (A Power B) = " + aPOWERb);
                Console.WriteLine();
                Console.WriteLine(" (B Power A) = " + bPOWERa);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Odd()
    {
        ++count;
        history.Add(" -Odd/Even");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double o;
        bool flag = double.TryParse(Console.ReadLine(), out o);
        if (flag == true)
        {
            Console.WriteLine();
            if (o % 2 == 1)
            {
                Console.WriteLine(" This Is An Odd Number.");
            }
            else
            {
                Console.WriteLine(" This Is An Even Number.");
            }
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Average()
    {
        ++count;
        history.Add(" -Average");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        double a;
        Console.Write(" Enter Number A: ");
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            double b;
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                double avg1 = a + b;
                double avg2 = avg1 / 2;
                Console.WriteLine();
                Console.WriteLine(" Average = " + avg2);
                Console.ForegroundColor = ConsoleColor.White;
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Comparator()
    {
        ++count;
        history.Add(" -Comparator");
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                Console.WriteLine();
                if (a > b)
                {
                    Console.WriteLine(" ({0} > {1})", a, b);
                }
                if (b > a)
                {
                    Console.WriteLine(" ({0} > {1})", b, a);
                }
                if (a == b)
                {
                    Console.WriteLine(" ({0} = {1})", a, b);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Banner()
    {
        ++count;
        history.Add(" -Banner");
        Console.WriteLine(@"   ____ _           _       ___  ____");
        Console.WriteLine(@"  / ___| |_   _  __| | ___ / _ \/ ___|");
        Console.WriteLine(@" | |   | | | | |/ _` |/ _ \ | | \___ \");
        Console.WriteLine(@" | |___| | |_| | (_| |  __/ |_| |___)|");
        Console.WriteLine(@"  \____|_|\__,_|\__,_|\___|\___/|____/");
        Shell.Shell.Break();
    }
    public static void Letter()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" A-B-C-D-E-F-G-H-I-J-K-L-M-N-O-P-Q-R-S-T-U");
        Console.WriteLine(" V-W-X-Y-Z");
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Pause()
    {
        ++count;
        history.Add(" -Pause");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        byte a = 0;
        while (a == 0)
        {
            Console.Write(" Enter 'Key' To Continue: ");
            string key = Console.ReadLine().ToLower().Trim();
            switch (key)
            {
                case "key":
                    a++;
                    Shell.Shell.Break();
                    break;
                default:
                    Console.WriteLine();
                    break;
            }
        }
    }
    public static void Coin()
    {
        ++count;
        history.Add(" -Coin");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Random rnd = new Random();
        sbyte coin = Convert.ToSByte(rnd.Next(2));
        switch (coin)
        {
            case 0:
                Console.WriteLine(" Coin: Tails");
                break;
            case 1:
                Console.WriteLine(" Coin: Heads");
                break;
        }
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Bmi()
    {
        ++count;
        history.Add(" -Bmi");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        float gad;
        Console.Write(" Enter Height(cm): ");
        bool flag1 = float.TryParse(Console.ReadLine(), out gad);
        if (flag1 == true)
        {
            float vazn;
            Console.WriteLine();
            Console.Write(" Enter Weight(kg): ");
            bool flag2 = float.TryParse(Console.ReadLine(), out vazn);
            if (flag2 == true)
            {
                float gad2 = gad / 100;
                float gad3 = gad2 * gad2;
                float bmiui = vazn / gad3;
                Console.WriteLine();
                Console.WriteLine(" BMI = " + bmiui);
                Console.WriteLine();
                if (bmiui < 18.5)
                    Console.WriteLine(" Low Weight");
                if (bmiui > 18.5)
                    if (bmiui < 24.9)
                        Console.WriteLine(" Normal Weight");
                if (bmiui > 25)
                    if (bmiui < 29.9)
                        Console.WriteLine(" High Weight");
                if (bmiui > 30)
                    if (bmiui < 34.9)
                        Console.WriteLine(" Fat");
                if (bmiui > 35)
                    Console.WriteLine(" Very Fat");
                Console.WriteLine();
                switch (colorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                Console.WriteLine(" -Low Weight      Bmi:       (<<18.5)");
                switch (colorCH)
                {
                    case "green":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                }
                Console.WriteLine(" -Normal Weight   Bmi:       (18.5-24.9)");
                switch (colorCH)
                {
                    case "yellow":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                }
                Console.WriteLine(" -Higt Weight     Bmi:       (25-29.9)");
                switch (colorCH)
                {
                    case "red":
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }
                Console.WriteLine(" -Fat             Bmi:       (30-34.9)");
                switch (colorCH)
                {
                    case "darkred":
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                }
                Console.WriteLine(" -Very Fat        Bmi:       (35>>)");
                Console.ForegroundColor = ConsoleColor.White;
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Dice()
    {
        ++count;
        history.Add(" -Dice");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Random rnd = new Random();
        byte n = Convert.ToByte(rnd.Next(6));
        switch (n)
        {
            case 0:
                Console.WriteLine(" Dice: [1]");
                break;
            case 1:
                Console.WriteLine(" Dice: [2]");
                break;
            case 2:
                Console.WriteLine(" Dice: [3]");
                break;
            case 3:
                Console.WriteLine(" Dice: [4]");
                break;
            case 4:
                Console.WriteLine(" Dice: [5]");
                break;
            case 5:
                Console.WriteLine(" Dice: [6]");
                break;
        }
        Shell.Shell.Break();
    }
    public static void Info()
    {
        ++count;
        history.Add(" -Info");
        Console.WriteLine();
        Console.WriteLine(" Clude Operating System Under The CLI");
        Console.WriteLine(" Without Need To Boot On System & Can Be ");
        Console.WriteLine(" Installed On Other OS Made On 17 July 2022");
        Console.WriteLine(" On C Sharp.");
        Console.WriteLine();
        Console.WriteLine(" (1) How To Use Clude OS: Enter 'Info.1'");
        Console.WriteLine(" (2) Whats a Helps:       Enter 'Info.2'");
        Console.WriteLine(" (3) How To Use Options:  Enter 'Info.3'");
        Console.WriteLine(" (4) Security Features:   Enter 'Info.4'");
        Console.WriteLine();
        Console.WriteLine(" Please Report Any Bugs To Us.");
        Console.WriteLine(" Email: cludeos.reports@gmail.com");
        Shell.Shell.Break();
    }
    public static void Info_1()
    {
        ++count;
        history.Add(" -Info");
        Console.WriteLine();
        Console.WriteLine(" How To Use Clude OS: ");
        Console.WriteLine();
        Console.WriteLine(" -To Execute Commands You Must Write Name");
        Console.WriteLine("  Of Command.");
        Console.WriteLine(" -If You Dont Know Names Of Commands You ");
        Console.WriteLine("  Can See All Commands With The 'Help'");
        Console.WriteLine("  Command.");
        Console.WriteLine(" -If You Write Commands Incorrectly No ");
        Console.WriteLine("  Command Will Be Executed.");
        Shell.Shell.Break();
    }
    public static void Info_2()
    {
        ++count;
        history.Add(" -Info");
        Console.WriteLine();
        Console.WriteLine(" Whats a Helps:");
        Console.WriteLine();
        Console.WriteLine(" -Enter 'Help' Command To Show Name Of All");
        Console.WriteLine("  Commands.");
        Console.WriteLine(" -Enter Help[.Command] To Show More about");
        Console.WriteLine("  Command.");
        Console.WriteLine(" --Example: Help.Time = Helps About Time.");
        Shell.Shell.Break();
    }
    public static void Info_3()
    {
        ++count;
        history.Add(" -Info");
        Console.WriteLine();
        Console.WriteLine(" How To Use Options:");
        Console.WriteLine();
        Console.WriteLine(" -Options Are For Using a Specific Part");
        Console.WriteLine("  Of Commands.");
        Console.WriteLine(" -To Use Options You Must Enter Name of");
        Console.WriteLine("  Command & Then Name Of Option.");
        Console.WriteLine(" --Example: Date.Year = Only Show Year.");
        Console.WriteLine(" -There Are 2 Ways To Find Out What ");
        Console.WriteLine("  Commands Have Options.");
        Console.WriteLine(" -First Method: In Help Command Those With");
        Console.WriteLine("  a Plus Sign.");
        Console.WriteLine(" -Second Method: Enter Help[.Command] Those");
        Console.WriteLine("  Who Have Options You Can See Their");
        Console.WriteLine("  Options.");
        Shell.Shell.Break();
    }
    public static void Info_4()
    {
        ++count;
        history.Add(" -Info");
        Console.WriteLine();
        Console.WriteLine(" Security Features:");
        Console.WriteLine();
        Console.WriteLine(" 1: All Information Will Deleted After ");
        Console.WriteLine("    Exit.");
        Console.WriteLine(" 2: Security System To Enter Clude OS.");
        Console.WriteLine(" 3: File Command Does All It Work In ");
        Console.WriteLine("    Private Folder & No Access To Your ");
        Console.WriteLine("    Personal Data.");
        Console.WriteLine(" 4: NotePad Command Work On Clude OS Ram & ");
        Console.WriteLine("    Not Save Data To Your Personal Data.");
        Shell.Shell.Break();
    }
    public static void ShortcutOpened()
    {
        ++count;
        history.Add(" -ShortCut");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(" You Now In ShortCut!");
        Console.ForegroundColor = ConsoleColor.White;
        ShortCut.ShortCut.Shortcut();
    }
    public static void Math_Power()
    {
        ++count;
        history.Add(" -Math Power");
        Console.WriteLine();
        double a;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Number: ");
        bool flag = double.TryParse(Console.ReadLine(), out a);
        if (flag == true)
        {
            double a2 = Math.Pow(a, 2);
            double a3 = Math.Pow(a, 3);
            double a4 = Math.Pow(a, 4);
            double a5 = Math.Pow(a, 5);
            double a6 = Math.Pow(a, 6);
            double a7 = Math.Pow(a, 7);
            double a8 = Math.Pow(a, 8);
            double a9 = Math.Pow(a, 9);
            double a10 = Math.Pow(a, 10);
            Console.WriteLine();
            Console.WriteLine(" Power 2 = " + a2);
            Console.WriteLine(" Power 3 = " + a3);
            Console.WriteLine(" Power 4 = " + a4);
            Console.WriteLine(" Power 5 = " + a5);
            Console.WriteLine(" Power 6 = " + a6);
            Console.WriteLine(" Power 7 = " + a7);
            Console.WriteLine(" Power 8 = " + a8);
            Console.WriteLine(" Power 9 = " + a9);
            Console.WriteLine(" Power 10 = " + a10);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Big_To_Small()
    {
        ++count;
        history.Add(" -Big To Small/Small To Big");
        Console.WriteLine();
        Console.Write(" Enter Number A: ");
        double a;
        bool flag1 = double.TryParse(Console.ReadLine(), out a);
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Number B: ");
            double b;
            bool flag2 = double.TryParse(Console.ReadLine(), out b);
            if (flag2 == true)
            {
                Console.WriteLine();
                Console.Write(" Enter Number C: ");
                double c;
                bool flag3 = double.TryParse(Console.ReadLine(), out c);
                if (flag3 == true)
                {
                    Console.WriteLine();
                    if (a == b && b == c)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, b, c);
                    }
                    if (a == b && b > c)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, b, c);
                    }
                    if (a == b && b < c)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", c, a, b);
                    }
                    if (a == c && b > a)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", b, a, c);
                    }
                    if (a == c && b < a)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, c, b);
                    }
                    if (b == c && a > b)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, b, c);
                    }
                    if (b == c && a < b)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", b, c, a);
                    }
                    if (a > b && b > c)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, b, c);
                    }
                    if (b > a && a > c)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", b, a, c);
                    }
                    if (c > b && b > a)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", c, b, a);
                    }
                    if (b > c && c > a)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", b, c, a);
                    }
                    if (a > c && c > b)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", a, c, b);
                    }
                    if (c > a && a > b)
                    {
                        Console.WriteLine(" Big > {0} & {1} & {2} < Small", c, a, b);
                    }
                    Shell.Shell.Break();
                }
                else
                {
                    Errors.error_TypeNumber();
                }
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Percen()
    {
        ++count;
        history.Add(" -Percen");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double p;
        bool flag = double.TryParse(Console.ReadLine(), out p);
        if (flag == true)
        {
            double a = 10 * p / 100;
            double aa = p - a;
            double b = 20 * p / 100;
            double bb = p - b;
            double c = 25 * p / 100;
            double cc = p - c;
            double d = 30 * p / 100;
            double dd = p - d;
            double e = 40 * p / 100;
            double ee = p - e;
            double f = 50 * p / 100;
            double ff = p - f;
            double h = 60 * p / 100;
            double hh = p - h;
            double i = 70 * p / 100;
            double ii = p - i;
            double g = 80 * p / 100;
            double gg = p - g;
            double k = 90 * p / 100;
            double kk = p - k;
            Console.WriteLine();
            Console.WriteLine(" 10% Is = {0}", a);
            Console.WriteLine(" * {0} - 10% = {1}", p, aa);
            Console.WriteLine(" 20% Is = {0}", b);
            Console.WriteLine(" * {0} - 20% = {1}", p, bb);
            Console.WriteLine(" 25% Is = {0}", c);
            Console.WriteLine(" * {0} - 25% = {1}", p, cc);
            Console.WriteLine(" 30% Is = {0}", d);
            Console.WriteLine(" * {0} - 30% = {1}", p, dd);
            Console.WriteLine(" 40% Is = {0}", e);
            Console.WriteLine(" * {0} - 40% = {1}", p, ee);
            Console.WriteLine(" 50% Is = {0}", f);
            Console.WriteLine(" * {0} - 50% = {1}", p, ff);
            Console.WriteLine(" 60% Is = {0}", h);
            Console.WriteLine(" * {0} - 60% = {1}", p, hh);
            Console.WriteLine(" 70% Is = {0}", i);
            Console.WriteLine(" * {0} - 70% = {1}", p, ii);
            Console.WriteLine(" 80% Is = {0}", g);
            Console.WriteLine(" * {0} - 80% = {1}", p, gg);
            Console.WriteLine(" 90% Is = {0}", k);
            Console.WriteLine(" * {0} - 90% = {1}", p, kk);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Multiplication()
    {
        ++count;
        history.Add(" -Multiplication");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double p;
        bool flag = double.TryParse(Console.ReadLine(), out p);
        if (flag == true)
        {
            double a = p * 2;
            double b = p * 3;
            double c = p * 4;
            double d = p * 5;
            double e = p * 6;
            double f = p * 7;
            double g = p * 8;
            double h = p * 9;
            double i = p * 10;
            double pp = p * 3.14;
            Console.WriteLine();
            Console.WriteLine(" ({0} * 2) = {1}", p, a);
            Console.WriteLine(" ({0} * 3) = {1}", p, b);
            Console.WriteLine(" ({0} * PI) = {1}", p, pp);
            Console.WriteLine(" ({0} * 4) = {1}", p, c);
            Console.WriteLine(" ({0} * 5) = {1}", p, d);
            Console.WriteLine(" ({0} * 6) = {1}", p, e);
            Console.WriteLine(" ({0} * 7) = {1}", p, f);
            Console.WriteLine(" ({0} * 8) = {1}", p, g);
            Console.WriteLine(" ({0} * 9) = {1}", p, h);
            Console.WriteLine(" ({0} * 10) = {1}", p, i);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Division()
    {
        ++count;
        history.Add(" -Division");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double p;
        bool flag = double.TryParse(Console.ReadLine(), out p);
        if (flag == true)
        {
            double a = p / 2;
            double b = p / 3;
            double c = p / 4;
            double d = p / 5;
            double e = p / 6;
            double f = p / 7;
            double g = p / 8;
            double h = p / 9;
            double i = p / 10;
            double pp = p / 3.14;
            Console.WriteLine();
            Console.WriteLine(" ({0} / 2) = {1}", p, a);
            Console.WriteLine(" ({0} / 3) = {1}", p, b);
            Console.WriteLine(" ({0} / PI) = {1}", p, pp);
            Console.WriteLine(" ({0} / 4) = {1}", p, c);
            Console.WriteLine(" ({0} / 5) = {1}", p, d);
            Console.WriteLine(" ({0} / 6) = {1}", p, e);
            Console.WriteLine(" ({0} / 7) = {1}", p, f);
            Console.WriteLine(" ({0} / 8) = {1}", p, g);
            Console.WriteLine(" ({0} / 9) = {1}", p, h);
            Console.WriteLine(" ({0} / 10) = {1}", p, i);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Timer()
    {
        ++count;
        history.Add(" -Timer");
        Console.WriteLine();
        double t;
        Console.Write(" Enter Time For Timer(s): ");
        bool flag = double.TryParse(Console.ReadLine(), out t);
        if (flag == true)
        {
            if (t < 1)
            {
                Errors.error_NumberNoLimite();
            }
            else
            {
                double i;
                Console.WriteLine();
                for (i = 1; i <= t; i++)
                {
                    string hour = Convert.ToString(DateTime.Now.Hour);
                    string minute = Convert.ToString(DateTime.Now.Minute);
                    string second = Convert.ToString(DateTime.Now.Second);
                    string timer = " " + hour + ":" + minute + ":" + second;
                    Console.WriteLine(timer);
                    Thread.Sleep(1000);
                    if (t == i)
                    {
                        Console.WriteLine(" Done.");
                        Shell.Shell.Break();
                    }
                }
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Random_Game()
    {
        ++count;
        history.Add(" -Random Game");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Random rnd = new Random();
        double n;
        Console.Write(" Enter Random Number: ");
        int a;
        bool op1 = int.TryParse(Console.ReadLine(), out a);
        if (a > 9999999)
        {
            Errors.error_NumberNoLimite();
        }
        if (op1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Random Number To: ");
            int b;
            bool op2 = int.TryParse(Console.ReadLine(), out b);
            if (b > 9999999)
            {
                Errors.error_NumberNoLimite();
            }
            if (op2 == true)
            {
                if (a < b)
                {
                    n = rnd.Next(a, b);
                }
                else
                {
                    n = rnd.Next(b, a);
                }
                Console.WriteLine();
                Console.Write(" Enter Number Between (" + a + " to " + b + "): ");
                double shans1;
                bool opo1 = double.TryParse(Console.ReadLine(), out shans1);
                if (opo1 == true)
                {
                    if (shans1 == n)
                    {
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine(" No.");
                        Console.WriteLine();
                        Console.Write(" Enter Number Between (" + a + " to " + b + "): ");
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                double shans2;
                bool opo2 = double.TryParse(Console.ReadLine(), out shans2);
                if (opo2 == true)
                {
                    if (shans2 == n)
                    {
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine(" No.");
                        Console.WriteLine();
                        Console.Write(" Enter Number Between (" + a + " to " + b + "): ");
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                double shans3;
                bool opo3 = double.TryParse(Console.ReadLine(), out shans3);
                if (opo3 == true)
                {
                    if (shans3 == n)
                    {
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine(" You Lose. Random Number is " + n);
                        Shell.Shell.Break();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Counter()
    {
        ++count;
        history.Add(" -Counter");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        int num = 0;
        int c = 99999999;
        Console.WriteLine(" Enter Any Key to Plus Number.");
        Console.WriteLine(" Enter Break to Exit.");
        for (int i = 1; i < c; i++)
        {
            Console.WriteLine();
            Console.Write(" Enter: ");
            var input = Console.ReadLine().ToLower().Trim();
            switch (input)
            {
                case "":
                default:
                    num += 1;
                    Console.WriteLine();
                    Console.WriteLine(" [{0}] ", num);
                    break;
                case "break":
                case "00":
                    c = 1;
                    Shell.Shell.Break();
                    break;
            }
        }
    }
    public static void Character()
    {
        ++count;
        history.Add(" -Character");
        Console.WriteLine();
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine();
        ushort n = Convert.ToUInt16(text.Length);
        Console.WriteLine();
        Console.WriteLine(" ({0}) Character.", n);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Rps()
    {
        ++count;
        history.Add(" -Rps");
        Random rnd = new Random();
        Console.WriteLine();
        Console.Write(" Enter(Rock-Paper-Scissors): ");
        string text = Console.ReadLine().ToLower().Trim();
        switch (text)
        {
            case "rock":
            case "r":
                byte a = Convert.ToByte(rnd.Next(3));
                switch (a)
                {
                    case 0:
                        Console.WriteLine();
                        Console.WriteLine("  *Paper");
                        Console.WriteLine();
                        Console.WriteLine(" You Lose.");
                        Shell.Shell.Break();
                        break;
                    case 1:
                        Console.WriteLine();
                        Console.WriteLine("  *Scissors");
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                        break;
                    case 2:
                        Console.WriteLine();
                        Console.WriteLine("  *Rock");
                        Console.WriteLine();
                        Console.WriteLine(" Draw.");
                        Shell.Shell.Break();
                        break;
                }
                break;
            case "paper":
            case "p":
                byte b = Convert.ToByte(rnd.Next(3));
                switch (b)
                {
                    case 0:
                        Console.WriteLine();
                        Console.WriteLine("  *Scissors");
                        Console.WriteLine();
                        Console.WriteLine(" You Lose.");
                        Shell.Shell.Break();
                        break;
                    case 1:
                        Console.WriteLine();
                        Console.WriteLine("  *Rock");
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                        break;
                    case 2:
                        Console.WriteLine();
                        Console.WriteLine("  *Paper");
                        Console.WriteLine();
                        Console.WriteLine(" Draw.");
                        Shell.Shell.Break();
                        break;
                }
                break;
            case "scissors":
            case "s":
                byte c = Convert.ToByte(rnd.Next(3));
                switch (c)
                {
                    case 0:
                        Console.WriteLine();
                        Console.WriteLine("  *Rock");
                        Console.WriteLine();
                        Console.WriteLine(" You Lose.");
                        Shell.Shell.Break();
                        break;
                    case 1:
                        Console.WriteLine();
                        Console.WriteLine("  *Paper");
                        Console.WriteLine();
                        Console.WriteLine(" You Win.");
                        Shell.Shell.Break();
                        break;
                    case 2:
                        Console.WriteLine();
                        Console.WriteLine("  *Scissors");
                        Console.WriteLine();
                        Console.WriteLine(" Draw.");
                        Shell.Shell.Break();
                        break;
                }
                break;
            default:
                Errors.error_DefaultText();
                break;
        }
    }
    public static void Rps_Scissors()
    {
        ++count;
        history.Add(" -Rps");
        Random rnd = new Random();
        byte a = Convert.ToByte(rnd.Next(3));
        switch (a)
        {
            case 0:
                Console.WriteLine();
                Console.WriteLine("  *Rock");
                Console.WriteLine();
                Console.WriteLine(" You Lose.");
                break;
            case 1:
                Console.WriteLine();
                Console.WriteLine("  *Paper");
                Console.WriteLine();
                Console.WriteLine(" You Win.");
                break;
            case 2:
                Console.WriteLine();
                Console.WriteLine("  *Scissors");
                Console.WriteLine();
                Console.WriteLine(" Draw.");
                break;
        }
        Shell.Shell.Break();
    }
    public static void Rps_Rock()
    {
        ++count;
        history.Add(" -Rps");
        Random rnd = new Random();
        byte a = Convert.ToByte(rnd.Next(3));
        switch (a)
        {
            case 0:
                Console.WriteLine();
                Console.WriteLine("  *Paper");
                Console.WriteLine();
                Console.WriteLine(" You Lose.");
                break;
            case 1:
                Console.WriteLine();
                Console.WriteLine("  *Scissors");
                Console.WriteLine();
                Console.WriteLine(" You Win.");
                break;
            case 2:
                Console.WriteLine();
                Console.WriteLine("  *Rock");
                Console.WriteLine();
                Console.WriteLine(" Draw.");
                break;
        }
        Shell.Shell.Break();
    }
    public static void Rps_Paper()
    {
        ++count;
        history.Add(" -Rps");
        Random rnd = new Random();
        byte a = Convert.ToByte(rnd.Next(3));
        switch (a)
        {
            case 0:
                Console.WriteLine();
                Console.WriteLine("  *Scissors");
                Console.WriteLine();
                Console.WriteLine(" You Lose.");
                break;
            case 1:
                Console.WriteLine();
                Console.WriteLine("  *Rock");
                Console.WriteLine();
                Console.WriteLine(" You Win.");
                break;
            case 2:
                Console.WriteLine();
                Console.WriteLine("  *Paper");
                Console.WriteLine();
                Console.WriteLine(" Draw.");
                break;
        }
        Shell.Shell.Break();
    }
    public static void FamilyName()
    {
        ++count;
        history.Add(" -Family Name");
        Console.WriteLine();
        Console.Write(" Enter Word: ");
        string word = Console.ReadLine();
        Console.WriteLine();
        string hour = Convert.ToString(DateTime.Now.Hour);
        string minute = Convert.ToString(DateTime.Now.Minute);
        string second = Convert.ToString(DateTime.Now.Second);
        string time = hour + ":" + minute + ":" + second;
        Console.WriteLine(" Start In: " + time);
        Console.WriteLine();
        Console.Write(" Enter FirstName: ");
        string firstName = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter LastName: ");
        string lastName = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter Food: ");
        string food = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter Color: ");
        string color = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter Fruit: ");
        string fruit = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter City/Country: ");
        string city_country = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter Animal: ");
        string animal = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter Thing: ");
        string thing = Console.ReadLine();
        Console.WriteLine();
        string hour2 = Convert.ToString(DateTime.Now.Hour);
        string minute2 = Convert.ToString(DateTime.Now.Minute);
        string second2 = Convert.ToString(DateTime.Now.Second);
        string time2 = hour2 + ":" + minute2 + ":" + second2;
        Console.WriteLine(" End In: " + time2);
        Console.WriteLine();
        if (firstName == "") { firstName = "?"; }
        if (lastName == "") { lastName = "?"; }
        if (food == "") { food = "?"; }
        if (color == "") { color = "?"; }
        if (fruit == "") { fruit = "?"; }
        if (city_country == "") { city_country = "?"; }
        if (animal == "") { animal = "?"; }
        if (thing == "") { thing = "?"; }
        Console.WriteLine(" Result: {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}.", firstName, lastName, food, color, fruit, city_country, animal, thing);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Spin()
    {
        ++count;
        history.Add(" -Spin");
        Console.WriteLine();
        Console.WriteLine(" Enter Any Key to Spin. ");
        Console.WriteLine(" Enter Break to Exit.");
        ushort c = 65535;
        for (int i = 1; i <= c; i++)
        {
            Console.WriteLine();
            Console.Write(" Enter: ");
            var input = Console.ReadLine().ToLower().Trim();
            Console.WriteLine();
            switch (input)
            {
                default:
                    Random rnd = new Random();
                    byte x = Convert.ToByte(rnd.Next(0, 10));
                    byte y = Convert.ToByte(rnd.Next(0, 10));
                    Console.Write("  *Spin Result = [{0}{1}] = ", x, y);
                    if (x == y)
                    {
                        Console.Write("You Win In {0} Try.", i);
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.White;
                        c = 1;
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Console.Write("You Lose.");
                        Console.WriteLine();
                    }
                    break;
                case "break":
                case "00":
                    c = 1;
                    Shell.Shell.Break();
                    break;
            }
        }
    }
    public static void Game()
    {
        ++count;
        history.Add(" -Game");
        Console.WriteLine();
        Console.WriteLine(" Enter Number for Your Game to Play.");
        Console.WriteLine(" Enter Break to Exit.");
        Console.WriteLine();
        Console.WriteLine(" (1)  >> Coin");
        Console.WriteLine(" (2)  >> Dice");
        Console.WriteLine(" (3)  >> FamilyName");
        Console.WriteLine(" (4)  >> Lucky Draw");
        Console.WriteLine(" (5)  >> Random Game");
        Console.WriteLine(" (6)  >> Rock-Paper-Scissors");
        Console.WriteLine(" (7)  >> Spin");
        Console.WriteLine(" (8)  >> War");
        Console.WriteLine();
        Console.Write("  Game > ");
        var game = Console.ReadLine().ToLower().Trim();
        switch (game)
        {
            case "1":
            case "coin":
                Commands.Coin();
                break;
            case "2":
            case "dice":
                Commands.Dice();
                break;
            case "3":
            case "familyname":
            case "family name":
            case "family_name":
                Commands.FamilyName();
                break;
            case "4":
            case "luckydraw":
            case "lucky draw":
            case "lucky_draw":
                Commands.LuckyDraw();
                break;
            case "5":
            case "randomgame":
            case "random game":
            case "random_game":
                Commands.Random_Game();
                break;
            case "6":
            case "rps":
            case "rockpaperscissors":
            case "rock paper scissors":
            case "rock_paper_scissors":
                Commands.Rps();
                break;
            case "7":
            case "spin":
                Commands.Spin();
                break;
            case "8":
            case "war":
                Commands.War();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Print()
    {
        ++count;
        history.Add(" -Print");
        Console.WriteLine();
        Console.WriteLine(" Print Mode 1: Sticked Together");
        Console.WriteLine(" Print Mode 2: Line By Line");
        Console.WriteLine();
        Console.Write(" Enter Mode(1,2): ");
        string mode = Console.ReadLine().Trim().ToLower();
        switch (mode)
        {
            case "1":
                Console.WriteLine();
                Console.Write(" Enter Text: ");
                string text = Console.ReadLine();
                Console.WriteLine();
                Console.Write(" Copy Text To(Number): ");
                double copyN;
                bool flag = double.TryParse(Console.ReadLine(), out copyN);
                if (flag == true)
                {
                    if (copyN <= 0)
                    {
                        Errors.error_NumberNoLimite();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.Write(" Space: ");
                        string space = Console.ReadLine();
                        Console.WriteLine();
                        Console.Write(" Color: ");
                        var color = Console.ReadLine().Trim().ToLower();
                        Console.WriteLine();
                        Console.Write(" Printed = ");
                        if (text == "")
                        {
                            space = "";
                            Console.WriteLine(" ?");
                        }
                        switch (color)
                        {
                            case "random":
                                {
                                    Commands.Random_Color_Sys();
                                }
                                break;
                            case "red":
                                switch (colorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                break;
                            case "blue":
                                switch (colorCH)
                                {
                                    case "blue":
                                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        break;
                                }
                                break;
                            case "cyan":
                                switch (colorCH)
                                {
                                    case "cyan":
                                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        break;
                                }
                                break;
                            case "gray":
                                Console.ForegroundColor = ConsoleColor.Gray;
                                break;
                            case "green":
                                switch (colorCH)
                                {
                                    case "green":
                                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                }
                                break;
                            case "white":
                                Console.ForegroundColor = ConsoleColor.White;
                                break;
                            case "yellow":
                                switch (colorCH)
                                {
                                    case "yellow":
                                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                }
                                break;
                            case "magenta":
                                switch (colorCH)
                                {
                                    case "magenta":
                                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                        break;
                                }
                                break;
                            case "darkred":
                            case "dark_red":
                            case "dark red":
                                switch (colorCH)
                                {
                                    case "darkred":
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                }
                                break;
                            case "darkblue":
                            case "dark_blue":
                            case "dark blue":
                                switch (colorCH)
                                {
                                    case "darkblue":
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                                        break;
                                }
                                break;
                            case "darkcyan":
                            case "dark_cyan":
                            case "dark cyan":
                                switch (colorCH)
                                {
                                    case "darkcyan":
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                                        break;
                                }
                                break;
                            case "darkgray":
                            case "dark_gray":
                            case "dark gray":
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                break;
                            case "darkgreen":
                            case "dark_green":
                            case "dark green":
                                switch (colorCH)
                                {
                                    case "darkgreen":
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                                        break;
                                }
                                break;
                            case "darkyellow":
                            case "dark_yellow":
                            case "dark yellow":
                                switch (colorCH)
                                {
                                    case "darkyellow":
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                                        break;
                                }
                                break;
                            case "darkmagenta":
                            case "dark_magenta":
                            case "dark magenta":
                                switch (colorCH)
                                {
                                    case "darkmagenta":
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                        break;
                                }
                                break;
                        }
                        for (int i = 1; i <= copyN; i++)
                        {
                            if (i <= copyN - 1)
                            {
                                Console.Write(text + space);
                            }
                            else
                            {
                                Console.Write(text);
                            }
                        }
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.White;
                        Shell.Shell.Break();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Errors.error_TypeNumber();
                }
                break;
            case "2":
                Console.WriteLine();
                Console.Write(" Enter Text: ");
                string text2 = Console.ReadLine();
                Console.WriteLine();
                Console.Write(" Copy Text To(Number): ");
                double copyN2;
                bool flag2 = double.TryParse(Console.ReadLine(), out copyN2);
                if (flag2 == true)
                {
                    if (copyN2 <= 0)
                    {
                        Errors.error_NumberNoLimite();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.Write(" Color: ");
                        var color2 = Console.ReadLine().Trim().ToLower();
                        Console.WriteLine();
                        Console.WriteLine(" Printed = ");
                        if (text2 == "")
                        {
                            text2 = " ?";
                            copyN2 = 0;
                        }
                        switch (color2)
                        {
                            case "random":
                                {
                                    Commands.Random_Color_Sys();
                                }
                                break;
                            case "red":
                                switch (colorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                break;
                            case "blue":
                                switch (colorCH)
                                {
                                    case "blue":
                                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        break;
                                }
                                break;
                            case "cyan":
                                switch (colorCH)
                                {
                                    case "cyan":
                                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        break;
                                }
                                break;
                            case "gray":
                                Console.ForegroundColor = ConsoleColor.Gray;
                                break;
                            case "green":
                                switch (colorCH)
                                {
                                    case "green":
                                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                }
                                break;
                            case "white":
                                Console.ForegroundColor = ConsoleColor.White;
                                break;
                            case "yellow":
                                switch (colorCH)
                                {
                                    case "yellow":
                                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                }
                                break;
                            case "magenta":
                                switch (colorCH)
                                {
                                    case "magenta":
                                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                        break;
                                }
                                break;
                            case "darkred":
                            case "dark_red":
                            case "dark red":
                                switch (colorCH)
                                {
                                    case "darkred":
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                }
                                break;
                            case "darkblue":
                            case "dark_blue":
                            case "dark blue":
                                switch (colorCH)
                                {
                                    case "darkblue":
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                                        break;
                                }
                                break;
                            case "darkcyan":
                            case "dark_cyan":
                            case "dark cyan":
                                switch (colorCH)
                                {
                                    case "darkcyan":
                                        Console.ForegroundColor = ConsoleColor.Cyan;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                                        break;
                                }
                                break;
                            case "darkgray":
                            case "dark_gray":
                            case "dark gray":
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                break;
                            case "darkgreen":
                            case "dark_green":
                            case "dark green":
                                switch (colorCH)
                                {
                                    case "darkgreen":
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                                        break;
                                }
                                break;
                            case "darkyellow":
                            case "dark_yellow":
                            case "dark yellow":
                                switch (colorCH)
                                {
                                    case "darkyellow":
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                                        break;
                                }
                                break;
                            case "darkmagenta":
                            case "dark_magenta":
                            case "dark magenta":
                                switch (colorCH)
                                {
                                    case "darkmagenta":
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                        break;
                                }
                                break;
                        }
                        for (int j = 1; j <= copyN2; j++)
                        {
                            Console.WriteLine(text2);
                        }
                        Console.ForegroundColor = ConsoleColor.White;
                        Shell.Shell.Break();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Errors.error_TypeNumber();
                }
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Calculator()
    {
        ++count;
        history.Add(" -Calculator");
        Console.WriteLine();
        Console.WriteLine(" Enter Number for Calculator Work to Play.");
        Console.WriteLine(" Enter Break to Exit.");
        Console.WriteLine();
        Console.WriteLine(" (1)  >> Average");
        Console.WriteLine(" (2)  >> Big to Small");
        Console.WriteLine(" (3)  >> Bmi");
        Console.WriteLine(" (4)  >> Comparator");
        Console.WriteLine(" (5)  >> Counter");
        Console.WriteLine(" (6)  >> Division");
        Console.WriteLine(" (7)  >> Even/Odd");
        Console.WriteLine(" (8)  >> Math");
        Console.WriteLine(" (9)  >> Math Power");
        Console.WriteLine(" (10) >> Multiplication");
        Console.WriteLine(" (11) >> Percen");
        Console.WriteLine(" (12) >> Random Number");
        Console.WriteLine(" (13) >> Geometry");
        Console.WriteLine(" (14) >> Age Calc");
        Console.WriteLine(" (15) >> Sqrt");
        Console.WriteLine(" (16) >> Round");
        Console.WriteLine();
        Console.Write("  Calculator > ");
        var Calculator = Console.ReadLine().ToLower().Trim();
        switch (Calculator)
        {
            case "1":
            case "average":
                Commands.Average();
                break;
            case "2":
            case "big to small":
            case "bigtosmall":
            case "small to big":
            case "smalltobig":
            case "big_to_small":
            case "small_to_big":
                Commands.Big_To_Small();
                break;
            case "3":
            case "bmi":
                Commands.Bmi();
                break;
            case "4":
            case "comparator":
            case "comp":
                Commands.Comparator();
                break;
            case "5":
            case "counter":
                Commands.Counter();
                break;
            case "6":
            case "division":
                Commands.Division();
                break;
            case "7":
            case "odd":
            case "even":
                Commands.Odd();
                break;
            case "8":
            case "math":
                Commands.Math_Command();
                break;
            case "9":
            case "mathpower":
            case "mpower":
            case "math power":
            case "m power":
            case "math_power":
            case "m_power":
                Commands.Math_Power();
                break;
            case "10":
            case "multiplication":
                Commands.Multiplication();
                break;
            case "11":
            case "percen":
                Commands.Percen();
                break;
            case "12":
            case "randomnumber":
            case "random number":
            case "random_number":
                Commands.Random_Number();
                break;
            case "13":
            case "geometry":
                Commands.Geometry();
                break;
            case "14":
            case "age calc":
            case "agecalc":
            case "age_calc":
            case "age calculator":
            case "agecalculator":
            case "age_calculator":
                Commands.Age_Calc();
                break;
            case "15":
            case "sqrt":
                Commands.Sqrt();
                break;
            case "16":
            case "round":
                Commands.Round();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void ClearAll()
    {
        ++count;
        history.Add(" -ClearAll");
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine(" Enter Home,Clear,Tag To Back Home.");
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Random_Number()
    {
        ++count;
        history.Add(" -Random Number");
        Console.WriteLine();
        Console.Write(" Enter Random Number: ");
        int a, b;
        bool flag1 = int.TryParse(Console.ReadLine(), out a);
        if (a > 99999999)
        {
            Errors.error_NumberNoLimite();
        }
        if (flag1 == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Random Number To: ");
            bool flag2 = int.TryParse(Console.ReadLine(), out b);
            if (b > 99999999)
            {
                Errors.error_NumberNoLimite();
            }
            if (flag2 == true)
            {
                Random rnd = new Random();
                int n;
                if (a < b)
                {
                    n = rnd.Next(a, b);
                }
                else
                {
                    n = rnd.Next(b, a);
                }
                Console.WriteLine();
                Console.WriteLine(" Random Number Between ({0} to {1}): {2}", a, b, n);
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
        Shell.Shell.Break();
    }
    public static void Random_Letter()
    {
        ++count;
        history.Add(" -Random Letter");
        Console.WriteLine();
        Console.Write(" Enter Your Random Character(Number): ");
        int a;
        bool flag = int.TryParse(Console.ReadLine(), out a);
        if (flag == true && a >= 1)
        {
            Random rnd = new Random();
            Console.WriteLine();
            Console.Write(" ");
            for (int i = 1; i <= a; i++)
            {
                byte n = Convert.ToByte(rnd.Next(26));
                switch (n)
                {
                    case 0:
                        Console.Write("A");
                        break;
                    case 1:
                        Console.Write("Q");
                        break;
                    case 2:
                        Console.Write("W");
                        break;
                    case 3:
                        Console.Write("E");
                        break;
                    case 4:
                        Console.Write("R");
                        break;
                    case 5:
                        Console.Write("T");
                        break;
                    case 6:
                        Console.Write("Y");
                        break;
                    case 7:
                        Console.Write("U");
                        break;
                    case 8:
                        Console.Write("I");
                        break;
                    case 9:
                        Console.Write("O");
                        break;
                    case 10:
                        Console.Write("P");
                        break;
                    case 11:
                        Console.Write("S");
                        break;
                    case 12:
                        Console.Write("D");
                        break;
                    case 13:
                        Console.Write("F");
                        break;
                    case 14:
                        Console.Write("G");
                        break;
                    case 15:
                        Console.Write("H");
                        break;
                    case 16:
                        Console.Write("J");
                        break;
                    case 17:
                        Console.Write("K");
                        break;
                    case 18:
                        Console.Write("L");
                        break;
                    case 19:
                        Console.Write("Z");
                        break;
                    case 20:
                        Console.Write("X");
                        break;
                    case 21:
                        Console.Write("C");
                        break;
                    case 22:
                        Console.Write("V");
                        break;
                    case 23:
                        Console.Write("B");
                        break;
                    case 24:
                        Console.Write("N");
                        break;
                    case 25:
                        Console.Write("M");
                        break;
                }
            }
            Console.WriteLine();
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void LuckyDraw()
    {
        ++count;
        history.Add(" -Lucky Draw");
        Console.WriteLine();
        Console.Write(" Enter 10/26 Chance Name: ");
        string common = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter 7/26 Chance Name: ");
        string rare = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter 5/26 Chance Name: ");
        string epic = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter 3/26 Chance Name: ");
        string legendary = Console.ReadLine();
        Console.WriteLine();
        Console.Write(" Enter 1/26 Chance Name: ");
        string mythic = Console.ReadLine();
        Console.WriteLine();
        Random rnd = new Random();
        Console.Write(" Your Draw = ");
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        if (common == "") { common = " ?"; }
        if (rare == "") { rare = " ?"; }
        if (epic == "") { epic = " ?"; }
        if (legendary == "") { legendary = " ?"; }
        if (mythic == "") { mythic = " ?"; }
        for (byte i = 1; i < 6; i++)
        {
            byte n = Convert.ToByte(rnd.Next(26));
            switch (n)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine(" " + common);
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                case 15:
                case 16:
                    switch (colorCH)
                    {
                        case "blue":
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                    }
                    Console.WriteLine(" " + rare);
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                    switch (colorCH)
                    {
                        case "magenta":
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                    }
                    Console.WriteLine(" " + epic);
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 22:
                case 23:
                case 24:
                    switch (colorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.WriteLine(" " + legendary);
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case 25:
                    switch (colorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.WriteLine(" " + mythic);
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }
        }
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Space()
    {
        ++count;
        history.Add(" -Space");
        Console.WriteLine();
        Console.Write(" Enter Line Of Space(Number): ");
        int a;
        bool op = int.TryParse(Console.ReadLine(), out a);
        if (op == true)
        {
            if (a <= 0)
            {
                Errors.error_NumberNoLimite();
            }
            else
            {
                for (int i = 0; i <= a; i++)
                {
                    Console.WriteLine();
                }
                Shell.Shell.Break();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Color()
    {
        Console.WriteLine();
        Console.WriteLine(" (0)  =  Nothing");
        switch (colorCH)
        {
            case "yellow":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
        }
        Console.WriteLine(" (1)  =  Yellow");
        switch (colorCH)
        {
            case "darkyellow":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                break;
        }
        Console.WriteLine(" (2)  =  DarkYellow");
        switch (colorCH)
        {
            case "green":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Green;
                break;
        }
        Console.WriteLine(" (3)  =  Green");
        switch (colorCH)
        {
            case "darkgreen":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                break;
        }
        Console.WriteLine(" (4)  =  DarkGreen");
        switch (colorCH)
        {
            case "cyan":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Cyan;
                break;
        }
        Console.WriteLine(" (5)  =  Cyan");
        switch (colorCH)
        {
            case "darkcyan":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                break;
        }
        Console.WriteLine(" (6)  =  DarkCyan");
        switch (colorCH)
        {
            case "blue":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
        }
        Console.WriteLine(" (7)  =  Blue");
        switch (colorCH)
        {
            case "darkblue":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                break;
        }
        Console.WriteLine(" (8)  =  DarkBlue");
        switch (colorCH)
        {
            case "magenta":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
        }
        Console.WriteLine(" (9)  =  Magenta");
        switch (colorCH)
        {
            case "darkmagenta":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                break;
        }
        Console.WriteLine(" (10) =  DarkMagenta");
        switch (colorCH)
        {
            case "red":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
        }
        Console.WriteLine(" (11) =  Red");
        switch (colorCH)
        {
            case "darkred":
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkRed;
                break;
        }
        Console.WriteLine(" (12) =  DarkRed");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" Enter Break To Exit.");
        Console.WriteLine();
        Console.Write(" Enter Your Color: ");
        var color = Console.ReadLine().ToLower().Trim();
        switch (color)
        {
            case "12":
            case "darkred":
            case "dark red":
            case "dark_red":
                Commands.Color_DarkRed();
                break;
            case "8":
            case "darkblue":
            case "dark blue":
            case "dark_blue":
                Commands.Color_DarkBlue();
                break;
            case "4":
            case "darkgreen":
            case "dark green":
            case "dark_green":
                Commands.Color_DarkGreen();
                break;
            case "2":
            case "darkyellow":
            case "dark yellow":
            case "dark_yellow":
                Commands.Color_DarkYellow();
                break;
            case "10":
            case "darkmagenta":
            case "dark magenta":
            case "dark_magenta":
                Commands.Color_DarkMagenta();
                break;
            case "0":
            case "no":
            case "not":
            case "nothing":
                Commands.Color_Not();
                break;
            case "6":
            case "darkcyan":
            case "dark cyan":
            case "dark_cyan":
                Commands.Color_DarkCyan();
                break;
            case "11":
            case "red":
                Commands.Color_Red();
                break;
            case "3":
            case "green":
                Commands.Color_Green();
                break;
            case "7":
            case "blue":
                Commands.Color_Blue();
                break;
            case "5":
            case "cyan":
                Commands.Color_Cyan();
                break;
            case "9":
            case "magenta":
                Commands.Color_Magenta();
                break;
            case "1":
            case "yellow":
                Commands.Color_Yellow();
                break;
            default:
                ++count;
                history.Add(" -Color");
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                ++count;
                history.Add(" -Color");
                Shell.Shell.Break();
                break;
        }
    }
    public static void Color_DarkMagenta()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkmagenta";
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Shell.Shell.Break();
    }
    public static void Color_DarkYellow()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkyellow";
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Shell.Shell.Break();
    }
    public static void Color_DarkGreen()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkgreen";
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Shell.Shell.Break();
    }
    public static void Color_DarkBlue()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkblue";
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Shell.Shell.Break();
    }
    public static void Color_DarkRed()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkred";
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Shell.Shell.Break();
    }
    public static void Color_Red()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "red";
        Console.BackgroundColor = ConsoleColor.Red;
        Shell.Shell.Break();
    }
    public static void Color_Green()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "green";
        Console.BackgroundColor = ConsoleColor.Green;
        Shell.Shell.Break();
    }
    public static void Color_Blue()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "blue";
        Console.BackgroundColor = ConsoleColor.Blue;
        Shell.Shell.Break();
    }
    public static void Color_Cyan()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "cyan";
        Console.BackgroundColor = ConsoleColor.Cyan;
        Shell.Shell.Break();
    }
    public static void Color_Yellow()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "yellow";
        Console.BackgroundColor = ConsoleColor.Yellow;
        Shell.Shell.Break();
    }
    public static void Color_Magenta()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "magenta";
        Console.BackgroundColor = ConsoleColor.Magenta;
        Shell.Shell.Break();
    }
    public static void Color_DarkCyan()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "darkcyan";
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Shell.Shell.Break();
    }
    public static void Color_Not()
    {
        ++count;
        history.Add(" -Color");
        colorCH = "white";
        Console.ResetColor();
        Shell.Shell.Break();
    }
    public static void Date_Day()
    {
        ++count;
        history.Add(" -Date");
        Console.WriteLine();
        Console.WriteLine(" Day: " + DateTime.Now.Day);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Date_Month()
    {
        ++count;
        history.Add(" -Date");
        Console.WriteLine();
        Console.WriteLine(" Month: " + DateTime.Now.Month);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Date_Year()
    {
        ++count;
        history.Add(" -Date");
        Console.WriteLine();
        Console.WriteLine(" Year: " + DateTime.Now.Year);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_red()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "red":
                Console.ForegroundColor = ConsoleColor.DarkRed;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_darkgreen()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "darkgreen":
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_blue()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "blue":
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_yellow()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "yellow":
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void echo_magenta()
    {
        ++count;
        history.Add(" -Echo");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        Console.WriteLine();
        if (text == "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(" ?");
        }
        switch (colorCH)
        {
            case "magenta":
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
        }
        Console.WriteLine(" " + text);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Time_Hour()
    {
        ++count;
        history.Add(" -Time");
        Console.WriteLine();
        Console.WriteLine(" Hour: " + DateTime.Now.Hour);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Time_Minute()
    {
        ++count;
        history.Add(" -Time");
        Console.WriteLine();
        Console.WriteLine(" Minute: " + DateTime.Now.Minute);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Time_Second()
    {
        ++count;
        history.Add(" -Time");
        Console.WriteLine();
        Console.WriteLine(" Second: " + DateTime.Now.Second);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Password()
    {
        ++count;
        history.Add(" -Password");
        Console.WriteLine();
        Console.Write(" Password: ");
        Commands.Password_words();
        Console.WriteLine();
        Shell.Shell.Break();
    }
    public static void Password_words()
    {
        Random rnd = new Random();
        for (byte i = 1; i <= 10; i++)
        {
            byte n = Convert.ToByte(rnd.Next(99));
            switch (n)
            {
                case 0:
                    Console.Write("A");
                    break;
                case 1:
                    Console.Write("Q");
                    break;
                case 2:
                    Console.Write("W");
                    break;
                case 3:
                    Console.Write("E");
                    break;
                case 4:
                    Console.Write("R");
                    break;
                case 5:
                    Console.Write("T");
                    break;
                case 6:
                    Console.Write("Y");
                    break;
                case 7:
                    Console.Write("U");
                    break;
                case 8:
                    Console.Write("I");
                    break;
                case 9:
                    Console.Write("O");
                    break;
                case 10:
                    Console.Write("P");
                    break;
                case 11:
                    Console.Write("S");
                    break;
                case 12:
                    Console.Write("D");
                    break;
                case 13:
                    Console.Write("F");
                    break;
                case 14:
                    Console.Write("G");
                    break;
                case 15:
                    Console.Write("H");
                    break;
                case 16:
                    Console.Write("J");
                    break;
                case 17:
                    Console.Write("K");
                    break;
                case 18:
                    Console.Write("L");
                    break;
                case 19:
                    Console.Write("Z");
                    break;
                case 20:
                    Console.Write("X");
                    break;
                case 21:
                    Console.Write("C");
                    break;
                case 22:
                    Console.Write("V");
                    break;
                case 23:
                    Console.Write("B");
                    break;
                case 24:
                    Console.Write("N");
                    break;
                case 25:
                    Console.Write("M");
                    break;
                case 26:
                    Console.Write("q");
                    break;
                case 27:
                    Console.Write("w");
                    break;
                case 28:
                    Console.Write("e");
                    break;
                case 29:
                    Console.Write("r");
                    break;
                case 30:
                    Console.Write("t");
                    break;
                case 31:
                    Console.Write("y");
                    break;
                case 32:
                    Console.Write("u");
                    break;
                case 33:
                    Console.Write("i");
                    break;
                case 34:
                    Console.Write("o");
                    break;
                case 35:
                    Console.Write("p");
                    break;
                case 36:
                    Console.Write("a");
                    break;
                case 37:
                    Console.Write("s");
                    break;
                case 38:
                    Console.Write("d");
                    break;
                case 39:
                    Console.Write("f");
                    break;
                case 40:
                    Console.Write("g");
                    break;
                case 41:
                    Console.Write("h");
                    break;
                case 42:
                    Console.Write("j");
                    break;
                case 43:
                    Console.Write("k");
                    break;
                case 44:
                    Console.Write("l");
                    break;
                case 45:
                    Console.Write("z");
                    break;
                case 46:
                    Console.Write("x");
                    break;
                case 47:
                    Console.Write("c");
                    break;
                case 48:
                    Console.Write("v");
                    break;
                case 49:
                    Console.Write("b");
                    break;
                case 50:
                    Console.Write("n");
                    break;
                case 51:
                    Console.Write("m");
                    break;
                case 52:
                case 89:
                    Console.Write("1");
                    break;
                case 53:
                case 90:
                    Console.Write("2");
                    break;
                case 54:
                case 91:
                    Console.Write("3");
                    break;
                case 55:
                case 92:
                    Console.Write("4");
                    break;
                case 56:
                case 93:
                    Console.Write("5");
                    break;
                case 57:
                case 94:
                    Console.Write("6");
                    break;
                case 58:
                case 95:
                    Console.Write("7");
                    break;
                case 59:
                case 96:
                    Console.Write("8");
                    break;
                case 60:
                case 97:
                    Console.Write("9");
                    break;
                case 61:
                case 98:
                    Console.Write("0");
                    break;
                case 62:
                    Console.Write(".");
                    break;
                case 63:
                    Console.Write("#");
                    break;
                case 64:
                    Console.Write("$");
                    break;
                case 65:
                    Console.Write("_");
                    break;
                case 66:
                    Console.Write("&");
                    break;
                case 67:
                    Console.Write("-");
                    break;
                case 68:
                    Console.Write("+");
                    break;
                case 69:
                    Console.Write("(");
                    break;
                case 70:
                    Console.Write(")");
                    break;
                case 71:
                    Console.Write("*");
                    break;
                case 72:
                    Console.Write("'");
                    break;
                case 73:
                    Console.Write(":");
                    break;
                case 74:
                    Console.Write(";");
                    break;
                case 75:
                    Console.Write("!");
                    break;
                case 76:
                    Console.Write("?");
                    break;
                case 77:
                    Console.Write(",");
                    break;
                case 78:
                    Console.Write("7");
                    break;
                case 79:
                    Console.Write("=");
                    break;
                case 80:
                    Console.Write(">");
                    break;
                case 81:
                    Console.Write("<");
                    break;
                case 82:
                    Console.Write("`");
                    break;
                case 83:
                    Console.Write("%");
                    break;
                case 84:
                    Console.Write("^");
                    break;
                case 85:
                    Console.Write("}");
                    break;
                case 86:
                    Console.Write("{");
                    break;
                case 87:
                    Console.Write("[");
                    break;
                case 88:
                    Console.Write("]");
                    break;
            }
        }
    }
    public static void Age_Calc()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Month = Year * 12;
            double Day = Year * 365;
            int Week = Convert.ToInt32(Day / 7);
            double Hour = Day * 24;
            double Minute = Hour * 60;
            double Second = Minute * 60;
            Console.WriteLine();
            Console.WriteLine(" Month = {0}", Month);
            Console.WriteLine(" Week = {0}", Week);
            Console.WriteLine(" Day = {0}", Day);
            Console.WriteLine(" Hour = {0}", Hour);
            Console.WriteLine(" Minute = {0}", Minute);
            Console.WriteLine(" Second = {0}", Second);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Month()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Month = Year * 12;
            Console.WriteLine();
            Console.WriteLine(" Month = {0}", Month);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Week()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Day = Year * 365;
            int Week = Convert.ToInt32(Day / 7);
            Console.WriteLine();
            Console.WriteLine(" Week = {0}", Week);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Day()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Day = Year * 365;
            Console.WriteLine();
            Console.WriteLine(" Day = {0}", Day);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Hour()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Day = Year * 365;
            double Hour = Day * 24;
            double Minute = Hour * 60;
            double Second = Minute * 60;
            Console.WriteLine();
            Console.WriteLine(" Hour = {0}", Hour);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Minute()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Day = Year * 365;
            double Hour = Day * 24;
            double Minute = Hour * 60;
            Console.WriteLine();
            Console.WriteLine(" Minute = {0}", Minute);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Age_Calc_Second()
    {
        ++count;
        history.Add(" -Age Calc");
        Console.WriteLine();
        double Year;
        Console.Write(" Enter Your Age: ");
        bool op1 = double.TryParse(Console.ReadLine(), out Year);
        if (op1 == true)
        {
            double Day = Year * 365;
            double Hour = Day * 24;
            double Minute = Hour * 60;
            double Second = Minute * 60;
            Console.WriteLine();
            Console.WriteLine(" Second = {0}", Second);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Persian_Date()
    {
        ++count;
        history.Add(" -Persian Date");
        PersianCalendar cal = new PersianCalendar();
        short Day = Convert.ToInt16(cal.GetDayOfMonth(DateTime.Now));
        short Month = Convert.ToInt16(cal.GetMonth(DateTime.Now));
        short Year = Convert.ToInt16(cal.GetYear(DateTime.Now));
        Console.WriteLine();
        Console.WriteLine(" Date: " + Year + "/" + Month + "/" + Day);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Persian_Date_Day()
    {
        ++count;
        history.Add(" -Persian Date");
        PersianCalendar cal = new PersianCalendar();
        short Day = Convert.ToInt16(cal.GetDayOfMonth(DateTime.Now));
        Console.WriteLine();
        Console.WriteLine(" Day: " + Day);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Persian_Date_Month()
    {
        ++count;
        history.Add(" -Persian Date");
        PersianCalendar cal = new PersianCalendar();
        short Month = Convert.ToInt16(cal.GetMonth(DateTime.Now));
        Console.WriteLine();
        Console.WriteLine(" Month: " + Month);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Persian_Date_Year()
    {
        ++count;
        history.Add(" -Persian Date");
        PersianCalendar cal = new PersianCalendar();
        short Year = Convert.ToInt16(cal.GetYear(DateTime.Now));
        Console.WriteLine();
        Console.WriteLine(" Year: " + Year);
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }
    public static void Spell()
    {
        ++count;
        history.Add(" -Spell");
        Console.WriteLine();
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine().Trim();
        if (text == "")
        {
            Console.WriteLine();
            Console.Write(" ?");
        }
        char[] ch = text.ToCharArray();
        Console.WriteLine();
        foreach (var item in ch)
        {
            Console.WriteLine(" -" + item);
        }
        Shell.Shell.Break();
    }
    public static void NotePad()
    {
        ++count;
        history.Add(" -NotePad");
        Console.WriteLine();
        Console.WriteLine(" (1) = New Project");
        Console.WriteLine(" (2) = Show Notes");
        Console.WriteLine(" (3) = Delete All Note");
        Console.WriteLine(" (4) = Number Of Note");
        Console.WriteLine(" Enter Break To Exit.");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var select = Console.ReadLine().Trim().ToLower();
        switch (select)
        {
            case "1":
            case "new":
            case "new project":
            case "newproject":
            case "new_project":
                Console.WriteLine();
                ++note_name;
                Console.WriteLine(" Note Number: {0}", note_name);
                Console.WriteLine();
                Console.Write(" Enter Text: ");
                string text = Console.ReadLine();
                Console.WriteLine();
                Console.WriteLine(" Note {0} Saved.", note_name);
                if (text == "")
                {
                    text = "?";
                }
                note.Add(text);
                Shell.Shell.Break();
                break;
            case "2":
            case "show note":
            case "shownote":
            case "show_note":
            case "show notes":
            case "shownotes":
            case "show_notes":
                Console.WriteLine();
                Console.Write(" Enter Number of Note: ");
                ushort a;
                bool op = ushort.TryParse(Console.ReadLine(), out a);
                if (op == true)
                {
                    Console.WriteLine();
                    try
                    {
                        Console.Write(" Text: ");
                        Console.WriteLine(note[a - 1]);
                        Shell.Shell.Break();
                    }
                    catch (Exception)
                    {
                        Errors.error_NoteNotFound();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
                break;
            case "3":
            case "delete note":
            case "deletenote":
            case "delete_note":
            case "delete notes":
            case "deletenotes":
            case "delete_notes":
                Console.WriteLine();
                Console.WriteLine(" All Note Deleted.");
                note.Clear();
                note_name = 0;
                Shell.Shell.Break();
                break;
            case "4":
            case "number":
            case "number of note":
            case "numberofnote":
            case "number_of_note":
            case "numberof note":
            case "number ofnote":
            case "number_of note":
            case "numberof_note":
                Console.WriteLine();
                if (note_name == 0)
                {
                    Console.WriteLine(" You Dont Any Note.");
                    Shell.Shell.Break();
                }
                else
                {
                    Console.WriteLine(" You Have " + note_name + " Note.");
                    Shell.Shell.Break();
                }
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
            default:
                Errors.error_DefaultText();
                break;
        }
    }
    public static void NotePad_New()
    {
        ++count;
        history.Add(" -NotePad");
        Console.WriteLine();
        ++note_name;
        Console.WriteLine(" Note Number: {0}", note_name);
        Console.WriteLine();
        Console.Write(" Enter Text: ");
        string text = Console.ReadLine();
        Console.WriteLine();
        Console.WriteLine(" Note {0} Saved.", note_name);
        if (text == "")
        {
            text = "?";
        }
        note.Add(text);
        Shell.Shell.Break();
    }
    public static void NotePad_Show()
    {
        ++count;
        history.Add(" -NotePad");
        Console.WriteLine();
        Console.Write(" Enter Number of Note: ");
        ushort a;
        bool op = ushort.TryParse(Console.ReadLine(), out a);
        if (op == true)
        {
            Console.WriteLine();
            try
            {
                Console.Write(" Text: ");
                Console.WriteLine(note[a - 1]);
                Shell.Shell.Break();
            }
            catch (Exception)
            {
                Errors.error_NoteNotFound();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void NotePad_Delete()
    {
        ++count;
        history.Add(" -NotePad");
        Console.WriteLine();
        Console.WriteLine(" All Note Deleted.");
        note.Clear();
        note_name = 0;
        Shell.Shell.Break();
    }
    public static void NotePad_Number()
    {
        ++count;
        history.Add(" -NotePad");
        Console.WriteLine();
        if (note_name == 0)
        {
            Console.WriteLine(" You Dont Any Note.");
            Shell.Shell.Break();
        }
        else
        {
            Console.WriteLine(" You Have " + note_name + " Note.");
            Shell.Shell.Break();
        }
    }
    public static void Prompt()
    {
        ++count;
        history.Add(" -Prompt");
        Console.WriteLine();
        Console.Write(" Set New Prompt: ");
        Shell_Prompt = Console.ReadLine();
        if (Shell_Prompt == "")
        {
            Shell_Prompt = "  > ";
        }
        Console.WriteLine();
        Console.Write(" Enter Prompt Color: ");
        string color = Console.ReadLine().ToLower().Trim();
        switch (color)
        {
            case "random":
                {
                    Random rnd = new Random();
                    byte n = Convert.ToByte(rnd.Next(14));
                    switch (n)
                    {
                        case 0:
                            prompt_color = "red";
                            break;
                        case 1:
                            prompt_color = "blue";
                            break;
                        case 2:
                            prompt_color = "cyan";
                            break;
                        case 3:
                            prompt_color = "green";
                            break;
                        case 4:
                            prompt_color = "yellow";
                            break;
                        case 5:
                            prompt_color = "magenta";
                            break;
                        case 6:
                            prompt_color = "gray";
                            break;
                        case 7:
                            prompt_color = "darkred";
                            break;
                        case 8:
                            prompt_color = "darkblue";
                            break;
                        case 9:
                            prompt_color = "darkcyan";
                            break;
                        case 10:
                            prompt_color = "darkgreen";
                            break;
                        case 11:
                            prompt_color = "darkyellow";
                            break;
                        case 12:
                            prompt_color = "darkmagenta";
                            break;
                        case 13:
                            prompt_color = "darkgray";
                            break;
                    }
                }
                break;
            case "red":
                prompt_color = "red";
                break;
            case "blue":
                prompt_color = "blue";
                break;
            case "cyan":
                prompt_color = "cyan";
                break;
            case "green":
                prompt_color = "green";
                break;
            case "yellow":
                prompt_color = "yellow";
                break;
            case "magenta":
                prompt_color = "magenta";
                break;
            case "gray":
                prompt_color = "gray";
                break;
            case "darkred":
            case "dark red":
            case "dark_red":
                prompt_color = "darkred";
                break;
            case "darkblue":
            case "dark blue":
            case "dark_blue":
                prompt_color = "darkblue";
                break;
            case "darkcyan":
            case "dark cyan":
            case "dark_cyan":
                prompt_color = "darkcyan";
                break;
            case "darkgreen":
            case "dark green":
            case "dark_green":
                prompt_color = "darkgreen";
                break;
            case "darkyellow":
            case "dark yellow":
            case "dark_yellow":
                prompt_color = "darkyellow";
                break;
            case "darkmagenta":
            case "dark magenta":
            case "dark_magenta":
                prompt_color = "darkmagenta";
                break;
            case "darkgray":
            case "dark gray":
            case "dark_gray":
                prompt_color = "darkgray";
                break;
            default:
                prompt_color = "white";
                break;
        }
        Shell.Shell.Break();
    }
    public static void Reboot()
    {
        history.Clear();
        note.Clear();
        count = 0;
        note_name = 0;
        Shell_Prompt = "  > ";
        colorCH = "white";
        prompt_color = "white";
        Console.ResetColor();
        CludeCoreOS.Security.RealTime_Scan_Repair();
        if (Directory.Exists(storage_address)) { } else { Directory.CreateDirectory(storage_address); }
        Security.CS.Security();       
    }
    public static void Set_File_New()
    {
        ++count;
        history.Add(" -File");
        Commands.FileCreate();
    }
    public static void Set_File_Search()
    {
        ++count;
        history.Add(" -File");
        Commands.FileSearch();
    }
    public static void Set_File_Write()
    {
        ++count;
        history.Add(" -File");
        Commands.FileWrite();
    }
    public static void Set_File_Read()
    {
        ++count;
        history.Add(" -File");
        Commands.FileRead();
    }
    public static void Set_File_Delete()
    {
        ++count;
        history.Add(" -File");
        Commands.FileDelete();
    }
    public static void Set_File_Rename()
    {
        ++count;
        history.Add(" -File");
        Commands.FileRename();
    }
    public static void Set_File_Copy()
    {
        ++count;
        history.Add(" -File");
        Commands.FileCopy();
    }
    public static void Set_File_Info()
    {
        ++count;
        history.Add(" -File");
        Commands.FileInformation();
    }
    public static void File_Manager()
    {
        ++count;
        history.Add(" -File");
        Console.WriteLine();
        Console.WriteLine(" (1) = New File");
        Console.WriteLine(" (2) = File Search ");
        Console.WriteLine(" (3) = File Write ");
        Console.WriteLine(" (4) = File Read");
        Console.WriteLine(" (5) = File Delete");
        Console.WriteLine(" (6) = File Rename");
        Console.WriteLine(" (7) = File Copy");
        Console.WriteLine(" (8) = File Info");
        Console.WriteLine(" Enter Break To Exit.");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var select = Console.ReadLine().ToLower().Trim();
        switch (select)
        {
            case "1":
            case "new":
            case "new file":
            case "newfile":
            case "new_file":
                Commands.FileCreate();
                break;
            case "2":
            case "search":
            case "file search":
            case "filesearch":
            case "file_search":
                Commands.FileSearch();
                break;
            case "3":
            case "write":
            case "file write":
            case "filewrite":
            case "file_write":
                Commands.FileWrite();
                break;
            case "4":
            case "read":
            case "file read":
            case "fileread":
            case "file_read":
                Commands.FileRead();
                break;
            case "5":
            case "delete":
            case "del":
            case "file delete":
            case "filedelete":
            case "file_delete":
                Commands.FileDelete();
                break;
            case "6":
            case "rename":
            case "file rename":
            case "filerename":
            case "file_rename":
                Commands.FileRename();
                break;
            case "7":
            case "copy":
            case "file copy":
            case "filecopy":
            case "file_copy":
                Commands.FileCopy();
                break;
            case "8":
            case "info":
            case "file info":
            case "fileinfo":
            case "file_info":
                Commands.FileInformation();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void FileWrite()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name For Write: ");
        string fileName = Console.ReadLine().Trim();
        if (File.Exists(storage_address + fileName))
        {
            Console.WriteLine();
            Console.WriteLine(" Enter 'Exit' For Save Text.");
            Console.WriteLine();
            Console.WriteLine(" Enter Text: ");
            Console.WriteLine();
            string text = Console.ReadLine();
            while (text.ToLower().Trim() != "exit")
            {
                File.AppendAllText(storage_address + fileName, text + Environment.NewLine);
                text = Console.ReadLine();
            }
            Console.WriteLine();
            Console.WriteLine(" [{0}] Updated.", fileName);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_FileNotFound();
        }
    }
    public static void FileRead()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name For Show: ");
        string fileName = Console.ReadLine().Trim();
        if (File.Exists(storage_address + fileName))
        {
            Console.WriteLine();
            string file = File.ReadAllText(storage_address + fileName);
            Console.WriteLine(" " + fileName + ": ");
            Console.WriteLine();
            Console.WriteLine(file);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_FileNotFound();
        }
    }
    public static void FileCreate()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name: ");
        string fileName = Console.ReadLine().Trim();
        if (fileName == "")
        {
            Errors.error_EnterNameForFile();
        }
        else
        {
            try
            {
                File.Create(storage_address + fileName);
                Console.WriteLine();
                Console.WriteLine(" [{0}] Created.", fileName);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine();
                Console.WriteLine(" There Is A File With The Same Name.");
            }
            Shell.Shell.Break();
        }
    }
    public static void FileDelete()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name For Delete: ");
        string fileName = Console.ReadLine().Trim();
        if (File.Exists(storage_address + fileName))
        {
            Console.WriteLine();
            File.Delete(storage_address + fileName);
            Console.WriteLine(" [{0}] Deleted.", fileName);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_FileNotFound();
        }
    }
    public static void FileRename()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name: ");
        string fileName = Console.ReadLine().Trim();
        if (File.Exists(storage_address + fileName))
        {

            Console.WriteLine();
            Console.Write(" Enter New File Name: ");
            string newName = Console.ReadLine().Trim();
            if (newName == "")
            {
                Errors.error_EnterNameForFile();
            }
            else
            {
                try
                {
                    File.Move(storage_address + fileName, storage_address + newName);
                    Console.WriteLine();
                    Console.WriteLine(" [{0}] Renamed To [{1}].", fileName, newName);
                    Shell.Shell.Break();
                }
                catch (IOException)
                {
                    Console.WriteLine();
                    Console.WriteLine(" There Is A File With The Same Name.");
                    Shell.Shell.Break();
                }
            }
        }
        else
        {
            Errors.error_FileNotFound();
        }
    }
    public static void FileInformation()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name: ");
        string fileName = Console.ReadLine().Trim();
        if (File.Exists(storage_address + fileName))
        {
            Console.WriteLine();
            FileInfo info = new FileInfo(storage_address + fileName);
            Console.WriteLine(" File Name: {0}", info.Name);
            Console.WriteLine(" File Size: {0} Byte", info.Length);
            Console.WriteLine(" Last Modification: {0}", info.LastWriteTime);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_FileNotFound();
        }
    }
    public static void FileSearch()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name: ");
        string fileName = Console.ReadLine().Trim();
        if (fileName == "")
        {
            Errors.error_EnterNameForFile();
        }
        else
        {
            if (File.Exists(storage_address + fileName))
            {
                Console.WriteLine();
                Console.WriteLine(" [{0}] Found.", fileName);
                Shell.Shell.Break();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine(" File Not Found.");
                Shell.Shell.Break();
            }
        }
    }
    public static void FileCopy()
    {
        Console.WriteLine();
        Console.Write(" Enter File Name For Copy: ");
        string fileName = Console.ReadLine().Trim();
        if (fileName == "")
        {
            Errors.error_EnterNameForFile();
        }
        else
        {
            if (File.Exists(storage_address + fileName))
            {
                string copyName = "(Copy)" + fileName;
                Console.WriteLine();
                try
                {
                    File.Copy(storage_address + fileName, storage_address + copyName);
                    Console.WriteLine(" [{0}] Copyed.", fileName);
                    Shell.Shell.Break();
                }
                catch (IOException)
                {

                    Console.WriteLine(" There Is A File With The Same Name.");
                    Shell.Shell.Break();
                }
            }
            else
            {
                Errors.error_FileNotFound();
            }
        }
    }
    public static void Geometry()
    {
        ++count;
        history.Add(" -Geometry");
        Console.WriteLine();
        Console.WriteLine(" (1) = Square");
        Console.WriteLine(" (2) = Rectangle");
        Console.WriteLine(" (3) = Parallelogram");
        Console.WriteLine(" (4) = Rhombus");
        Console.WriteLine(" (5) = Triangle");
        Console.WriteLine(" (6) = Trapezoid");
        Console.WriteLine(" (7) = Pentagon");
        Console.WriteLine(" (8) = Hexagon");
        Console.WriteLine(" (9) = Octagonal");
        Console.WriteLine(" Enter Break To Exit.");
        Console.WriteLine();
        Console.Write(" Enter Shape: ");
        var Shape = Console.ReadLine().Trim().ToLower();
        switch (Shape)
        {
            case "1":
            case "square":
                Commands.Geometry_Square();
                break;
            case "2":
            case "rectangle":
                Commands.Geometry_Rectangle();
                break;
            case "3":
            case "parallelogram":
                Commands.Geometry_Parallelogram();
                break;
            case "4":
            case "rhombus":
                Commands.Geometry_Rhombus();
                break;
            case "5":
            case "triangle":
                Commands.Geometry_Triangle();
                break;
            case "6":
            case "trapezoid":
                Commands.Geometry_Trapezoid();
                break;
            case "7":
            case "pentagon":
                Commands.Geometry_Pentagon();
                break;
            case "8":
            case "hexagon":
                Commands.Geometry_Hexagon();
                break;
            case "9":
            case "octagonal":
                Commands.Geometry_Octagonal();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Square_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double P = A * 4;
            Console.WriteLine();
            Console.WriteLine(" P = {0}", P);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Square_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double S = A * A;
            Console.WriteLine();
            Console.WriteLine(" S = {0}", S);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Rectangle_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                double P = A + B;
                double P2 = P * 2;
                Console.WriteLine();
                Console.WriteLine(" P = {0}", P2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Rectangle_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                double S = A * B;
                Console.WriteLine();
                Console.WriteLine(" S = {0}", S);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Parallelogram_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Height (H): ");
            double H;
            bool op2 = double.TryParse(Console.ReadLine(), out H);
            if (op2 == true)
            {
                double S = A * H;
                Console.WriteLine();
                Console.WriteLine(" S = {0}", S);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Parallelogram_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                double P = A + B;
                double P2 = P * 2;
                Console.WriteLine();
                Console.WriteLine(" P = {0}", P2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Rhombus_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Diameter (K1): ");
        double K1;
        bool op = double.TryParse(Console.ReadLine(), out K1);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Diameter (K2): ");
            double K2;
            bool op2 = double.TryParse(Console.ReadLine(), out K2);
            if (op2 == true)
            {
                double S = K1 * K2;
                double S2 = S / 2;
                Console.WriteLine();
                Console.WriteLine(" S = {0}", S2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Rhombus_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                double P = A + B;
                double P2 = P * 2;
                Console.WriteLine();
                Console.WriteLine(" P = {0}", P2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Triangle_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Height (H): ");
            double H;
            bool op2 = double.TryParse(Console.ReadLine(), out H);
            if (op2 == true)
            {
                double S = A * H;
                double S2 = S / 2;
                Console.WriteLine();
                Console.WriteLine(" S = {0}", S2);
                Shell.Shell.Break();
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Triangle_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                Console.WriteLine();
                Console.Write(" Enter Side (C): ");
                double C;
                bool op3 = double.TryParse(Console.ReadLine(), out C);
                if (op3 == true)
                {
                    double P = A + B + C;
                    Console.WriteLine();
                    Console.WriteLine(" P = {0}", P);
                    Shell.Shell.Break();
                }
                else
                {
                    Errors.error_TypeNumber();
                }
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Trapezoid_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                Console.WriteLine();
                Console.Write(" Enter Height (H): ");
                double H;
                bool op3 = double.TryParse(Console.ReadLine(), out H);
                if (op3 == true)
                {
                    double S = A + B;
                    double S2 = S * H;
                    double S3 = S2 / 2;
                    Console.WriteLine();
                    Console.WriteLine(" S = {0}", S3);
                    Shell.Shell.Break();
                }
                else
                {
                    Errors.error_TypeNumber();
                }
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Trapezoid_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            Console.WriteLine();
            Console.Write(" Enter Side (B): ");
            double B;
            bool op2 = double.TryParse(Console.ReadLine(), out B);
            if (op2 == true)
            {
                Console.WriteLine();
                Console.Write(" Enter Side (C): ");
                double C;
                bool op3 = double.TryParse(Console.ReadLine(), out C);
                if (op3 == true)
                {
                    Console.WriteLine();
                    Console.Write(" Enter Side (D): ");
                    double D;
                    bool op4 = double.TryParse(Console.ReadLine(), out D);
                    if (op4 == true)
                    {
                        double P = A + B + C + D;
                        Console.WriteLine();
                        Console.WriteLine(" P = {0}", P);
                        Shell.Shell.Break();
                    }
                    else
                    {
                        Errors.error_TypeNumber();
                    }
                }
                else
                {
                    Errors.error_TypeNumber();
                }
            }
            else
            {
                Errors.error_TypeNumber();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Pentagon_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double P = A * 5;
            Console.WriteLine();
            Console.WriteLine(" P = {0}", P);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Hexagon_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double P = A * 6;
            Console.WriteLine();
            Console.WriteLine(" P = {0}", P);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Hexagon_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double a2 = A * A;
            double r3 = 1.73205081;
            double pa1 = a2 * r3;
            double pa2 = pa1 / 4;
            float S = (float)pa2 * 6f;
            Console.WriteLine();
            Console.WriteLine(" S = {0}", S);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Octagonal_P()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double P = A * 8;
            Console.WriteLine();
            Console.WriteLine(" P = {0}", P);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Octagonal_S()
    {
        Console.WriteLine();
        Console.Write(" Enter Side (A): ");
        double A;
        bool op = double.TryParse(Console.ReadLine(), out A);
        if (op == true)
        {
            double a2 = A * A;
            double r2 = 2.82842712 + 2;
            double S = r2 * a2;
            Console.WriteLine();
            Console.WriteLine(" S = {0}", S);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Geometry_Square()
    {
        Console.WriteLine();
        Console.WriteLine(" -Square-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Square_P();
                break;
            case "s":
                Commands.Square_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Square()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Square();
    }
    public static void Geometry_Rectangle()
    {
        Console.WriteLine();
        Console.WriteLine(" -Rectangle-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Rectangle_P();
                break;
            case "s":
                Commands.Rectangle_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Rectangle()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Rectangle();
    }
    public static void Geometry_Parallelogram()
    {
        Console.WriteLine();
        Console.WriteLine(" -Parallelogram-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Parallelogram_P();
                break;
            case "s":
                Commands.Parallelogram_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Parallelogram()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Parallelogram();
    }
    public static void Geometry_Rhombus()
    {
        Console.WriteLine(" -Rhombus-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Rhombus_P();
                break;
            case "s":
                Commands.Rhombus_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Rhombus()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Rhombus();
    }
    public static void Geometry_Triangle()
    {
        Console.WriteLine();
        Console.WriteLine(" -Triangle-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Triangle_P();
                break;
            case "s":
                Commands.Triangle_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Triangle()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Triangle();
    }
    public static void Geometry_Trapezoid()
    {
        Console.WriteLine();
        Console.WriteLine(" -Trapezoid-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Trapezoid_P();
                break;
            case "s":
                Commands.Trapezoid_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Trapezoid()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Trapezoid();
    }
    public static void Geometry_Pentagon()
    {
        Console.WriteLine();
        Console.WriteLine(" -Pentagon-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Pentagon_P();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Pentagon()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Pentagon();
    }
    public static void Geometry_Hexagon()
    {
        Console.WriteLine();
        Console.WriteLine(" -Hexagon-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Hexagon_P();
                break;
            case "s":
                Commands.Hexagon_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Hexagon()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Hexagon();
    }
    public static void Geometry_Octagonal()
    {
        Console.WriteLine();
        Console.WriteLine(" -Octagonal-");
        Console.WriteLine();
        Console.WriteLine(" -P");
        Console.WriteLine();
        Console.WriteLine(" -S");
        Console.WriteLine();
        Console.Write(" Enter: ");
        var Select = Console.ReadLine().Trim().ToLower();
        switch (Select)
        {
            case "p":
                Commands.Octagonal_P();
                break;
            case "s":
                Commands.Octagonal_S();
                break;
            default:
                Errors.error_DefaultText();
                break;
            case "break":
            case "00":
                Shell.Shell.Break();
                break;
        }
    }
    public static void Set_Octagonal()
    {
        ++count;
        history.Add(" -Geometry");
        Commands.Geometry_Octagonal();
    }
    public static void Whoami()
    {
        ++count;
        history.Add(" -Whoami");
        Console.WriteLine();
        Console.WriteLine(" UserName: " + Environment.UserName);
        Console.WriteLine(" HostName: " + Environment.UserDomainName);
        Shell.Shell.Break();
    }
    public static void Whoami_username()
    {
        ++count;
        history.Add(" -Whoami");
        Console.WriteLine();
        Console.WriteLine(" UserName: " + Environment.UserName);
        Shell.Shell.Break();
    }
    public static void Whoami_hostname()
    {
        ++count;
        history.Add(" -Whoami");
        Console.WriteLine();
        Console.WriteLine(" HostName: " + Environment.UserDomainName);
        Shell.Shell.Break();
    }
    public static void UName()
    {
        ++count;
        history.Add(" -Uname");
        Console.WriteLine();
        Console.WriteLine(" " + Environment.OSVersion.Platform);
        Shell.Shell.Break();
    }
    public static void Sqrt()
    {
        ++count;
        history.Add(" -Sqrt");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double a;
        bool flag = double.TryParse(Console.ReadLine(), out a);
        if (flag == true)
        {
            Console.WriteLine();
            Console.WriteLine(" √{0} = " + Math.Sqrt(a), a);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Round()
    {
        ++count;
        history.Add(" -Round");
        Console.WriteLine();
        Console.Write(" Enter Number: ");
        double a;
        bool flag = double.TryParse(Console.ReadLine(), out a);
        if (flag == true)
        {
            Console.WriteLine();
            Console.WriteLine(" Round Of {0} Is {1}", a, Math.Round(a));
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Pwd()
    {
        ++count;
        history.Add(" -Pwd");
        Console.WriteLine();
        Console.WriteLine(" " + storage_address);
        Console.WriteLine();
        Console.WriteLine(" Clude OS Only Work In This Folder For More");
        Console.WriteLine(" Security.");
        Shell.Shell.Break();
    }
    public static void War()
    {
        ++count;
        history.Add(" -War");
        short playerHealth = 100;
        short enemyHealth = 100;
        Random rand = new Random();
        Console.WriteLine();
        Console.WriteLine(" Welcome To War Game.");
        Console.WriteLine();
        while (playerHealth > 0 && enemyHealth > 0)
        {
            Console.WriteLine($" Player Health: {playerHealth}");
            Console.WriteLine($" Enemy  Health: {enemyHealth}");
            Console.WriteLine();
            Console.Write(" Choose Action, (1 = Attack),(2 = Heal): ");
            string choice = Console.ReadLine().Trim();
            Console.WriteLine();
            if (choice == "1")
            {
                byte damage = Convert.ToByte(rand.Next(10, 21));
                enemyHealth -= damage;
                Console.WriteLine($"  You Attacked Enemy & Dealt {damage} Damage!");
            }
            else if (choice == "2")
            {
                byte healthGain = Convert.ToByte(rand.Next(10, 21));
                playerHealth += healthGain;
                Console.WriteLine($"  You Healed YourSelf & Gained {healthGain} Health!");
            }
            else
            {
                Console.WriteLine("  Invalid Choice!");
            }
            if (enemyHealth <= 0)
            {
                Console.WriteLine();
                Console.WriteLine(" You Win The Game.");
                break;
            }
            byte enemyChoice = Convert.ToByte(rand.Next(9));
            switch (enemyChoice)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                    byte enemyDamage = Convert.ToByte(rand.Next(10, 21));
                    playerHealth -= enemyDamage;
                    Console.WriteLine($"  Enemy Attacked You & Dealt {enemyDamage} Damage!");
                    break;
                case 7:
                case 8:
                case 9:
                    byte enemyHealthGain = Convert.ToByte(rand.Next(10, 21));
                    enemyHealth += enemyHealthGain;
                    Console.WriteLine($"  Enemy Healed & Gained {enemyHealthGain} Health!");
                    break;
            }
            if (playerHealth <= 0)
            {
                Console.WriteLine();
                Console.WriteLine(" Game Over.");
                break;
            }
            Console.WriteLine("===========================================");
        }
        Shell.Shell.Break();
    }
    public static void Tag()
    {
        ++count;
        history.Add(" -Tag");
        Console.WriteLine();
        Console.WriteLine(" Enter Home,Clear,ClearAll To Clear Tag.");
        Console.WriteLine();
        Console.Write(" Enter Tag: ");
        tag_text = Console.ReadLine().Trim();
        if (tag_text == "")
        {
            Errors.error_EnterTag();
        }
        else
        {
            Homes.Home_Tag();
        }
    }
    public static void Letter_A()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" A = 1");
        Shell.Shell.Break();
    }
    public static void Letter_1()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 1 = A");
        Shell.Shell.Break();
    }
    public static void Letter_B()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" B = 2");
        Shell.Shell.Break();
    }
    public static void Letter_2()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 2 = B");
        Shell.Shell.Break();
    }
    public static void Letter_C()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" C = 3");
        Shell.Shell.Break();
    }
    public static void Letter_3()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 3 = C");
        Shell.Shell.Break();
    }
    public static void Letter_D()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" D = 4");
        Shell.Shell.Break();
    }
    public static void Letter_4()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 4 = D");
        Shell.Shell.Break();
    }
    public static void Letter_E()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" E = 5");
        Shell.Shell.Break();
    }
    public static void Letter_5()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 5 = E");
        Shell.Shell.Break();
    }
    public static void Letter_F()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" F = 6");
        Shell.Shell.Break();
    }
    public static void Letter_6()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 6 = F");
        Shell.Shell.Break();
    }
    public static void Letter_G()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" G = 7");
        Shell.Shell.Break();
    }
    public static void Letter_7()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 7 = G");
        Shell.Shell.Break();
    }
    public static void Letter_H()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" H = 8");
        Shell.Shell.Break();
    }
    public static void Letter_8()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 8 = H");
        Shell.Shell.Break();
    }
    public static void Letter_I()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" I = 9");
        Shell.Shell.Break();
    }
    public static void Letter_9()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 9 = I");
        Shell.Shell.Break();
    }
    public static void Letter_J()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" J = 10");
        Shell.Shell.Break();
    }
    public static void Letter_10()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 10 = J");
        Shell.Shell.Break();
    }
    public static void Letter_K()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" K = 11");
        Shell.Shell.Break();
    }
    public static void Letter_11()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 11 = K");
        Shell.Shell.Break();
    }
    public static void Letter_L()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" L = 12");
        Shell.Shell.Break();
    }
    public static void Letter_12()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 12 = L");
        Shell.Shell.Break();
    }
    public static void Letter_M()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" M = 13");
        Shell.Shell.Break();
    }
    public static void Letter_13()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 13 = M");
        Shell.Shell.Break();
    }
    public static void Letter_N()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" N = 14");
        Shell.Shell.Break();
    }
    public static void Letter_14()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 14 = N");
        Shell.Shell.Break();
    }
    public static void Letter_O()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" O = 15");
        Shell.Shell.Break();
    }
    public static void Letter_15()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 15 = O");
        Shell.Shell.Break();
    }
    public static void Letter_P()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" P = 16");
        Shell.Shell.Break();
    }
    public static void Letter_16()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 16 = P");
        Shell.Shell.Break();
    }
    public static void Letter_Q()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" Q = 17");
        Shell.Shell.Break();
    }
    public static void Letter_17()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 17 = Q");
        Shell.Shell.Break();
    }
    public static void Letter_R()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" R = 18");
        Shell.Shell.Break();
    }
    public static void Letter_18()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 18 = R");
        Shell.Shell.Break();
    }
    public static void Letter_S()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" S = 19");
        Shell.Shell.Break();
    }
    public static void Letter_19()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 19 = S");
        Shell.Shell.Break();
    }
    public static void Letter_T()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" T = 20");
        Shell.Shell.Break();
    }
    public static void Letter_20()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 20 = T");
        Shell.Shell.Break();
    }
    public static void Letter_U()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" U = 21");
        Shell.Shell.Break();
    }
    public static void Letter_21()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 21 = U");
        Shell.Shell.Break();
    }
    public static void Letter_V()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" V = 22");
        Shell.Shell.Break();
    }
    public static void Letter_22()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 22 = V");
        Shell.Shell.Break();
    }
    public static void Letter_W()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" W = 23");
        Shell.Shell.Break();
    }
    public static void Letter_23()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 23 = W");
        Shell.Shell.Break();
    }
    public static void Letter_X()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" X = 24");
        Shell.Shell.Break();
    }
    public static void Letter_24()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 24 = X");
        Shell.Shell.Break();
    }
    public static void Letter_Y()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" Y = 25");
        Shell.Shell.Break();
    }
    public static void Letter_25()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 25 = Y");
        Shell.Shell.Break();
    }
    public static void Letter_Z()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" Z = 26");
        Shell.Shell.Break();
    }
    public static void Letter_26()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" 26 = Z");
        Shell.Shell.Break();
    }
    public static void Letter_Total()
    {
        ++count;
        history.Add(" -Letter");
        Console.WriteLine();
        Console.WriteLine(" Total Letters = 26");
        Shell.Shell.Break();
    }
    public static void Music()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        ushort i;
        Console.WriteLine(" Enter Break To Exit.");
        for (i = 0; i < 36000; i++)
        {
            Console.Write(" Enter Any Key To Play Sound: ");
            string key = Console.ReadLine().ToLower().Trim();
            switch (key)
            {
                case "":
                    Console.WriteLine();
                    Console.WriteLine(" Key Not Found.");
                    break;
                default:
                    Console.WriteLine();
                    Console.WriteLine(" Key Not Found.");
                    break;
                case "break":
                case "00":
                    i = 37000;
                    Shell.Shell.Break();
                    break;
                case "custom":
                    Console.WriteLine();
                    Console.Write(" Enter Sound Number: ");
                    double n;
                    bool op = double.TryParse(Console.ReadLine(), out n);
                    if (op == true)
                    {
                        Console.Beep(Convert.ToInt32(n), 50);
                    }
                    else
                    {
                        i = 37000;
                        Errors.error_TypeNumber();
                    }
                    break;
                case "1":
                case "!":
                    Console.Beep(100, 50);
                    break;
                case "2":
                case "@":
                    Console.Beep(200, 50);
                    break;
                case "3":
                case "#":
                    Console.Beep(300, 50);
                    break;
                case "4":
                case "$":
                    Console.Beep(400, 50);
                    break;
                case "5":
                case "%":
                    Console.Beep(500, 50);
                    break;
                case "6":
                case "^":
                    Console.Beep(600, 50);
                    break;
                case "7":
                case "&":
                    Console.Beep(700, 50);
                    break;
                case "8":
                case "*":
                    Console.Beep(800, 50);
                    break;
                case "9":
                case "(":
                    Console.Beep(900, 50);
                    break;
                case "0":
                case ")":
                    Console.Beep(1000, 50);
                    break;
                case "q":
                    Console.Beep(1100, 50);
                    break;
                case "w":
                    Console.Beep(1200, 50);
                    break;
                case "e":
                    Console.Beep(1300, 50);
                    break;
                case "r":
                    Console.Beep(1400, 50);
                    break;
                case "t":
                    Console.Beep(1500, 50);
                    break;
                case "y":
                    Console.Beep(1600, 50);
                    break;
                case "u":
                    Console.Beep(1700, 50);
                    break;
                case "i":
                    Console.Beep(1800, 50);
                    break;
                case "o":
                    Console.Beep(1900, 50);
                    break;
                case "p":
                    Console.Beep(2000, 50);
                    break;
                case "a":
                    Console.Beep(2100, 50);
                    break;
                case "s":
                    Console.Beep(2200, 50);
                    break;
                case "d":
                    Console.Beep(2300, 50);
                    break;
                case "f":
                    Console.Beep(2400, 50);
                    break;
                case "g":
                    Console.Beep(2500, 50);
                    break;
                case "h":
                    Console.Beep(2600, 50);
                    break;
                case "j":
                    Console.Beep(2700, 50);
                    break;
                case "k":
                    Console.Beep(2800, 50);
                    break;
                case "l":
                    Console.Beep(2900, 50);
                    break;
                case "z":
                    Console.Beep(3000, 50);
                    break;
                case "x":
                    Console.Beep(3100, 50);
                    break;
                case "c":
                    Console.Beep(3200, 50);
                    break;
                case "v":
                    Console.Beep(3300, 50);
                    break;
                case "b":
                    Console.Beep(3400, 50);
                    break;
                case "n":
                    Console.Beep(3500, 50);
                    break;
                case "m":
                    Console.Beep(3600, 50);
                    break;
                case ",":
                    Console.Beep(3700, 50);
                    break;
                case ".":
                    Console.Beep(3800, 50);
                    break;
            }
            Console.WriteLine();
        }
    }
    public static void music_1()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(100, 50);
        Shell.Shell.Break();
    }
    public static void music_2()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(200, 50);
        Shell.Shell.Break();
    }
    public static void music_3()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(300, 50);
        Shell.Shell.Break();
    }
    public static void music_4()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(400, 50);
        Shell.Shell.Break();
    }
    public static void music_5()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(500, 50);
        Shell.Shell.Break();
    }
    public static void music_6()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(600, 50);
        Shell.Shell.Break();
    }
    public static void music_7()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(700, 50);
        Shell.Shell.Break();
    }
    public static void music_8()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(800, 50);
        Shell.Shell.Break();
    }
    public static void music_9()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(900, 50);
        Shell.Shell.Break();
    }
    public static void music_0()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1000, 50);
        Shell.Shell.Break();
    }
    public static void music_q()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1100, 50);
        Shell.Shell.Break();
    }
    public static void music_w()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1200, 50);
        Shell.Shell.Break();
    }
    public static void music_e()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1300, 50);
        Shell.Shell.Break();
    }
    public static void music_r()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1400, 50);
        Shell.Shell.Break();
    }
    public static void music_t()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1500, 50);
        Shell.Shell.Break();
    }
    public static void music_y()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1600, 50);
        Shell.Shell.Break();
    }
    public static void music_u()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1700, 50);
        Shell.Shell.Break();
    }
    public static void music_i()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1800, 50);
        Shell.Shell.Break();
    }
    public static void music_o()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(1900, 50);
        Shell.Shell.Break();
    }
    public static void music_p()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2000, 50);
        Shell.Shell.Break();
    }
    public static void music_a()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2100, 50);
        Shell.Shell.Break();
    }
    public static void music_s()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2200, 50);
        Shell.Shell.Break();
    }
    public static void music_d()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2300, 50);
        Shell.Shell.Break();
    }
    public static void music_f()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2400, 50);
        Shell.Shell.Break();
    }
    public static void music_g()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2500, 50);
        Shell.Shell.Break();
    }
    public static void music_h()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2600, 50);
        Shell.Shell.Break();
    }
    public static void music_j()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2700, 50);
        Shell.Shell.Break();
    }
    public static void music_k()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2800, 50);
        Shell.Shell.Break();
    }
    public static void music_l()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(2900, 50);
        Shell.Shell.Break();
    }
    public static void music_z()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3000, 50);
        Shell.Shell.Break();
    }
    public static void music_x()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3100, 50);
        Shell.Shell.Break();
    }
    public static void music_c()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3200, 50);
        Shell.Shell.Break();
    }
    public static void music_v()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3300, 50);
        Shell.Shell.Break();
    }
    public static void music_b()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3400, 50);
        Shell.Shell.Break();
    }
    public static void music_n()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3500, 50);
        Shell.Shell.Break();
    }
    public static void music_m()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.WriteLine(" Sound Played.");
        Console.Beep(3600, 50);
        Shell.Shell.Break();
    }
    public static void Music_Custom()
    {
        ++count;
        history.Add(" -Music");
        Console.WriteLine();
        Console.Write(" Enter Sound Number: ");
        double n;
        bool op = double.TryParse(Console.ReadLine(), out n);
        if (op == true)
        {
            Console.Beep(Convert.ToInt32(n), 50);
            Shell.Shell.Break();
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Paint()
    {
        ++count;
        history.Add(" -Paint");
        Console.WriteLine();
        Console.Write(" Enter Lines: ");
        int line;
        bool op = int.TryParse(Console.ReadLine(), out line);
        if (op == true)
        {
            if (line <= 0)
            {
                Errors.error_NumberNoLimite();
            }
            else
            {
                Console.WriteLine();
                string[] text = new string[line];
                for (int i = 0; i < line; i++)
                {
                    Console.Write(" Enter Line {0} Text: ", i + 1);
                    text[i] = Console.ReadLine();
                }
                Console.WriteLine();
                Console.Write(" Enter Color: ");
                string color = Console.ReadLine().Trim().ToLower();
                switch (color)
                {
                    case "random":
                        {
                            Commands.Random_Color_Sys();
                        }
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    case "red":
                        switch (colorCH)
                        {
                            case "red":
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                break;
                        }
                        break;
                    case "blue":
                        switch (colorCH)
                        {
                            case "blue":
                                Console.ForegroundColor = ConsoleColor.DarkBlue;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Blue;
                                break;
                        }
                        break;
                    case "cyan":
                        switch (colorCH)
                        {
                            case "cyan":
                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                break;
                        }
                        break;
                    case "gray":
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    case "green":
                        switch (colorCH)
                        {
                            case "green":
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Green;
                                break;
                        }
                        break;
                    case "white":
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    case "yellow":
                        switch (colorCH)
                        {
                            case "yellow":
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                        }
                        break;
                    case "magenta":
                        switch (colorCH)
                        {
                            case "magenta":
                                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Magenta;
                                break;
                        }
                        break;
                    case "darkred":
                    case "dark_red":
                    case "dark red":
                        switch (colorCH)
                        {
                            case "darkred":
                                Console.ForegroundColor = ConsoleColor.Red;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                break;
                        }
                        break;
                    case "darkblue":
                    case "dark_blue":
                    case "dark blue":
                        switch (colorCH)
                        {
                            case "darkblue":
                                Console.ForegroundColor = ConsoleColor.Blue;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkBlue;
                                break;
                        }
                        break;
                    case "darkcyan":
                    case "dark_cyan":
                    case "dark cyan":
                        switch (colorCH)
                        {
                            case "darkcyan":
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                break;
                        }
                        break;
                    case "darkgray":
                    case "dark_gray":
                    case "dark gray":
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    case "darkgreen":
                    case "dark_green":
                    case "dark green":
                        switch (colorCH)
                        {
                            case "darkgreen":
                                Console.ForegroundColor = ConsoleColor.Green;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkGreen;
                                break;
                        }
                        break;
                    case "darkyellow":
                    case "dark_yellow":
                    case "dark yellow":
                        switch (colorCH)
                        {
                            case "darkyellow":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                        }
                        break;
                    case "darkmagenta":
                    case "dark_magenta":
                    case "dark magenta":
                        switch (colorCH)
                        {
                            case "darkmagenta":
                                Console.ForegroundColor = ConsoleColor.Magenta;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                break;
                        }
                        break;

                }
                Console.WriteLine();
                foreach (var item in text)
                {
                    Console.WriteLine(item);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Shell.Shell.Break();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Random_Color_Sys()
    {
        Random rnd = new Random();
        sbyte n = Convert.ToSByte(rnd.Next(14));
        switch (n)
        {
            case 0:
                switch (colorCH)
                {
                    case "darkgreen":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                }
                break;
            case 1:
                switch (colorCH)
                {
                    case "blue":
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                }
                break;
            case 2:
                switch (colorCH)
                {
                    case "red":
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }
                break;
            case 3:
                switch (colorCH)
                {
                    case "yellow":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                }
                break;
            case 4:
                switch (colorCH)
                {
                    case "magenta":
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                }
                break;
            case 5:
                switch (colorCH)
                {
                    case "darkred":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                }
                break;
            case 6:
                switch (colorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                break;
            case 7:
                switch (colorCH)
                {
                    case "green":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                }
                break;
            case 8:
                switch (colorCH)
                {
                    case "darkyellow":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                }
                break;
            case 10:
                switch (colorCH)
                {
                    case "darkmagenta":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                }
                break;
            case 11:
                switch (colorCH)
                {
                    case "darkcyan":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                }
                break;
            case 13:
                switch (colorCH)
                {
                    case "darkblue":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                }
                break;
            case 12:
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            case 9:
                Console.ForegroundColor = ConsoleColor.DarkGray;
                break;
        }
    }
    public static void Sleep()
    {
        ++count;
        history.Add(" -Sleep");
        Console.WriteLine();
        Console.Write(" Enter Time For Sleep(s): ");
        double time;
        bool flag = double.TryParse(Console.ReadLine(), out time);
        if (flag == true)
        {
            if (time < 1)
            {
                Errors.error_NumberNoLimite();
            }
            else
            {
                double time2 = time * 1000;
                Thread.Sleep(Convert.ToInt32(time2));
                Shell.Shell.Break();
            }
        }
        else
        {
            Errors.error_TypeNumber();
        }
    }
    public static void Web()
    {
        ++count;
        history.Add(" -Web");
        Process.Start("chrome.exe", "http://www.google.com");
        Console.WriteLine();
        Console.WriteLine(" Google Browser Loaded.");
        Console.ForegroundColor = ConsoleColor.White;
        Shell.Shell.Break();
    }











































}
