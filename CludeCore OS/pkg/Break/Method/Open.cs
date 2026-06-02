using System;

namespace Break_Language
{
    public class open_class : Code
    {
        public static void open_link_method()
        {
            SetUp.banner("open", 1);
            Console.Write("Enter Link: ");
            string link = Console.ReadLine();
            switch (link.Trim())
            {
               
                case "$time":
                case "$time.full":
                    open_link_list[count] = "$time.full";
                    break;
                case "$time.hour":
                    open_link_list[count] = "$time.hour";
                    break;
                case "$time.minute":
                    open_link_list[count] = "$time.minute";
                    break;
                case "$time.second":
                    open_link_list[count] = "$time.second";
                    break;
                case "$date":
                case "$date.full":
                    open_link_list[count] = "$date.full";
                    break;
                case "$date.day":
                    open_link_list[count] = "$date.day";
                    break;
                case "$date.dayname":
                    open_link_list[count] = "$date.dayname";
                    break;
                case "$date.month":
                    open_link_list[count] = "$date.month";
                    break;
                case "$date.year":
                    open_link_list[count] = "$date.year";
                    break;
                case "$$random":
                    open_link_list[count] = "$$random";
                    break;
                case "$$pi":
                    open_link_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
                case "$line":
                    open_link_list[count] = "line";
                    break;
               
              
                default:
                    if (link.Trim() == "|")
                    {
                        open_link_list[count] = " ";
                    }
                    else
                    {
                        open_link_list[count] = link;
                    }
                    break;
            }
        }
        public static void open_app_method()
        {
            SetUp.banner("open", 1);
            Console.Write("Enter App Name: ");
            string name = Console.ReadLine();
            switch (name.Trim())
            {
              
                default:
                    if (name != "" && name.Trim() != "|")
                    {
                        open_app_list[count] = name;
                    }
                    else
                    {
                        Error.type_name_of_app();
                        open_app_list[count] = "";
                    }
                    break;
            }
        }









    }
}