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
using System.Data;

namespace Break_Language
{

    public class math_class : Code
    {

        public static void math_system_method(string mode)
        {
            SetUp.banner("math", 1);
            Console.Write("Enter A Number: ");
            double a = 0;
            double b = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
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
                            a = number_list[varnum1];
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
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            a = Convert.ToDouble(string_list[var_num2]);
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
                    a = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    a = LocalVar.var_pi_number;
                    check++;
                    break;
                default:
                    try
                    {
                        a = Convert.ToDouble(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_a();
                    }
                    break;
            }
            if (check == 1)
            {
                SetUp.banner("math", 3);
                Console.Write("Enter B Number: ");
                string select2 = Console.ReadLine().Trim();
                switch (select2)
                {
                    case "$$num":
                    case "$$number":
                        SetUp.banner("number id", 4);
                        Console.Write("$$: ");
                        int varnum2;
                        bool flag3 = int.TryParse(Console.ReadLine(), out varnum2);
                        if (flag3 == true)
                        {
                            try
                            {
                                b = number_list[varnum2];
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
                        int var_num2;
                        bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                        if (flag2 == true)
                        {
                            try
                            {
                                b = Convert.ToDouble(string_list[var_num2]);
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
                        b = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        b = LocalVar.var_pi_number;
                        check++;
                        break;
                    default:
                        try
                        {
                            b = Convert.ToDouble(select2);
                            check++;
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_b();
                        }
                        break;
                }
                if (check == 2)
                {
                    if (mode == "add")
                    {
                        double result = a + b;
                        number_list[number_count] = result;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result);
                        Console.WriteLine();
                    }
                    if (mode == "sub")
                    {
                        double result = a - b;
                        number_list[number_count] = result;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result);
                        Console.WriteLine();
                    }
                    if (mode == "div")
                    {
                        double result = a / b;
                        number_list[number_count] = result;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result);
                        Console.WriteLine();
                    }
                    if (mode == "mul")
                    {
                        double result = a * b;
                        number_list[number_count] = result;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result);
                        Console.WriteLine();
                    }
                    if (mode == "pow")
                    {
                        double result = Math.Pow(a, b);
                        number_list[number_count] = result;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result);
                        Console.WriteLine();
                    }
                    if (mode == "avg")
                    {
                        double result = a + b;
                        double result2 = result / 2;
                        number_list[number_count] = result2;
                        SetUp.banner("math result", 5);
                        Console.Write("$${0}: {1}", number_count, result2);
                        Console.WriteLine();
                    }

                }
            }
        }

        public static void math_sqrt_method()
        {
            SetUp.banner("math", 1);
            Console.Write("Enter A Number: ");
            double a = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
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
                            a = number_list[varnum1];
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
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            a = Convert.ToDouble(string_list[var_num2]);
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
                    a = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    a = LocalVar.var_pi_number;
                    check++;
                    break;
                default:
                    try
                    {
                        a = Convert.ToDouble(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_a();
                    }
                    break;
            }
            if (check == 1)
            {
                double result = Math.Sqrt(a);
                number_list[number_count] = result;
                SetUp.banner("math result", 3);
                Console.Write("$${0}: {1}", number_count, result);
                Console.WriteLine();
            }
        }

        public static void math_abs_method()
        {
            SetUp.banner("math", 1);
            Console.Write("Enter A Number: ");
            double a = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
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
                            a = number_list[varnum1];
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
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            a = Convert.ToDouble(string_list[var_num2]);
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
                    a = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    a = LocalVar.var_pi_number;
                    check++;
                    break;
                default:
                    try
                    {
                        a = Convert.ToDouble(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_a();
                    }
                    break;
            }
            if (check == 1)
            {
                double result = Math.Abs(a);
                number_list[number_count] = result;
                SetUp.banner("math result", 3);
                Console.Write("$${0}: {1}", number_count, result);
                Console.WriteLine();
            }
        }

        public static void math_round_method()
        {
            SetUp.banner("math", 1);
            Console.Write("Enter A Number: ");
            double a = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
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
                            a = number_list[varnum1];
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
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            a = Convert.ToDouble(string_list[var_num2]);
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
                    a = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    a = LocalVar.var_pi_number;
                    check++;
                    break;
                default:
                    try
                    {
                        a = Convert.ToDouble(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_a();
                    }
                    break;
            }
            if (check == 1)
            {
                double result = Math.Round(a);
                number_list[number_count] = result;
                SetUp.banner("math result", 3);
                Console.Write("$${0}: {1}", number_count, result);
                Console.WriteLine();
            }
        }















    }
}

