using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void reverse(string text)
        {
            History.Add("reverse");
            text = text.Trim();
            char[] word = text.ToCharArray();
            int character = text.Length;
            string text_reverse = "";
            for (int i = character; i > 0; i--)
            {
                text_reverse += word[i - 1];
            }
            Console.WriteLine(text_reverse);
            Result = text_reverse;
        }
    }
}
