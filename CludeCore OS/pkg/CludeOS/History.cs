using System;

namespace HistoryCommand
{

    public class History : Commands
    {
        public static void ClearHistory()
        {
            history.Clear();
            count = 0;
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" History Cleared!");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void HistoryCode()
        {
            ++count;
            history.Add(" --History");
            History c1 = new History();
            Console.WriteLine();
            Console.Write(" You Used ");
            c1.CountHistory();
            Console.Write(" Commands.");
            Console.WriteLine();
            Console.WriteLine();
            foreach (var item in history)
            {
                Console.WriteLine(item);
            }
            Shell.Shell.Break();
        }
        public void CountHistory()
        {
            Console.Write(count);
        }









    }

}

