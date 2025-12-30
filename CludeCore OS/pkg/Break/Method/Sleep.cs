using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Text;
using System.Net;
using System.Diagnostics;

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
                case "$$num":
                case "$$number":
                    SetUp.banner("number id", 2);
                    Console.Write("$$: ");
                    int varnum1;
                    bool flag1 = int.TryParse(Console.ReadLine(), out varnum1);
                    if (flag1 == true)
                    {
                        try
                        {
                            if (number_list[varnum1] <= 0)
                            {
                                Error.number_is_not_limited_number();
                            }
                            else
                            {
                                sleep_list[count] = number_list[varnum1] * 1000;
                            }
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.number_not_found();
                        }
                    }
                    else
                    {
                        Error.type_id_of_number();
                    }
                    break;
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int varnum2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out varnum2);
                    if (flag2 == true)
                    {
                        try
                        {
                            if (Convert.ToDouble(string_list[varnum2]) <= 0)
                            {
                                Error.number_is_not_limited_number();
                            }
                            else
                            {
                                sleep_list[count] = Convert.ToDouble(string_list[varnum2]) * 1000;
                            }
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                        catch (FormatException)
                        {
                            Error.cant_convert_string_to_number();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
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
