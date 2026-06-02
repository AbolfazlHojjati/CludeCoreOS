using System;

namespace Break_Language
{

    public class sleep_class : Code
    {
        public static void sleep_method()
        {
            SetUp.banner("sleep", 1);
            Console.Write("Enter Time Number: ");
            string select = Console.ReadLine().Trim();
            switch (select)
            {
               
                case "$$random":
                    sleep_list[count] = -1000;
                    break;
                case "$$pi":
                    sleep_list[count] = LocalVar.var_pi_number * 1000;
                    break;
                default:
                    try
                    {
                        int time = Convert.ToInt32(select);
                        if (time <= 0)
                        {
                            Error.number_is_not_limited_number();
                        }
                        else
                        {
                            sleep_list[count] = time * 1000;
                        }
                    }
                    catch (FormatException)
                    {
                        Error.type_time_for_sleep();
                    }
                    break;
            }
        }
    }
}
