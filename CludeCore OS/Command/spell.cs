using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void spell(string text)
        {
            History.Add("spell");
            string arg = "";
            text = text.Trim();
            char[] word = text.ToCharArray();
            foreach (var item in word)
            {
                Console.WriteLine(item);
                arg += item + Environment.NewLine;
            }
            Console.WriteLine();
            Console.WriteLine("This Text Has {0} Character.", text.Length);
            Result = arg;
        }
    }
}
