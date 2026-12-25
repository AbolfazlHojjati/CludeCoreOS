using System;
using System.Linq;
using System.Collections.Generic;

namespace Torch
{
    public class HelpEntry
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public string Info { get; set; }
        public string Syntax { get; set; }
        public string Value { get; set; }
        public string Return { get; set; }
    }
    public class Help : Core
    {
        public static void Show_All_Method_ByName()
        {
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "*";
            }
            Console.WriteLine(line);
            var names = HelpRegistry.Entries.Select(e => e.Name).ToList();
            names.Sort();
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine(line);
        }
        public static void Show_All_Method_ByGroup()
        {
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "*";
            }
            Console.WriteLine(line);
            var groups = HelpRegistry.Entries.GroupBy(e => e.Group);
            foreach (var group in groups)
            {
                Console.WriteLine(group.Key + ":");
                foreach (var entry in group)
                {
                    Console.WriteLine("   "+entry.Name);
                }
                Console.WriteLine();
            }
            Console.WriteLine(line);
        }
        public static void Show_Method(string name)
        {
            var entry = HelpRegistry.Entries.FirstOrDefault(e => e.Name == name.Trim().ToLower());
            if (entry == null)
            {
                Error.Show(Error.Message.MethodNotFound);
            }
            else
            {
                string line = "";
                for (int i = 0; i < Console.WindowWidth-1; i++)
                {
                    line += "*";
                }
                Console.WriteLine(line);
                Console.WriteLine("Name: " + entry.Name);
                Console.WriteLine();
                Console.WriteLine("Group: " + entry.Group);
                Console.WriteLine();
                string[] syntaxs = entry.Syntax.Split('\n');
                if (syntaxs.Length == 1)
                {
                    Console.WriteLine("Syntax: " + entry.Syntax);
                }
                else if (syntaxs.Length == 2)
                {
                    Console.WriteLine("Syntax1: " + syntaxs[0]);
                    Console.WriteLine();
                    Console.WriteLine("Syntax2: " + syntaxs[1]);
                }
                else
                {
                    Console.WriteLine("Syntax1: " + syntaxs[0]);
                    Console.WriteLine();
                    Console.WriteLine("Syntax2: " + syntaxs[1]);
                    Console.WriteLine();
                    Console.WriteLine("Syntax3: " + syntaxs[2]);
                }
                Console.WriteLine();
                if (entry.Value != "")
                {
                    string[] values = entry.Value.Split('\n');
                    if (values.Length == 1)
                    {
                        Console.WriteLine("Value: " + entry.Value);
                    }
                    else if (values.Length == 2)
                    {
                        Console.WriteLine("Value1: " + values[0]);
                        Console.WriteLine();
                        Console.WriteLine("Value2: " + values[1]);
                    }
                    else
                    {
                        Console.WriteLine("Value1: " + values[0]);
                        Console.WriteLine();
                        Console.WriteLine("Value2: " + values[1]);
                        Console.WriteLine();
                        Console.WriteLine("Value3: " + values[2]);
                    }
                    Console.WriteLine();
                }
                if (entry.Return != "")
                {
                    Console.WriteLine("Return: " + entry.Return);
                    Console.WriteLine();
                }
                Console.WriteLine("Info: " + entry.Info + ".");
                #region ExtraHelp Codes
                if (entry.Name == "color.fg" || entry.Name == "color.bg") 
                {
                    ExtraHelp_color();
                }
                if (entry.Name == "loop")
                {
                    ExtraHelp_loop();
                }
                if (entry.Name == "fn")
                {
                    ExtraHelp_fn();
                }
                if (entry.Name == "and")
                {
                    ExtraHelp_and();
                }
                if (entry.Name == "or")
                {
                    ExtraHelp_or();
                }
                if (entry.Name == "not")
                {
                    ExtraHelp_not();
                }
                if (entry.Name == "xor")
                {
                    ExtraHelp_xor();
                }
                if (entry.Name == "nand")
                {
                    ExtraHelp_nand();
                }
                if (entry.Name == "nor")
                {
                    ExtraHelp_nor();
                }
                if (entry.Name == "xnor")
                {
                    ExtraHelp_xnor();
                }
#endregion
                Console.WriteLine(line);
            }
        }
        #region ExtraHelp Texts
        private static void ExtraHelp_color()
        {
            Console.WriteLine();
            string color_text = "Colors: ";
            foreach (var color in CludeCoreOS.Kernel.Color_List)
            {
                color_text += color + ", ";
            }
            color_text = color_text.Trim().Remove(color_text.Length - 2);
            Console.WriteLine(color_text + ".");
        }
        private static void ExtraHelp_loop()
        {
            Console.WriteLine();
            Console.WriteLine("End: end.loop");
        }
        private static void ExtraHelp_fn()
        {
            Console.WriteLine();
            Console.WriteLine("End: end.fn");
            Console.WriteLine();
            Console.WriteLine("Use{For Syntax1}: <name>(N*args)");
            Console.WriteLine();
            Console.WriteLine("Use{For Syntax2}: <name>()");
            Console.WriteLine();
            Console.WriteLine("Args: object");
        }
        private static void ExtraHelp_and()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         0");
            Console.WriteLine("         1         0         0");
            Console.WriteLine("         0         1         0");
            Console.WriteLine("         1         1         1");
        }
        private static void ExtraHelp_or()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         0");
            Console.WriteLine("         1         0         1");
            Console.WriteLine("         0         1         1");
            Console.WriteLine("         1         1         1");
        }
        private static void ExtraHelp_xor()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         0");
            Console.WriteLine("         1         0         1");
            Console.WriteLine("         0         1         1");
            Console.WriteLine("         1         1         0");
        }
        private static void ExtraHelp_nand()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         1");
            Console.WriteLine("         1         0         1");
            Console.WriteLine("         0         1         1");
            Console.WriteLine("         1         1         0");
        }
        private static void ExtraHelp_nor()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         1");
            Console.WriteLine("         1         0         0");
            Console.WriteLine("         0         1         0");
            Console.WriteLine("         1         1         0");
        }
        private static void ExtraHelp_xnor()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Value2    Return");
            Console.WriteLine("         0         0         1");
            Console.WriteLine("         1         0         0");
            Console.WriteLine("         0         1         0");
            Console.WriteLine("         1         1         1");
        }
        private static void ExtraHelp_not()
        {
            Console.WriteLine();
            Console.WriteLine("Table: Value1    Return");
            Console.WriteLine("         0         1");
            Console.WriteLine("         1         0");
        }
        #endregion
    }
    public static class HelpRegistry
    {
        public static List<HelpEntry> Entries = new List<HelpEntry>()
        {
            new HelpEntry // end
            {
                Name = "end",
                Group = "Core",
                Info = "Stop Script, Return From Function, Or Skip Current Loop Iteration",
                Syntax = "end",
                Value = "",
                Return = ""
            },
            new HelpEntry // debug
            {
                Name = "debug",
                Group = "Core",
                Info = "Show Debug Menu",
                Syntax = @".debug;
.debug.<methodname>;",
                Value = "",
                Return = ""
            },
            new HelpEntry // free
            {
                Name = "free",
                Group = "Core",
                Info = "Free Variable From Memory",
                Syntax = "free(value)",
                Value = "variable",
                Return = ""
            },          
            new HelpEntry // typeof
            {
                Name = "typeof",
                Group = "Convert",
                Info = "Get Type Of Variable",
                Syntax = "typeof(value)",
                Value = "variable",
                Return = "string"
            },
            new HelpEntry // isnum
            {
                Name = "isnum",
                Group = "Convert",
                Info = "Check If Variable Type Is Num",
                Syntax = "isnum(value)",
                Value = "variable",
                Return = "bool"
            },
            new HelpEntry // isbool
            {
                Name = "isbool",
                Group = "Convert",
                Info = "Check If Variable Type Is Bool",
                Syntax = "isbool(value)",
                Value = "variable",
                Return = "bool"
            },
            new HelpEntry // string
            {
                Name = "string",
                Group = "String",
                Info = "Create New String Variable",
                Syntax = "string <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // num
            {
                Name = "num",
                Group = "Num",
                Info = "Create New Num Variable",
                Syntax = "num <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // bool
            {
                Name = "bool",
                Group = "Bool",
                Info = "Create New Bool Variable",
                Syntax = "bool <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // fn + extra
            {
                Name = "fn",
                Group = "Core",
                Info = "Create New Method",
                Syntax = @"fn <name>(N*value)
fn <name>()",
                Value = "variable",
                Return = ""
            },
            new HelpEntry // loop + extra
            {
                Name = "loop",
                Group = "Core",
                Info = "Loop To Range",
                Syntax = @"loop(value1:value2:value3)",
                Value = @"variable{num variable}
num{range}
num{adder}",
                Return = ""
            },
            new HelpEntry // equal
            {
                Name = "equal",
                Group = "Bool",
                Info = "Check If 2 Value Are Equal",
                Syntax = "equal(value1,value2)",
                Value = @"object
object",
                Return = "bool"
            },
            new HelpEntry // equal.ignorecase
            {
                Name = "equal.ignorecase",
                Group = "Bool",
                Info = "Check If 2 Value Are Equal Ignoring Case",
                Syntax = "equal.ignorecase(value1,value2)",
                Value = @"object
object",
                Return = "bool"
            },
            new HelpEntry // equal.type
            {
                Name = "equal.type",
                Group = "Bool",
                Info = "Check If 2 Variable Type Are Equal",
                Syntax = "equal.type(value1,value2)",
                Value = @"variable
variable",
                Return = "bool"
            },
            new HelpEntry // echo
            {
                Name = "echo",
                Group = "Echo",
                Info = "Print Text On Screen",
                Syntax = @"echo(value)
echo()",
                Value = "object",
                Return = ""
            },
            new HelpEntry // echow
            {
                Name = "echow",
                Group = "Echo",
                Info = "Print Text On Screen Inline",
                Syntax = "echow(value)",
                Value = "object",
                Return = ""
            },
            new HelpEntry // and + extra
            {
                Name = "and",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "and(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // or + extra
            {
                Name = "or",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "or(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // not + extra
            {
                Name = "not",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "not(value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // xor + extra
            {
                Name = "xor",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "xor(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // nand + extra
            {
                Name = "nand",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "nand(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // nor + extra
            {
                Name = "nor",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "nor(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // xnor + extra
            {
                Name = "xnor",
                Group = "Bool",
                Info = "Logic Gate",
                Syntax = "xnor(N*value)",
                Value = "bool",
                Return = "bool"
            },
            new HelpEntry // datetime.time
            {
                Name = "datetime.time",
                Group = "Datetime",
                Info = "Get Full Current Time",
                Syntax = "datetime.time()",
                Value = "",
                Return = "string"
            },
            new HelpEntry // datetime.time.second
            {
                Name = "datetime.time.second",
                Group = "Datetime",
                Info = "Get Current Time Second",
                Syntax = "datetime.time.second()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // datetime.time.minute
            {
                Name = "datetime.time.minute",
                Group = "Datetime",
                Info = "Get Current Time Minute",
                Syntax = "datetime.time.minute()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // datetime.time.hour
            {
                Name = "datetime.time.hour",
                Group = "Datetime",
                Info = "Get Current Time Hour",
                Syntax = "datetime.time.hour()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // datetime.date
            {
                Name = "datetime.date",
                Group = "Datetime",
                Info = "Get Full Current Date",
                Syntax = "datetime.date()",
                Value = "",
                Return = "string"
            },
            new HelpEntry // datetime.date.dayname
            {
                Name = "datetime.date.dayname",
                Group = "Datetime",
                Info = "Get Current Date DayName",
                Syntax = "datetime.date.dayname()",
                Value = "",
                Return = "string"
            },
            new HelpEntry // datetime.date.day
            {
                Name = "datetime.date.day",
                Group = "Datetime",
                Info = "Get Current Date Day",
                Syntax = "datetime.date.day()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // datetime.date.month
            {
                Name = "datetime.date.month",
                Group = "Datetime",
                Info = "Get Current Date Month",
                Syntax = "datetime.date.month()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // datetime.date.year
            {
                Name = "datetime.date.year",
                Group = "Datetime",
                Info = "Get Current Date Year",
                Syntax = "datetime.date.year()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // color.clear
            {
                Name = "color.clear",
                Group = "Color",
                Info = "Clear Forground & Background Color",
                Syntax = "color.clear()",
                Value = "",
                Return = ""
            },
            new HelpEntry // color.fg + extra
            {
                Name = "color.fg",
                Group = "Color",
                Info = "Change Foreground Color",
                Syntax = "color.fg(value)",
                Value = "string{color name}",
                Return = ""
            },
            new HelpEntry // color.bg + extra
            {
                Name = "color.bg",
                Group = "Color",
                Info = "Change Background Color",
                Syntax = "color.bg(value)",
                Value = "string{color name}",
                Return = ""
            },
            new HelpEntry // input.anykey
            {
                Name = "input.anykey",
                Group = "Input",
                Info = "Wait To Press Any Key To Continue",
                Syntax = "input.anykey()",
                Value = "",
                Return = ""
            },
            new HelpEntry // input.kerpressed
            {
                Name = "input.keypressed",
                Group = "Input",
                Info = "Check If Key Is Pressed",
                Syntax = "input.keypressed(value)",
                Value = "object{character}",
                Return = "bool"
            },
            new HelpEntry // input
            {
                Name = "input",
                Group = "Input",
                Info = "Get Input From User",
                Syntax = @"input()
input(value)",
                Value = "object{prompt}",
                Return = "object"
            },
            new HelpEntry // random.stringbuilder
            {
                Name = "random.stringbuilder",
                Group = "Random",
                Info = "Create Random Texts",
                Syntax = "random.stringbuilder(value)",
                Value = "num{length}",
                Return = "string"
            },
            new HelpEntry // random.take
            {
                Name = "random.take",
                Group = "Random",
                Info = "Take 1 Random Object From Entered Values",
                Syntax = "random.take(N*value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // random.number
            {
                Name = "random.number",
                Group = "Random",
                Info = "Create Random Number From Range",
                Syntax = "random.number(value1,value2)",
                Value = @"num{range1}
num{range2}",
                Return = "num"
            },
            new HelpEntry // math
            {
                Name = "math",
                Group = "Math",
                Info = "Calculate Math Formula",
                Syntax = "math(value)",
                Value = "num{formula}",
                Return = "num"
            },
            new HelpEntry // math.sqrt
            {
                Name = "math.sqrt",
                Group = "Math",
                Info = "Get Square Root Of Number",
                Syntax = "math.sqrt(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.pow
            {
                Name = "math.pow",
                Group = "Math",
                Info = "Number1 Power To Number2",
                Syntax = "math.pow(value1,value2)",
                Value = @"num{base}
num{power}",
                Return = "num"
            },
            new HelpEntry // math.abs
            {
                Name = "math.abs",
                Group = "Math",
                Info = "Get Abs Of Number",
                Syntax = "math.abs(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.avg
            {
                Name = "math.avg",
                Group = "Math",
                Info = "Get Average Of Numbers",
                Syntax = "math.avg(N*value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.sum
            {
                Name = "math.sum",
                Group = "Math",
                Info = "Get Sum Of Numbers",
                Syntax = "math.sum(N*value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.round
            {
                Name = "math.round",
                Group = "Math",
                Info = "Get Round Of Number",
                Syntax = "math.round(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.sin
            {
                Name = "math.sin",
                Group = "Math",
                Info = "Get Sin Of Number",
                Syntax = "math.sin(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.cos
            {
                Name = "math.cos",
                Group = "Math",
                Info = "Get Cos Of Number",
                Syntax = "math.cos(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.tan
            {
                Name = "math.tan",
                Group = "Math",
                Info = "Get Tan Of Number",
                Syntax = "math.tan(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.cot
            {
                Name = "math.cot",
                Group = "Math",
                Info = "Get Cot Of Number",
                Syntax = "math.cot(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.getbiggest
            {
                Name = "math.getbiggest",
                Group = "Math",
                Info = "Get Biggest Number Of All Entered Numbers",
                Syntax = "math.getbiggest(N*value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.getsmallest
            {
                Name = "math.getsmallest",
                Group = "Math",
                Info = "Get Smallest Number Of All Entered Numbers",
                Syntax = "math.getsmallest(N*value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.toint
            {
                Name = "math.toint",
                Group = "Math",
                Info = "Get Integer Of Decimal Number",
                Syntax = "math.toint(value)",
                Value = "num",
                Return = "num"
            },
            new HelpEntry // math.pi
            {
                Name = "math.pi",
                Group = "Math",
                Info = "Pi Number",
                Syntax = "math.pi()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // isdecimal
            {
                Name = "isdecimal",
                Group = "Math",
                Info = "Check If Number Is Decimal",
                Syntax = "isdecimal(value)",
                Value = "num",
                Return = "bool"
            },
            new HelpEntry // compare
            {
                Name = "compare",
                Group = "Math",
                Info = "Compare 2 Number",
                Syntax = "compare(value1 value2 value3)",
                Value = @"num
operation{<,>,==,>=,<=,!=}
num",
                Return = "bool"
            },
            new HelpEntry // biggerthanzero
            {
                Name = "biggerthanzero",
                Group = "Math",
                Info = "Check If Value Is Bigger Than Zero",
                Syntax = "biggerthanzero(value)",
                Value = "num",
                Return = "bool"
            },
            new HelpEntry // lessthanzero
            {
                Name = "lessthanzero",
                Group = "Math",
                Info = "Check If Value Is Less Than Zero",
                Syntax = "lessthanzero(value)",
                Value = "num",
                Return = "bool"
            },
            new HelpEntry // file.make
            {
                Name = "file.make",
                Group = "File",
                Info = "Create A File In System",
                Syntax = "file.make(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.remove
            {
                Name = "file.remove",
                Group = "File",
                Info = "Remove A File From System",
                Syntax = "file.remove(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.copy
            {
                Name = "file.copy",
                Group = "File",
                Info = "Copy A File In System",
                Syntax = "file.copy(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.move
            {
                Name = "file.move",
                Group = "File",
                Info = "Move A File From System",
                Syntax = "file.move(value1,value2)",
                Value = @"string{address}
string{address}",
                Return = ""
            },
            new HelpEntry // file.addtext
            {
                Name = "file.addtext",
                Group = "File",
                Info = "Add Text To File",
                Syntax = "file.addtext(value1,value2)",
                Value = @"string{address}
object{text}",
                Return = ""
            },
            new HelpEntry // file.appendtext
            {
                Name = "file.appendtext",
                Group = "File",
                Info = "Append Text To File",
                Syntax = "file.appendtext(value1,value2)",
                Value = @"string{address}
object{text}",
                Return = ""
            },
            new HelpEntry // file.writetext
            {
                Name = "file.writetext",
                Group = "File",
                Info = "Write Text To File",
                Syntax = "file.writetext(value1,value2)",
                Value = @"string{address}
object{text}",
                Return = ""
            },
            new HelpEntry // file.cleartext
            {
                Name = "file.cleartext",
                Group = "File",
                Info = "Clear Text Of File",
                Syntax = "file.cleartext(value1)",
                Value = @"string{address}",
                Return = ""
            },
            new HelpEntry // file.exist
            {
                Name = "file.exist",
                Group = "File",
                Info = "Check If File Exists",
                Syntax = "file.exist(value)",
                Value = "string{address}",
                Return = "bool"
            },
            new HelpEntry // file.read
            {
                Name = "file.read",
                Group = "File",
                Info = "Read Content Of File",
                Syntax = "file.read(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // file.read.byline
            {
                Name = "file.read.byline",
                Group = "File",
                Info = "Read Specific Line From File",
                Syntax = "file.read.byline(value1,value2)",
                Value = @"num{line}
string{address}",
                Return = "object"
            },
            new HelpEntry // file.info.size
            {
                Name = "file.info.size",
                Group = "File",
                Info = "Get Size Of File",
                Syntax = "file.info.size(value)",
                Value = "string{address}",
                Return = "num"
            },
            new HelpEntry // file.info.creationtime
            {
                Name = "file.info.creationtime",
                Group = "File",
                Info = "Get Creation Time Of File",
                Syntax = "file.info.creationtime(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // file.info.foldername
            {
                Name = "file.info.foldername",
                Group = "File",
                Info = "Get Folder Name Of File",
                Syntax = "file.info.foldername(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // file.info.extension
            {
                Name = "file.info.extension",
                Group = "File",
                Info = "Get Extension Of File",
                Syntax = "file.info.extension(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // file.info.name
            {
                Name = "file.info.name",
                Group = "File",
                Info = "Get Name Of File",
                Syntax = "file.info.name(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // folder.make
            {
                Name = "folder.make",
                Group = "Folder",
                Info = "Create A Folder In System",
                Syntax = "folder.make(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // folder.remove
            {
                Name = "folder.remove",
                Group = "Folder",
                Info = "Remove A Folder From System",
                Syntax = @"folder.remove(value1,value2)
folder.remove(value1)",
                Value = @"string{address}
bool{key}",
                Return = ""
            },
            new HelpEntry // folder.move
            {
                Name = "folder.move",
                Group = "Folder",
                Info = "Move A Folder From System",
                Syntax = "folder.move(value1,value2)",
                Value = @"string{address}
string{address}",
                Return = ""
            },
            new HelpEntry // folder.exist
            {
                Name = "folder.exist",
                Group = "Folder",
                Info = "Check If Folder Exists",
                Syntax = "folder.exist(value)",
                Value = "string{address}",
                Return = "bool"
            },
            new HelpEntry // folder.info.creationtime
            {
                Name = "folder.info.creationtime",
                Group = "Folder",
                Info = "Get Creation Time Of Folder",
                Syntax = "folder.info.creationtime(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // folder.info.name
            {
                Name = "folder.info.name",
                Group = "Folder",
                Info = "Get Name Of Folder",
                Syntax = "folder.info.name(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // folder.info.parentname
            {
                Name = "folder.info.parentname",
                Group = "Folder",
                Info = "Get Parent Name Of Folder",
                Syntax = "folder.info.parentname(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // folder.info.drivename
            {
                Name = "folder.info.drivename",
                Group = "Folder",
                Info = "Get Drive Name Of Folder",
                Syntax = "folder.info.drivename(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // open.link
            {
                Name = "open.link",
                Group = "Core",
                Info = "Open A Website With Chrome Browser",
                Syntax = "open.link(value)",
                Value = "string{web address}",
                Return = ""
            },
            new HelpEntry // open.app
            {
                Name = "open.app",
                Group = "Core",
                Info = "Open A App In System",
                Syntax = "open.app(value)",
                Value = "string{app name}",
                Return = ""
            },
            new HelpEntry // shell
            {
                Name = "shell",
                Group = "Core",
                Info = "Use Break Shell Of CludeCore To Run Command",
                Syntax = "> value",
                Value = "object{command}",
                Return = ""
            },
            new HelpEntry // beep
            {
                Name = "beep",
                Group = "Core",
                Info = "Make A Beep Sound With Frequency",
                Syntax = "beep(value)",
                Value = @"num{frequency}",
                Return = ""
            },
            new HelpEntry // screen.clear
            {
                Name = "screen.clear",
                Group = "Screen",
                Info = "Clear Screen",
                Syntax = "screen.clear()",
                Value = "",
                Return = ""
            },
            new HelpEntry // screen.cursor.visible
            {
                Name = "screen.cursor.visible",
                Group = "Screen",
                Info = "Change Visibility Of Cursor",
                Syntax = "screen.cursor.visible(value)",
                Value = "bool",
                Return = ""
            },
            new HelpEntry // screen.get.cursor.visible
            {
                Name = "screen.get.cursor.visible",
                Group = "Screen",
                Info = "Check Visibility Of Cursor",
                Syntax = "screen.get.cursor.visible()",
                Value = "",
                Return = "bool"
            },
            new HelpEntry // screen.cursor.size
            {
                Name = "screen.cursor.size",
                Group = "Screen",
                Info = "Change Size Of Cursor",
                Syntax = "screen.cursor.size(value)",
                Value = "num{size}",
                Return = ""
            },
            new HelpEntry // screen.get.cursor.size
            {
                Name = "screen.get.cursor.size",
                Group = "Screen",
                Info = "Get Size Of Cursor",
                Syntax = "screen.get.cursor.size()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.cursor.pos
            {
                Name = "screen.cursor.pos",
                Group = "Screen",
                Info = "Change Position Of Cursor",
                Syntax = "screen.cursor.pos(value1,value2)",
                Value = @"num{pos x}
num{pos y}",
                Return = ""
            },
            new HelpEntry // screen.get.cursor.posx
            {
                Name = "screen.get.cursor.posx",
                Group = "Screen",
                Info = "Get X Position Of Cursor",
                Syntax = "screen.get.cursor.posx()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.get.cursor.posy
            {
                Name = "screen.get.cursor.posy",
                Group = "Screen",
                Info = "Get Y Position Of Cursor",
                Syntax = "screen.get.cursor.posy()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.window.tag
            {
                Name = "screen.window.tag",
                Group = "Screen",
                Info = "Change Tag Of Window",
                Syntax = "screen.window.tag(value)",
                Value = "object",
                Return = ""
            },
            new HelpEntry // screen.get.window.tag
            {
                Name = "screen.get.window.tag",
                Group = "Screen",
                Info = "Get Tag Of Window",
                Syntax = "screen.get.window.tag()",
                Value = "",
                Return = "object"
            },
            new HelpEntry // screen.window.size
            {
                Name = "screen.window.size",
                Group = "Screen",
                Info = "Change Size Of Window",
                Syntax = "screen.window.size(value1,value2)",
                Value = @"num{size x}
num{size y}",
                Return = ""
            },
            new HelpEntry // screen.get.window.sizex
            {
                Name = "screen.get.window.sizex",
                Group = "Screen",
                Info = "Get X Size Of Window",
                Syntax = "screen.get.window.sizex()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.get.window.sizey
            {
                Name = "screen.get.window.sizey",
                Group = "Screen",
                Info = "Get Y Size Of Window",
                Syntax = "screen.get.window.sizey()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.get.window.max.sizex
            {
                Name = "screen.get.window.max.sizex",
                Group = "Screen",
                Info = "Get Max X Size Of Window",
                Syntax = "screen.get.window.max.sizex()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // screen.get.window.max.sizey
            {
                Name = "screen.get.window.max.sizey",
                Group = "Screen",
                Info = "Get Max Y Size Of Window",
                Syntax = "screen.get.window.max.sizey()",
                Value = "",
                Return = "num"
            },
            new HelpEntry // tostring
            {
                Name = "tostring",
                Group = "Convert",
                Info = "Convert Variable To String Variable",
                Syntax = "tostring(value)",
                Value = "variable",
                Return = ""
            },
            new HelpEntry // tonum
            {
                Name = "tonum",
                Group = "Convert",
                Info = "Convert Variable To Num Variable",
                Syntax = "tonum(value)",
                Value = "variable{string variable}",
                Return = ""
            },
            new HelpEntry // tobool
            {
                Name = "tobool",
                Group = "Convert",
                Info = "Convert Variable To Bool Variable",
                Syntax = "tobool(value)",
                Value = "variable{string variable}",
                Return = ""
            },
            new HelpEntry // sleep
            {
                Name = "sleep",
                Group = "Core",
                Info = "Wait System Base On Time",
                Syntax = "sleep(value)",
                Value = "num{seconds}",
                Return = ""
            },
            new HelpEntry // string.lower
            {
                Name = "string.lower",
                Group = "String",
                Info = "Convert Characters To Lowercase",
                Syntax = "string.lower(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.upper
            {
                Name = "string.upper",
                Group = "String",
                Info = "Convert Characters To Uppercase",
                Syntax = "string.upper(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trim
            {
                Name = "string.trim",
                Group = "String",
                Info = "Remove Space From Both Side Of Text",
                Syntax = "string.trim(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trimstart
            {
                Name = "string.trimstart",
                Group = "String",
                Info = "Remove Space From Start Of Text",
                Syntax = "string.trimstart(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trimend
            {
                Name = "string.trimend",
                Group = "String",
                Info = "Remove Space From End Of Text",
                Syntax = "string.trimend(value)",
                Value = "object",
                Return = "object"
            },
             new HelpEntry // string.reverse
            {
                Name = "string.reverse",
                Group = "String",
                Info = "Reverse Text",
                Syntax = "string.reverse(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.length
            {
                Name = "string.length",
                Group = "String",
                Info = "Get Numbers Of Characters",
                Syntax = "string.length(value)",
                Value = "object",
                Return = "num"
            },
            new HelpEntry // string.startwith
            {
                Name = "string.startwith",
                Group = "String",
                Info = "Check If Text Starts With Prefix",
                Syntax = "string.startwith(value1,value2)",
                Value = @"object{text}
object{prefix}",
                Return = "bool"
            },
            new HelpEntry // string.endwith
            {
                Name = "string.endwith",
                Group = "String",
                Info = "Check If Text End With Prefix",
                Syntax = "string.endwith(value1,value2)",
                Value = @"object{text}
object{prefix}",
                Return = "bool"
            },
            new HelpEntry // string.firstindex
            {
                Name = "string.firstindex",
                Group = "String",
                Info = "Get First Of Value",
                Syntax = "string.firstindex(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "num"
            },
            new HelpEntry // string.lastindex
            {
                Name = "string.lastindex",
                Group = "String",
                Info = "Get Last Index Of Value",
                Syntax = "string.lastindex(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "num"
            },
            new HelpEntry // string.replace
            {
                Name = "string.replace",
                Group = "String",
                Info = "Replace Old Value With New Value In Text",
                Syntax = "string.replace(value1,value2,value3)",
                Value = @"object{text}
object{old value}
object{new value}",
                Return = "object"
            },
            new HelpEntry // string.remove
            {
                Name = "string.remove",
                Group = "String",
                Info = "Remove Characters From Text",
                Syntax = @"string.remove(value1,value2)
string.remove(value1,value2,value3)",
                Value = @"object{text}
num{start index}
num{count}",
                Return = "object"
            },
            new HelpEntry // string.removeindex
            {
                Name = "string.removeindex",
                Group = "String",
                Info = "Remove Characters From Start Index To End Index In Text",
                Syntax = @"string.removeindex(value1,value2)
string.removeindex(value1,value2,value3)",
                Value = @"object{text}
num{start index}
num{end index}",
                Return = "object"
            },
            new HelpEntry // string.include
            {
                Name = "string.include",
                Group = "String",
                Info = "Check If Text Contains Value",
                Syntax = "string.include(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "bool"
            },
            new HelpEntry // string.line
            {
                Name = "string.line",
                Group = "String",
                Info = "Draw A Horizontal Line Using Char",
                Syntax = "string.line(value)",
                Value = "object{char}",
                Return = "string"
            },
            new HelpEntry // string.startedchar
            {
                Name = "string.startedchar",
                Group = "String",
                Info = "Get First Character Of Value",
                Syntax = "string.startedchar(value)",
                Value = "object",
                Return = "string"
            },
            new HelpEntry // string.endedchar
            {
                Name = "string.endedchar",
                Group = "String",
                Info = "Get Last Character Of Value",
                Syntax = "string.endedchar(value)",
                Value = "object",
                Return = "string"
            },
            new HelpEntry // string.getbyline
            {
                Name = "string.getbyline",
                Group = "String",
                Info = "Get Specific Line From Text",
                Syntax = "string.getbyline(value1,value2)",
                Value = @"num{line}
object{text}",
                Return = "object"
            },
        };
    }
}
