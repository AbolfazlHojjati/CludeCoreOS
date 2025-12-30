using System;

namespace Break_Language
{
    public class Help : Code
    {
        public static void help_text()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" Break A Programing Language On CludeCore OS.");
            Console.WriteLine();
            Console.WriteLine(" To Show More Info About Command Type '.help.[Command]' For Help.");
            Console.WriteLine();
            Console.WriteLine(" -1   Commands");
            Console.WriteLine(" -2   Snap Control Commands");
            Console.WriteLine(" -3   Local Var");
            Console.WriteLine(" -4   CludeCore Commands");
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* -1  Commands                             *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -echo || echo.line                      *");
            Console.WriteLine("*  -echo.write                             *");
            Console.WriteLine("*  -echo.empty                             *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -use                                    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -new string                             *");
            Console.WriteLine("*  -set.string                             *");
            Console.WriteLine("*  -new string.random                      *");
            Console.WriteLine("*  -new string.random.lower                *");
            Console.WriteLine("*  -new string.random.upper                *");
            Console.WriteLine("*  -string.lower                           *");
            Console.WriteLine("*  -string.upper                           *");
            Console.WriteLine("*  -string.trim                            *");
            Console.WriteLine("*  -string.reverse                         *");
            Console.WriteLine("*  -string.length                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -new number                             *");
            Console.WriteLine("*  -set.number                             *");
            Console.WriteLine("*  -new number.random                      *");
            Console.WriteLine("*  -number.next                            *");
            Console.WriteLine("*  -number.back                            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -new bool                               *");
            Console.WriteLine("*  -set.bool                               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -sleep                                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -math.add || math.+                     *");
            Console.WriteLine("*  -math.sub || math.-                     *");
            Console.WriteLine("*  -math.mul || math.*                     *");
            Console.WriteLine("*  -math.div || math./                     *");
            Console.WriteLine("*  -math.pow || math.**                    *");
            Console.WriteLine("*  -math.sqrt                              *");
            Console.WriteLine("*  -math.abs                               *");
            Console.WriteLine("*  -math.avg                               *");
            Console.WriteLine("*  -math.round                             *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -loop                                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -draw.line                              *");
            Console.WriteLine("*  -draw.line.random                       *");
            Console.WriteLine("*  -draw.circle                            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -if number.compare                      *");
            Console.WriteLine("*  -if string.startwith                    *");
            Console.WriteLine("*  -if string.endwith                      *");
            Console.WriteLine("*  -if string.indexof                      *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -equals                                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -open.link                              *");
            Console.WriteLine("*  -open.app                               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -color || color.[ColorName]             *");
            Console.WriteLine("*  -color.reset                            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -end                                    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -convert.tobool                         *");
            Console.WriteLine("*  -convert.tonumber || convert.tonumber   *");
            Console.WriteLine("*  -convert.tostring || convert.tostring   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* -2  Snap Control Commands                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -.load                                  *");
            Console.WriteLine("*  -.new                                   *");
            Console.WriteLine("*  -.save                                  *");
            Console.WriteLine("*  -.save.tostart                          *");
            Console.WriteLine("*  -.exit                                  *");           
            Console.WriteLine("*  -.help                                  *");
            Console.WriteLine("*  -.version                               *");
            Console.WriteLine("*  -.time                                  *");
            Console.WriteLine("*  -.where                                 *");
            Console.WriteLine("*  -.source                                *");
            Console.WriteLine("*  -.change.random.range                   *");
            Console.WriteLine("*  -.change.line.char                      *");
            Console.WriteLine("*  -.change.draw.char                      *");
            Console.WriteLine("*  -.change.line.char.default              *");
            Console.WriteLine("*  -.change.draw.char.default              *");
            Console.WriteLine("*  -.change.random.range.default           *");
            Console.WriteLine("*  -.value.string                          *");
            Console.WriteLine("*  -.value.number                          *");
            Console.WriteLine("*  -.value.bool                            *");
            Console.WriteLine("*  -.snap.command.help                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* -3  Local Var                            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -$time || $time.full                    *");
            Console.WriteLine("*  -$time.hour                             *");
            Console.WriteLine("*  -$time.minute                           *");
            Console.WriteLine("*  -$time.second                           *");
            Console.WriteLine("*  -$date || $date.full                    *");
            Console.WriteLine("*  -$date.day                              *");
            Console.WriteLine("*  -$date.dayname                          *");
            Console.WriteLine("*  -$date.month                            *");
            Console.WriteLine("*  -$date.year                             *");
            Console.WriteLine("*  -$line                                  *");
            Console.WriteLine("*  -$$random                               *");
            Console.WriteLine("*  -$$pi                                   *");
            Console.WriteLine("*  -$!false                                *");
            Console.WriteLine("*  -$!true                                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* -4  CludeCore Commands                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -echo;                                  *");
            Console.WriteLine("*  -color;                                 *");
            Console.WriteLine("*  -color.clear;                           *");
            Console.WriteLine("*  -history;                               *");
            Console.WriteLine("*  -time;                                  *");
            Console.WriteLine("*  -date;                                  *");
            Console.WriteLine("*  -cd;                                    *");
            Console.WriteLine("*  -pwd;                                   *");
            Console.WriteLine("*  -ls;                                    *");
            Console.WriteLine("*  -ls.info;                               *");
            Console.WriteLine("*  -touch;                                 *");
            Console.WriteLine("*  -copy;                                  *");
            Console.WriteLine("*  -figlet;                                *");
            Console.WriteLine("*  -remove;                                *");
            Console.WriteLine("*  -removedir;                             *");
            Console.WriteLine("*  -removedir.all;                         *");
            Console.WriteLine("*  -version; || ver;                       *");
            Console.WriteLine("*  -chdirve;                               *");
            Console.WriteLine("*  -math;                                  *");
            Console.WriteLine("*  -math.avg;                              *");
            Console.WriteLine("*  -math.bmi;                              *");
            Console.WriteLine("*  -math.parity;                           *");
            Console.WriteLine("*  -math.round;                            *");
            Console.WriteLine("*  -math.sqrt;                             *");
            Console.WriteLine("*  -math.abs;                              *");
            Console.WriteLine("*  -math.comp;                             *");
            Console.WriteLine("*  -ip;                                    *");
            Console.WriteLine("*  -count;                                 *");
            Console.WriteLine("*  -rename;                                *");
            Console.WriteLine("*  -makedir;                               *");
            Console.WriteLine("*  -ishere;                                *");
            Console.WriteLine("*  -read;                                  *");
            Console.WriteLine("*  -read.start;                            *");
            Console.WriteLine("*  -read.end;                              *");
            Console.WriteLine("*  -read.line;                             *");
            Console.WriteLine("*  -beep;                                  *");
            Console.WriteLine("*  -random;                                *");
            Console.WriteLine("*  -random.text;                           *");
            Console.WriteLine("*  -random.number;                         *");
            Console.WriteLine("*  -random.symbol;                         *");
            Console.WriteLine("*  -random.text.number;                    *");
            Console.WriteLine("*  -random.text.symbol;                    *");
            Console.WriteLine("*  -random.number.symbol;                  *");
            Console.WriteLine("*  -random.text.number.symbol;             *");
            Console.WriteLine("*  -space;                                 *");
            Console.WriteLine("*  -spell;                                 *");
            Console.WriteLine("*  -reverse;                               *");
            Console.WriteLine("*  -timer;                                 *");
            Console.WriteLine("*  -move;                                  *");
            Console.WriteLine("*  -paste;                                 *");
            Console.WriteLine("*  -uname;                                 *");
            Console.WriteLine("*  -whoami;                                *");
            Console.WriteLine("*  -sleep;                                 *");
            Console.WriteLine("*  -run;                                   *");
            Console.WriteLine("*  -web;                                   *");
            Console.WriteLine("*  -cal;                                   *");
            Console.WriteLine("*  -uptime;                                *");
            Console.WriteLine("*  -ping;                                  *");
            Console.WriteLine("*  -help;                                  *");
            Console.WriteLine("*  -info;                                  *");
            Console.WriteLine("*  -tput;                                  *");
            Console.WriteLine("*  -clear;                                 *");
            Console.WriteLine("*  -pipe;                                  *");
            Console.WriteLine("*  -renamedir;                             *");
            Console.WriteLine("*  -grep;                                  *");
            Console.WriteLine("*  -grep.outbool;                          *");
            Console.WriteLine("*  -grep.outline;                          *");
            Console.WriteLine("*  -grep.outcount;                         *");
            Console.WriteLine("*  -zip;                                   *");
            Console.WriteLine("*  -unzip;                                 *");
            Console.WriteLine("*  -loop;                                  *");
            Console.WriteLine("*  -wget;                                  *");
            Console.WriteLine("*  -top;                                   *");
            Console.WriteLine("*  -kill;                                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }


        public static void draw_circle_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: draw.circle                        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Points: text, $string, $$number,   *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Radius: text, $string, $$number,   *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create a circle                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void draw_line_random_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: draw.line.random                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Range: text, $string, $$number,    *");
            Console.WriteLine("*              $$random, $$pi              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create random line               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void draw_line_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: draw.line                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Points: text, $string, $$number,   *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create a line                    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void echo_line_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: echo || echo.line                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $!bool,  *");
            Console.WriteLine("*        all local var                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: print text with color in line    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void echo_write_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: echo.write                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $!bool,  *");
            Console.WriteLine("*        all local var                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: print text with color            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void echo_empty_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: echo.empty                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: print empty line                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_string_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new string || new str              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $!bool,  *");
            Console.WriteLine("*        all local var                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new string                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void set_string_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: set.string || set.str              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: string id                       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: text, $string, $$number, $!bool,*");
            Console.WriteLine("*        all local var                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create string in custom id       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void string_lower_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: string.lower || str.lower          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: string id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: change string with lowercase     *");
            Console.WriteLine("*         letter                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void string_upper_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: string.upper || str.upper          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: string id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: change string with uppercase     *");
            Console.WriteLine("*         letter                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*******************************************");
            SetUp.start_banner();
        }
        public static void string_trim_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: string.trim || str.trim            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: string id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: change string to remove space    *");
            Console.WriteLine("*         from start and end of string     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void string_reverse_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: string.reverse || str.reverse      *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: string id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: change string to reverse string  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void string_length_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: string.length || str.length        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: string id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: new number with string length    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_string_random_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new string.random || new str.random*");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $$random *");
            Console.WriteLine("*        $$pi                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: new string random with upper and *");
            Console.WriteLine("*         lower letter                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_string_random_lower_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new string.random.lower ||         *");
            Console.WriteLine("*       new str.random.lower               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $$random *");
            Console.WriteLine("*        $$pi                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: new string random with lower     *");
            Console.WriteLine("*         letter                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_string_random_upper_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new string.random.upper ||         *");
            Console.WriteLine("*       new str.random.upper               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $$random *");
            Console.WriteLine("*        $$pi                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: new string random with upper     *");
            Console.WriteLine("*         letter                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_number_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new number || new num              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $$random *");
            Console.WriteLine("*        $$pi                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new number                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void set_number_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: set.number || set.num              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: number id                       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: text, $string, $$number,        *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create number in custom id       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_number_random_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new number.random || new num.random*");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Range: text, $string, $$number,    *");
            Console.WriteLine("*              $$random,  $$pi             *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new  random number        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void number_next_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: number.next || num.next            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: number id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: add 1 into number                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void number_back_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: number.back || num.back            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: number id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: sub 1 into number                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void new_bool_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: new bool                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: true, false, $string, $!bool,     *");
            Console.WriteLine("*        $!true, $!false                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new string                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void set_bool_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: set.bool                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: bool id                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: true, false, $string, $!bool,   *");
            Console.WriteLine("*        $!true, $!false                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create bool in custom id         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void sleep_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: sleep                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $$random *");
            Console.WriteLine("*        $$pi                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: wait in terminal by second       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_add_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.add || math.+                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: add number 1 to number 2 and     *");
            Console.WriteLine("*         create new number to save        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_sub_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.sub || math.-                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: minus number 1 to number 2 and   *");
            Console.WriteLine("*         create new number to save        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_mul_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.mul || math.*                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: multiplication number 1 to       *");
            Console.WriteLine("*         number 2 and create new number   *");
            Console.WriteLine("*         to save                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_div_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.div || math./                 *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: division number 1 to number 2 and*");
            Console.WriteLine("*         create new number to save        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_pow_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.pow || math.**                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: power number 1 to number 2 and   *");
            Console.WriteLine("*         create new number to save        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_avg_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.avg                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: text, $string, $$number,      *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: average number 1 and number 2 and*");
            Console.WriteLine("*         create new number to save        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_sqrt_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.sqrt                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number,          *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: sqrt number and create new number*");
            Console.WriteLine("*         to save                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_abs_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.abs                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number,          *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: abs number and create new number *");
            Console.WriteLine("*         to save                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void math_round_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: math.round                         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number,          *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: round number and create new      *");
            Console.WriteLine("*         number to save                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void loop_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: loop                               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Range: text, $string, $$number,    *");
            Console.WriteLine("*              $$random, $$pi              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Jump: text, $string, $$number,     *");
            Console.WriteLine("*              $$random, $$pi              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Code: $string, echo, echo.line,    *");
            Console.WriteLine("*             echo.write, echo.empty       *");
            Console.WriteLine("*             echo.write.endcount.right    *");
            Console.WriteLine("*             echo.write.endcount.left     *");
            Console.WriteLine("*             echo.write.startcount.right  *");
            Console.WriteLine("*             echo.write.startcount.left   *");
            Console.WriteLine("*             echo.line.endcount.right     *");
            Console.WriteLine("*             echo.line.endcount.left      *");
            Console.WriteLine("*             echo.line.startcount.right   *");
            Console.WriteLine("*             echo.line.startcount.left    *");
            Console.WriteLine("*             echo.endcount.right          *");
            Console.WriteLine("*             echo.endcount.left           *");
            Console.WriteLine("*             echo.startcount.right        *");
            Console.WriteLine("*             echo.startcount.left         *");
            Console.WriteLine("*             new number, new num, new bool*");
            Console.WriteLine("*             new string, new str, use     *");
            Console.WriteLine("*             And All CludeCore Command    *");
            Console.WriteLine("*             Available On Break           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: loop code in range               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.startcount: count 1 to range      *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.endcount: count range to 1        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.left,Right: position of count     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.newstring: create string in range *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.newnumber: create number in range *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output.newbool: create bool in range     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void if_number_compare_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: if number.compare || if num.compare*");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input1&2: text, $string, $$number,       *");
            Console.WriteLine("*             $$random, $$pi               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Sigh: $string, <,>,=,!=,<=,>=      *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new bool from condition   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void if_string_startwith_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: if string.startwith ||             *");
            Console.WriteLine("*       if str.startwith                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: string id                       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: text, $string, $$number, $!bool *");
            Console.WriteLine("*          all local var                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new bool from condition   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void if_string_endwith_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: if string.endwith || if str.endwith*");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: string id                       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: text, $string, $$number, $!bool *");
            Console.WriteLine("*          all local var                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new bool from condition   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void if_string_indexof_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: if string.indexof || if str.indexof*");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1: string id                       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.2: text, $string, $$number, $!bool *");
            Console.WriteLine("*          all local var                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: create new bool from condition   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void equals_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: equals                             *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.1&2: object                        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: compare to obj create new bool   *");
            Console.WriteLine("*         from condition                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void open_link_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: open.link                          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string, $$number, $!bool,  *");
            Console.WriteLine("*        all local var                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: open website from link           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void open_app_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: open.app                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: open app from your system        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void color_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: color || color.[ColorName]         *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text, $string               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Color.List: random,red,blue,cyan,gray,   *");
            Console.WriteLine("*             yellow,magenta,green,white,  *");
            Console.WriteLine("*             darkred,darkblue,darkgreen   *");
            Console.WriteLine("*             darkgray,darkyellow,darkcyan *");
            Console.WriteLine("*             darkmagenta                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: make background color            *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void color_reset_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: color.reset                        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: end of background color          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void end_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: end                                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: end program in terminal          *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void convert_tobool_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: convert.tobool                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: $string                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: cant convert string to bool      *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void convert_tonumber_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: convert.tonumber || convert.tonum  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: $string                           *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: cant convert string to number    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void convert_tostring_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: convert.tostring || convert.tostr  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: $$number, $!bool, $!false, $!true *");
            Console.WriteLine("*        $$random, $$pi                    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: cant convert inputs to string    *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void use_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: use                                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $string                     *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: use a break file in your project *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("********************************************");
            SetUp.start_banner();
        }
        public static void snap_command_help()
        {
            Console.WriteLine("*************************************************************************************************");
            Console.WriteLine("* .load                          load project without saving file                               *");
            Console.WriteLine("* .new                           create new project                                             *");
            Console.WriteLine("* .save                          save project to break file                                     *");
            Console.WriteLine("* .save.tostart                  run break before system boot automaticly, change breakrc file  *");
            Console.WriteLine("* .exit                          exit from snap                                                 *");
            Console.WriteLine("* .help                          show main help of break                                        *");
            Console.WriteLine("* .help.[Command]                show more info about command                                   *");
            Console.WriteLine("* .version                       show version of break                                          *");
            Console.WriteLine("* .time                          show time of system                                            *");
            Console.WriteLine("* .where                         show var id of entered text                                    *");
            Console.WriteLine("* .source                        show project in break language                                 *");
            Console.WriteLine("* .value.string                  show content of enterd id in string                            *");
            Console.WriteLine("* .value.number                  show content of enterd id in number                            *");
            Console.WriteLine("* .value.bool                    show content of enterd id in bool                              *");
            Console.WriteLine("* .change.random.range           change range of $$random localvar                              *");
            Console.WriteLine("* .change.draw.char              change draw class character                                    *");
            Console.WriteLine("* .change.line.char              change character of $line localvar                             *");
            Console.WriteLine("* .change.line.char.default      change character of $line to default                           *");
            Console.WriteLine("* .change.draw.char.default      change draw class character to default                         *");
            Console.WriteLine("* .change.random.range.default   change range of $$random localvar to default                   *");
            Console.WriteLine("*************************************************************************************************");
        }
    }
}
