using System;

namespace Break_Language
{
    public class draw_class : Code
    {
        public static void draw_line_method()
        {
            SetUp.banner("draw", 1);
            Console.Write("Enter X1 Number: ");
            int x1 = 0; int x2 = 0; int y1 = 0; int y2 = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
            {
               
                case "$$random":
                    LocalVar.random_number_localvar();
                    x1 = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    x1 = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
                default:
                    try
                    {
                        x1 = Convert.ToInt32(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_points();
                    }
                    break;
            }
            if (check == 1 && x1 >= 0)
            {
                SetUp.banner("draw", 3);
                Console.Write("Enter Y1 Number: ");
                string select2 = Console.ReadLine().Trim();
                switch (select2)
                {
                   
                    case "$$random":
                        LocalVar.random_number_localvar();
                        y1 = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        y1 = Convert.ToInt32(LocalVar.var_pi_number);
                        check++;
                        break;
                    default:
                        try
                        {
                            y1 = Convert.ToInt32(select2);
                            check++;
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_points();
                        }
                        break;
                }
                if (check == 2 && y1 >= 0)
                {
                    SetUp.banner("draw", 5);
                    Console.Write("Enter X2 Number: ");
                    string select3 = Console.ReadLine().Trim();
                    switch (select3)
                    {
                      
                        case "$$random":
                            LocalVar.random_number_localvar();
                            x2 = LocalVar.var_random_number;
                            check++;
                            break;
                        case "$$pi":
                            x2 = Convert.ToInt32(LocalVar.var_pi_number);
                            check++;
                            break;
                        default:
                            try
                            {
                                x2 = Convert.ToInt32(select3);
                                check++;
                            }
                            catch (FormatException)
                            {
                                Error.type_number_for_points();
                            }
                            break;
                    }
                    if (check == 3 && x2 >= 0)
                    {
                        SetUp.banner("draw", 7);
                        Console.Write("Enter Y2 Number: ");
                        string select4 = Console.ReadLine().Trim();
                        switch (select4)
                        {
                          
                            case "$$random":
                                LocalVar.random_number_localvar();
                                y2 = LocalVar.var_random_number;
                                check++;
                                break;
                            case "$$pi":
                                y2 = Convert.ToInt32(LocalVar.var_pi_number);
                                check++;
                                break;
                            default:
                                try
                                {
                                    y2 = Convert.ToInt32(select4);
                                    check++;
                                }
                                catch (FormatException)
                                {
                                    Error.type_number_for_points();
                                }
                                break;
                        }
                        if (check == 4 && y2 >= 0)
                        {
                            SetUp.banner("color", 9);
                            Console.Write("Enter Color: ");
                            string color = "";
                            string color_select = Console.ReadLine().Trim();
                            switch (color_select)
                            {
                                case "random":
                                    color = "random";
                                    break;
                              
                                case "red":
                                    color = "red";
                                    break;
                                case "blue":
                                    color = "blue";
                                    break;
                                case "cyan":
                                    color = "cyan";
                                    break;
                                case "green":
                                    color = "green";
                                    break;
                                case "yellow":
                                    color = "yellow";
                                    break;
                                case "magenta":
                                    color = "magenta";
                                    break;
                                case "gray":
                                    color = "gray";
                                    break;
                                case "darkred":
                                case "dark red":
                                    color = "darkred";
                                    break;
                                case "darkblue":
                                case "dark blue":
                                    color = "darkblue";
                                    break;
                                case "darkcyan":
                                case "dark cyan":
                                    color = "darkcyan";
                                    break;
                                case "darkgreen":
                                case "dark green":
                                    color = "darkgreen";
                                    break;
                                case "darkyellow":
                                case "dark yellow":
                                    color = "darkyellow";
                                    break;
                                case "darkmagenta":
                                case "dark magenta":
                                    color = "darkmagenta";
                                    break;
                                case "darkgray":
                                case "dark gray":
                                    color = "darkgray";
                                    break;
                                default:
                                    color = "white";
                                    break;
                            }
                            draw_line_x1_list[count] = x1;
                            draw_line_x2_list[count] = x2;
                            draw_line_y1_list[count] = y1;
                            draw_line_y2_list[count] = y2;
                            draw_line_color_list[count] = color;

                        }
                        else
                        {
                            Error.number_is_not_limited_number();
                        }
                    }
                    else
                    {
                        Error.number_is_not_limited_number();
                    }
                }
                else
                {
                    Error.number_is_not_limited_number();
                }
            }
            else
            {
                Error.number_is_not_limited_number();
            }
        }

        public static void draw_line_random_method()
        {
            SetUp.banner("draw", 1);
            Console.Write("Enter Range Number: ");
            int range = 0;
            sbyte check = 0;
            string select = Console.ReadLine().Trim();
            switch (select)
            {
               
                case "$$random":
                    LocalVar.random_number_localvar();
                    range = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
                default:
                    try
                    {
                        range = Convert.ToInt32(select);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
                    }
                    break;
            }
            if (check == 1 && range >= 1)
            {
                SetUp.banner("color", 3);
                Console.Write("Enter Color: ");
                string color = "";
                string color_select = Console.ReadLine().Trim();
                switch (color_select)
                {
                    case "random":
                        color = "random";
                        break;
                   
                    case "red":
                        color = "red";
                        break;
                    case "blue":
                        color = "blue";
                        break;
                    case "cyan":
                        color = "cyan";
                        break;
                    case "green":
                        color = "green";
                        break;
                    case "yellow":
                        color = "yellow";
                        break;
                    case "magenta":
                        color = "magenta";
                        break;
                    case "gray":
                        color = "gray";
                        break;
                    case "darkred":
                    case "dark red":
                        color = "darkred";
                        break;
                    case "darkblue":
                    case "dark blue":
                        color = "darkblue";
                        break;
                    case "darkcyan":
                    case "dark cyan":
                        color = "darkcyan";
                        break;
                    case "darkgreen":
                    case "dark green":
                        color = "darkgreen";
                        break;
                    case "darkyellow":
                    case "dark yellow":
                        color = "darkyellow";
                        break;
                    case "darkmagenta":
                    case "dark magenta":
                        color = "darkmagenta";
                        break;
                    case "darkgray":
                    case "dark gray":
                        color = "darkgray";
                        break;
                    default:
                        color = "white";
                        break;
                }
                draw_line_random_range_list[count] = range;
                draw_line_random_color_list[count] = color;
            }
            else
            {
                Error.number_is_not_limited_number();
            }
        }



        public static void draw_circle_method()
        {
            SetUp.banner("draw", 1);
            Console.Write("Enter X1 Number: ");
            int x1 = 0; int y1 = 0; int radius = 0;
            sbyte check = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
            {
                
                case "$$random":
                    LocalVar.random_number_localvar();
                    x1 = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    x1 = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
                default:
                    try
                    {
                        x1 = Convert.ToInt32(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_points();
                    }
                    break;
            }
            if (check == 1 && x1 >= 0)
            {
                SetUp.banner("draw", 3);
                Console.Write("Enter Y1 Number: ");
                string select2 = Console.ReadLine().Trim();
                switch (select2)
                {
                   
                    case "$$random":
                        LocalVar.random_number_localvar();
                        y1 = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        y1 = Convert.ToInt32(LocalVar.var_pi_number);
                        check++;
                        break;
                    default:
                        try
                        {
                            y1 = Convert.ToInt32(select2);
                            check++;
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_points();
                        }
                        break;
                }
                if (check == 2 && y1 >= 0)
                {
                    SetUp.banner("draw", 5);
                    Console.Write("Enter Radius Number: ");
                    string select3 = Console.ReadLine().Trim();
                    switch (select3)
                    {
                      
                        case "$$random":
                            LocalVar.random_number_localvar();
                            radius = LocalVar.var_random_number;
                            check++;
                            break;
                        case "$$pi":
                            radius = Convert.ToInt32(LocalVar.var_pi_number);
                            check++;
                            break;
                        default:
                            try
                            {
                                radius = Convert.ToInt32(select3);
                                check++;
                            }
                            catch (FormatException)
                            {
                                Error.type_number_for_points();
                            }
                            break;
                    }
                    if (check == 3 && radius >= 2)
                    {

                        SetUp.banner("color", 7);
                        Console.Write("Enter Color: ");
                        string color = "";
                        string color_select = Console.ReadLine().Trim();
                        switch (color_select)
                        {
                            case "random":
                                color = "random";
                                break;
                        
                            case "red":
                                color = "red";
                                break;
                            case "blue":
                                color = "blue";
                                break;
                            case "cyan":
                                color = "cyan";
                                break;
                            case "green":
                                color = "green";
                                break;
                            case "yellow":
                                color = "yellow";
                                break;
                            case "magenta":
                                color = "magenta";
                                break;
                            case "gray":
                                color = "gray";
                                break;
                            case "darkred":
                            case "dark red":
                                color = "darkred";
                                break;
                            case "darkblue":
                            case "dark blue":
                                color = "darkblue";
                                break;
                            case "darkcyan":
                            case "dark cyan":
                                color = "darkcyan";
                                break;
                            case "darkgreen":
                            case "dark green":
                                color = "darkgreen";
                                break;
                            case "darkyellow":
                            case "dark yellow":
                                color = "darkyellow";
                                break;
                            case "darkmagenta":
                            case "dark magenta":
                                color = "darkmagenta";
                                break;
                            case "darkgray":
                            case "dark gray":
                                color = "darkgray";
                                break;
                            default:
                                color = "white";
                                break;
                        }
                        draw_circle_radius_list[count] = radius;
                        draw_circle_x1_list[count] = x1;
                        draw_circle_y1_list[count] = y1;
                        draw_circle_color_list[count] = color;
                    }
                    else
                    {
                        Error.number_is_not_limited_number();
                    }
                }
                else
                {
                    Error.number_is_not_limited_number();
                }
            }
            else
            {
                Error.number_is_not_limited_number();
            }
        }
    












    }
}
