using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void history()
        {
            int i = 1;
            string text = "";
            foreach (var item in History)
            {
                Console.WriteLine("{0} -{1}", i, item);
                text += item + Environment.NewLine;
                i++;
            }
            Result = text;
        }
        public static void history_clear()
        {
            History.Clear();
        }
        public static void history_save()
        {
            int i = 1;
            string text = "";
            File.WriteAllText(Core_Address + "history.txt", "");
            foreach (var item in History)
            {
                File.AppendAllText(Core_Address + "history.txt", i + " -" + item + Environment.NewLine);
                text += item + Environment.NewLine;
                i++;
            }
            Result = text;
        }
    }
}
