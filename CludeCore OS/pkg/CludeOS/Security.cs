using System;
using Home_Clear;
using System.Threading;

namespace Security
{
    public class CS
    {
        public static void Security()//CS Security
        {
            Console.Clear();
            Console.ResetColor();
            if (Commands.botCheck >= 10)
            {
                Console.Clear();
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" You Entered The Wrong Security Code 10");
                Console.WriteLine(" Times.");
                Console.WriteLine(" Please Exit & Try Again.");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("CS Security");
                Console.ReadKey();
                Environment.Exit(0);
            }
            else
            {
                Console.Title = " Clude OS";
                Random rnd = new Random();
                ushort A = Convert.ToUInt16(rnd.Next(1000, 9999));
                Console.WriteLine();
                Console.Write(" Welcome To CLUDE OS             ");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine(@"  ____ _           _       ___  ____");
                Console.WriteLine(@" / ___| |_   _  __| | ___ / _ \/ ___|");
                Console.WriteLine(@"| |   | | | | |/ _` |/ _ \ | | \___ \");
                Console.WriteLine(@"| |___| | |_| | (_| |  __/ |_| |___)|");
                Console.WriteLine(@" \____|_|\__,_|\__,_|\___|\___/|____/");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.Write(" Security Code: {0}", A);
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.Write(" Enter Security Code: ");
                string Code = Console.ReadLine().Trim().ToLower();
                Console.WriteLine();
                Console.WriteLine();
                if (Code == "exit")
                {
                    Environment.Exit(0);
                }
                if (Code == A.ToString())
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(" Security Code Is True.");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.ResetColor();
                    Thread.Sleep(70);
                    Homes.Home();
                }
                if (Code != A.ToString())
                {
                    ++Commands.botCheck;
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Security Code Is Wrong.");
                    Console.ResetColor();
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine(" Press Any Key To Continue: ");
                    Console.ReadKey();
                    Security();
                }
            }
        }
    }
}























