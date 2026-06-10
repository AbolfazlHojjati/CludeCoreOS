using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void space(string number)
        {
            History.Add("space");
            number = number.Trim();
            try
            {
                uint range = Convert.ToUInt32(number);
                for (int i = 1; i <= range; i++)
                {
                    Console.WriteLine();
                }
                Result = range.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
    }
}
