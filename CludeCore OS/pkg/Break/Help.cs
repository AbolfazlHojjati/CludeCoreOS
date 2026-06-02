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
            Console.WriteLine("*  -sleep                                  *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -loop                                   *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("*  -draw.line                              *");
            Console.WriteLine("*  -draw.line.random                       *");
            Console.WriteLine("*  -draw.circle                            *");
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
            Console.WriteLine("*  -.source                                *");
            Console.WriteLine("*  -.change.random.range                   *");
            Console.WriteLine("*  -.change.line.char                      *");
            Console.WriteLine("*  -.change.draw.char                      *");
            Console.WriteLine("*  -.change.line.char.default              *");
            Console.WriteLine("*  -.change.draw.char.default              *");
            Console.WriteLine("*  -.change.random.range.default           *");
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
            Console.WriteLine("*  -dns;                                   *");
            Console.WriteLine("*  -devlist;                               *");
            Console.WriteLine("*  -wssv;                                  *");
            Console.WriteLine("*  -nslockup;                              *");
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
            Console.WriteLine("* Input.Points: text, $$random, $$pi       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Radius: text, $$random, $$pi       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text                        *");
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
            Console.WriteLine("* Input.Range: text, $$random, $$pi        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text                        *");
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
            Console.WriteLine("* Input.Points: text, $$random, $$pi       *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text                        *");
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
            Console.WriteLine("* Input: text, all local var               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text                        *");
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
            Console.WriteLine("* Input: text, all local var               *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Color: text                        *");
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
      
        public static void sleep_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: sleep                              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text, $$pi, $$random              *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Output: wait in terminal by second       *");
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
            Console.WriteLine("* Input.Range: text, $$random, $$pi        *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input.Jump: text, $$random, $$pi         *");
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
            Console.WriteLine("*             echo.startcount.left, use    *");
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
            Console.WriteLine("* Input: text, all local var               *");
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
            Console.WriteLine("* Input: text                              *");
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
            Console.WriteLine("* Input.Color: text                        *");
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
     
        public static void use_help()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("********************************************");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Name: use                                *");
            Console.WriteLine("*                                          *");
            Console.WriteLine("* Input: text                              *");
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
            Console.WriteLine("* .exit                          exit from snap                                                 *");
            Console.WriteLine("* .help                          show main help of break                                        *");
            Console.WriteLine("* .help.[Command]                show more info about command                                   *");
            Console.WriteLine("* .version                       show version of break                                          *");
            Console.WriteLine("* .time                          show time of system                                            *");         
            Console.WriteLine("* .source                        show project in break language                                 *");          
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
