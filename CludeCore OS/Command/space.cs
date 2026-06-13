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
                double range = Convert.ToDouble(number);
                for (int i = 1; i <= (int)range; i++)
                {
                    Console.WriteLine();
                }
                Result = ((int)range).ToString();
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
