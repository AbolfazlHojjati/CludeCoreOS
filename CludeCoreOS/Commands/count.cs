using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public enum countMode
        {
            byLength,
            byParts
        };
        public static void count(string input, countMode mode)
        {
            History.Add("count");
            switch (mode)
            {
                case countMode.byLength:
                    Console.WriteLine(input.Trim().Length);
                    Result = input.Trim().Length.ToString();
                    break;
                case countMode.byParts:
                    int lines = input.Split(new string[] {"\r\n", "\n"}, StringSplitOptions.None).Length;
                    if (lines == 1)
                    {
                        string[] parts = input.Split(' ');
                        uint count = 0;
                        foreach (var part in parts)
                        {
                            if (string.IsNullOrWhiteSpace(part.Trim())) { }
                            else
                            {
                                count++;
                            }
                        }
                        Console.WriteLine(count);
                        Result = count.ToString();
                    }
                    else if (lines >= 2)
                    {
                        lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).Length;
                        Console.WriteLine(lines);
                        Result = lines.ToString();
                    }
                    else
                    {
                        Console.WriteLine(0);
                    }                        
                    break;
            }
        }
    }
}
