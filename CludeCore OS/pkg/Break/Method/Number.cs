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
    public class number_class : Code
    {
        public static void new_number_method()
        {
            SetUp.banner("number", 1);
            Console.Write("$${0}: ", number_count);
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        number_list[number_count] = Convert.ToDouble(select);
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_number();
                    }
                    break;
                case "$$num":
                case "$$number":
                    SetUp.banner("number id", 2);
                    Console.Write("$$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            number_list[number_count] = number_list[var_num2];
                            SetUp.banner("number", 3);
                            Console.Write("$${0}: {1}", number_count, number_list[var_num2]);
                            Console.WriteLine();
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
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            number_list[number_count] = Convert.ToDouble(string_list[var_num3]);
                            SetUp.banner("number", 3);
                            Console.Write("$${0}: {1}", number_count, string_list[var_num3]);
                            Console.WriteLine();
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
                    LocalVar.random_number_localvar();
                    number_list[number_count] = LocalVar.var_random_number;
                    SetUp.banner("number", 2);
                    Console.Write("$${0}: {1}", number_count, LocalVar.var_random_number);
                    Console.WriteLine();
                    break;
                case "$$pi":
                    number_list[number_count] = Convert.ToInt32(LocalVar.var_pi_number);
                    SetUp.banner("number", 2);
                    Console.Write("$${0}: {1}", number_count, LocalVar.var_pi_number);
                    Console.WriteLine();
                    break;
            }
        }

        public static void pointer_number_method()
        {
            SetUp.banner("number id", 1);
            Console.Write("$$: ");
            int var_num;
            double num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                SetUp.banner("number", 2);
                Console.Write("$${0}: {1}", var_num, number_list[var_num]);
                Console.WriteLine();
                SetUp.banner("number", 3);
                Console.Write("Enter New For $${0}: ", var_num);
                string select = Console.ReadLine().Trim();
                switch (select)
                {
                    default:
                        try
                        {
                            number_list[var_num] = Convert.ToDouble(select);
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_number();
                        }
                        break;
                    case "$$num":
                    case "$$number":
                        SetUp.banner("number id", 4);
                        Console.Write("$$: ");
                        int var_num2;
                        bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                        if (flag2 == true)
                        {
                            try
                            {
                                number_list[var_num] = number_list[var_num2];
                                SetUp.banner("number", 5);
                                Console.Write("$${0}: {1}", var_num, number_list[var_num2]);
                                Console.WriteLine();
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
                        SetUp.banner("string id", 4);
                        Console.Write("$: ");
                        int var_num3;
                        bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                        if (flag3 == true)
                        {
                            try
                            {
                                number_list[var_num] = Convert.ToDouble(string_list[var_num3]);
                                SetUp.banner("number", 5);
                                Console.Write("$${0}: {1}", var_num, string_list[var_num3]);
                                Console.WriteLine();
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
                        LocalVar.random_number_localvar();
                        number_list[var_num] = LocalVar.var_random_number;
                        SetUp.banner("number", 4);
                        Console.Write("$${0}: {1}", var_num, LocalVar.var_random_number);
                        Console.WriteLine();
                        break;
                    case "$$pi":
                        number_list[var_num] = Convert.ToInt32(LocalVar.var_pi_number);
                        SetUp.banner("number", 4);
                        Console.Write("$${0}: {1}", var_num, LocalVar.var_pi_number);
                        Console.WriteLine();
                        break;
                }
            }
            else
            {
                Error.type_id_of_number();
            }
        }
        public static void new_number_random_method()
        {
            SetUp.banner("random", 1);
            Console.Write("Enter Range 1 Number: ");
            int range1 = 0, range2 = 0;
            uint check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
            {
                default:
                    try
                    {
                        range1 = Convert.ToInt32(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
                    }
                    break;
                case "$$num":
                case "$$number":
                    SetUp.banner("number id", 2);
                    Console.Write("$$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            range1 = Convert.ToInt32(number_list[var_num2]);
                            check++;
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
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            range1 = Convert.ToInt32(string_list[var_num3]);
                            check++;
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
                    LocalVar.random_number_localvar();
                    range1 = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range1 = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
            }
            if (check == 1)
            {
                SetUp.banner("random", 3);
                Console.Write("Enter Range 2 Number: ");
                string select2 = Console.ReadLine().Trim();
                switch (select2)
                {
                    default:
                        try
                        {
                            range2 = Convert.ToInt32(select2);
                            check++;
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_range();
                        }
                        break;
                    case "$$num":
                    case "$$number":
                        SetUp.banner("number id", 4);
                        Console.Write("$$: ");
                        int var_num2;
                        bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                        if (flag2 == true)
                        {
                            try
                            {
                                range2 = Convert.ToInt32(number_list[var_num2]);
                                check++;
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
                        SetUp.banner("string id", 4);
                        Console.Write("$: ");
                        int var_num3;
                        bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                        if (flag3 == true)
                        {
                            try
                            {
                                range2 = Convert.ToInt32(string_list[var_num3]);
                                check++;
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
                        LocalVar.random_number_localvar();
                        range2 = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        range2 = Convert.ToInt32(LocalVar.var_pi_number);
                        check++;
                        break;
                }
                if (check == 2)
                {
                    Random rnd = new Random();
                    double num;
                    if (range1 < range2)
                    {
                        num = rnd.Next(range1, range2);
                    }
                    else
                    {
                        num = rnd.Next(range2, range1);
                    }
                    number_list[number_count] = num;
                    SetUp.banner("number", 5);
                    Console.Write("$${0}: {1}", number_count, num);
                    Console.WriteLine();
                }
            }
        }

        public static void number_next_method()
        {
            SetUp.banner("number id", 1);
            Console.Write("$$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    double num_pp = number_list[var_num];
                    num_pp++;
                    number_list[var_num] = num_pp;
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
        }
        public static void number_back_method()
        {
            SetUp.banner("number id", 1);
            Console.Write("$$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    double num_mm = number_list[var_num];
                    num_mm--;
                    number_list[var_num] = num_mm;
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
        }

    }
}