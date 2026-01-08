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
        public static void Show_All_Method_Name()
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
                Console.WriteLine("Info: " + entry.Info+".");
                if (entry.Name == "color.fg" || entry.Name == "color.bg") 
                {
                    ExtraHelp_color();
                }
                if (entry.Name == "fn")
                {
                    ExtraHelp_fn();
                }
                Console.WriteLine(line);
            }
        }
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
        private static void ExtraHelp_fn()
        {
            Console.WriteLine();
            Console.WriteLine("End: end.fn");
            Console.WriteLine();
            Console.WriteLine("Use{For Syntax1}: @<name>(N*args)");
            Console.WriteLine();
            Console.WriteLine("Use{For Syntax2}: @<name>()");
            Console.WriteLine();
            Console.WriteLine("Args: object");
        }
    }
    public static class HelpRegistry
    {
        public static List<HelpEntry> Entries = new List<HelpEntry>()
        {
            new HelpEntry // end
            {
                Name = "end",
                Group = "core",
                Info = "Force To Stop Program",
                Syntax = "end",
                Value = "",
                Return = ""
            },
            new HelpEntry // free
            {
                Name = "free",
                Group = "core",
                Info = "Free Variable From Memory",
                Syntax = "free(value)",
                Value = "variable",
                Return = ""
            },
             new HelpEntry // use
            {
                Name = "use",
                Group = "core",
                Info = "Using Other Torch File For Project",
                Syntax = "use(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // string
            {
                Name = "string",
                Group = "string",
                Info = "Create New String Variable",
                Syntax = "string <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // num
            {
                Name = "num",
                Group = "num",
                Info = "Create New Num Variable",
                Syntax = "num <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // bool
            {
                Name = "bool",
                Group = "bool",
                Info = "Create New Bool Variable",
                Syntax = "bool <name>",
                Value = "",
                Return = ""
            },
            new HelpEntry // fn + extra
            {
                Name = "fn",
                Group = "core",
                Info = "Create New Method",
                Syntax = @"fn <name>(N*value)
fn <name>()",
                Value = "variable",
                Return = ""
            },
            new HelpEntry // echo
            {
                Name = "echo",
                Group = "echo",
                Info = "Print Text On Screen",
                Syntax = @"echo(value)
echo()",
                Value = "object",
                Return = ""
            },
            new HelpEntry // echow
            {
                Name = "echow",
                Group = "echo",
                Info = "Print Text On Screen Inline",
                Syntax = "echow(value)",
                Value = "object",
                Return = ""
            },        
            new HelpEntry // color.clear
            {
                Name = "color.clear",
                Group = "color",
                Info = "Clear Forground & Background Color",
                Syntax = "color.clear()",
                Value = "",
                Return = ""
            },
            new HelpEntry // color.fg + extra
            {
                Name = "color.fg",
                Group = "color",
                Info = "Change Foreground Color",
                Syntax = "color.fg(value)",
                Value = "string{color name}",
                Return = ""
            },
            new HelpEntry // color.bg + extra
            {
                Name = "color.bg",
                Group = "color",
                Info = "Change Background Color",
                Syntax = "color.bg(value)",
                Value = "string{color name}",
                Return = ""
            },
            new HelpEntry // input.anykey
            {
                Name = "input.anykey",
                Group = "input",
                Info = "Wait To Press Any Key To Continue",
                Syntax = "input.anykey()",
                Value = "",
                Return = ""
            },
            new HelpEntry // file.make
            {
                Name = "file.make",
                Group = "file",
                Info = "Create A File In System",
                Syntax = "file.make(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.remove
            {
                Name = "file.remove",
                Group = "file",
                Info = "Remove A File From System",
                Syntax = "file.remove(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.copy
            {
                Name = "file.copy",
                Group = "file",
                Info = "Copy A File In System",
                Syntax = "file.copy(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // file.move
            {
                Name = "file.move",
                Group = "file",
                Info = "Move A File From System",
                Syntax = "file.move(value1,value2)",
                Value = @"string{address}
string{address}",
                Return = ""
            },
            new HelpEntry // file.exist
            {
                Name = "file.exist",
                Group = "file",
                Info = "Check If File Exists",
                Syntax = "file.exist(value)",
                Value = "string{address}",
                Return = "bool"
            },
            new HelpEntry // file.read
            {
                Name = "file.read",
                Group = "file",
                Info = "Read Content Of File",
                Syntax = "file.read(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // file.read.byline
            {
                Name = "file.read.byline",
                Group = "file",
                Info = "Read Specific Line From File",
                Syntax = "file.read.byline(value1,value2)",
                Value = @"num{line}
string{address}",
                Return = "object"
            },
            new HelpEntry // file.info.size
            {
                Name = "file.info.size",
                Group = "file",
                Info = "Get Size Of File",
                Syntax = "file.info.size(value)",
                Value = "string{address}",
                Return = "num"
            },
            new HelpEntry // file.info.creationtime
            {
                Name = "file.info.creationtime",
                Group = "file",
                Info = "Get Creation Time Of File",
                Syntax = "file.info.creationtime(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // file.info.foldername
            {
                Name = "file.info.foldername",
                Group = "file",
                Info = "Get Folder Name Of File",
                Syntax = "file.info.foldername(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // file.info.extension
            {
                Name = "file.info.extension",
                Group = "file",
                Info = "Get Extension Of File",
                Syntax = "file.info.extension(value)",
                Value = "string{address}",
                Return = "string"
            },
            new HelpEntry // file.info.name
            {
                Name = "file.info.name",
                Group = "file",
                Info = "Get Name Of File",
                Syntax = "file.info.name(value)",
                Value = "string{address}",
                Return = "object"
            },
            new HelpEntry // folder.make
            {
                Name = "folder.make",
                Group = "folder",
                Info = "Create A Folder In System",
                Syntax = "folder.make(value)",
                Value = "string{address}",
                Return = ""
            },
            new HelpEntry // folder.remove
            {
                Name = "folder.remove",
                Group = "folder",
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
                Group = "folder",
                Info = "Move A Folder From System",
                Syntax = "folder.move(value1,value2)",
                Value = @"string{address}
string{address}",
                Return = ""
            },
            new HelpEntry // open.link
            {
                Name = "open.link",
                Group = "core",
                Info = "Open A Website With Chrome Browser",
                Syntax = "open.link(value)",
                Value = "string{web address}",
                Return = ""
            },
            new HelpEntry // open.app
            {
                Name = "open.app",
                Group = "core",
                Info = "Open A App In System",
                Syntax = "open.app(value)",
                Value = "string{app name}",
                Return = ""
            },
            new HelpEntry // command
            {
                Name = "command",
                Group = "core",
                Info = "Use Break Shell Of CludeCore To Run Command",
                Syntax = "command(value)",
                Value = "object",
                Return = ""
            },
            new HelpEntry // beep
            {
                Name = "beep",
                Group = "core",
                Info = "Make A Beep Sound With Frequency",
                Syntax = "beep(value1,value2)",
                Value = @"num{frequency}
num{time}",
                Return = ""
            },
            new HelpEntry // screen.clear
            {
                Name = "screen.clear",
                Group = "screen",
                Info = "Clear Screen",
                Syntax = "screen.clear()",
                Value = "",
                Return = ""
            },
            new HelpEntry // screen.cursor.visible
            {
                Name = "screen.cursor.visible",
                Group = "screen",
                Info = "Change Visibility Of Cursor",
                Syntax = "screen.cursor.visible(value)",
                Value = "bool",
                Return = ""
            },
            new HelpEntry // screen.cursor.size
            {
                Name = "screen.cursor.size",
                Group = "screen",
                Info = "Change Size Of Cursor",
                Syntax = "screen.cursor.size(value)",
                Value = "num{size}",
                Return = ""
            },
            new HelpEntry // screen.cursor.pos
            {
                Name = "screen.cursor.pos",
                Group = "screen",
                Info = "Change Position Of Cursor",
                Syntax = "screen.cursor.pos(value1,value2)",
                Value = @"num{pos x}
num{pos y}",
                Return = ""
            },
            new HelpEntry // screen.window.tag
            {
                Name = "screen.window.tag",
                Group = "screen",
                Info = "Change Tag Of Window",
                Syntax = "screen.window.tag(value)",
                Value = "object",
                Return = ""
            },
            new HelpEntry // screen.window.size
            {
                Name = "screen.window.size",
                Group = "screen",
                Info = "Change Size Of Window",
                Syntax = "screen.window.size(value1,value2)",
                Value = @"num{size x}
num{size y}",
                Return = ""
            },
            new HelpEntry // tostring
            {
                Name = "tostring",
                Group = "convert",
                Info = "Convert Variable To String Variable",
                Syntax = "tostring(value)",
                Value = "variable",
                Return = ""
            },
            new HelpEntry // tonum
            {
                Name = "tonum",
                Group = "convert",
                Info = "Convert Variable To Num Variable",
                Syntax = "tonum(value)",
                Value = "variable{string variable}",
                Return = ""
            },
            new HelpEntry // tobool
            {
                Name = "tobool",
                Group = "convert",
                Info = "Convert Variable To Bool Variable",
                Syntax = "tobool(value)",
                Value = "variable{string variable}",
                Return = ""
            },
            new HelpEntry // sleep
            {
                Name = "sleep",
                Group = "core",
                Info = "Wait System Base On Time",
                Syntax = "sleep(value)",
                Value = "num{seconds}",
                Return = ""
            },
            new HelpEntry // string.lower
            {
                Name = "string.lower",
                Group = "string",
                Info = "Convert Characters To Lowercase",
                Syntax = "string.lower(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.upper
            {
                Name = "string.upper",
                Group = "string",
                Info = "Convert Characters To Uppercase",
                Syntax = "string.upper(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trim
            {
                Name = "string.trim",
                Group = "string",
                Info = "Remove Space From Both Side Of Text",
                Syntax = "string.trim(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trimstart
            {
                Name = "string.trimstart",
                Group = "string",
                Info = "Remove Space From Start Of Text",
                Syntax = "string.trimstart(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.trimend
            {
                Name = "string.trimend",
                Group = "string",
                Info = "Remove Space From End Of Text",
                Syntax = "string.trimend(value)",
                Value = "object",
                Return = "object"
            },
            new HelpEntry // string.length
            {
                Name = "string.length",
                Group = "string",
                Info = "Get Numbers Of Characters",
                Syntax = "string.length(value)",
                Value = "object",
                Return = "num"
            },
            new HelpEntry // string.startwith
            {
                Name = "string.startwith",
                Group = "string",
                Info = "Check If Text Starts With Prefix",
                Syntax = "string.startwith(value1,value2)",
                Value = @"object{text}
object{prefix}",
                Return = "bool"
            },
            new HelpEntry // string.endwith
            {
                Name = "string.endwith",
                Group = "string",
                Info = "Check If Text End With Prefix",
                Syntax = "string.endwith(value1,value2)",
                Value = @"object{text}
object{prefix}",
                Return = "bool"
            },
            new HelpEntry // string.firstindex
            {
                Name = "string.firstindex",
                Group = "string",
                Info = "Get First Of Value",
                Syntax = "string.firstindex(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "num"
            },
            new HelpEntry // string.lastindex
            {
                Name = "string.lastindex",
                Group = "string",
                Info = "Get Last Index Of Value",
                Syntax = "string.lastindex(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "num"
            },
            new HelpEntry // string.replace
            {
                Name = "string.replace",
                Group = "string",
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
                Group = "string",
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
                Group = "string",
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
                Group = "string",
                Info = "Check If Text Contains Value",
                Syntax = "string.include(value1,value2)",
                Value = @"object{text}
object{value}",
                Return = "bool"
            },
            new HelpEntry // string.line
            {
                Name = "string.line",
                Group = "string",
                Info = "Draw A Horizontal Line Using Char",
                Syntax = "string.line(value)",
                Value = "object{char}",
                Return = "string, num"
            },
            new HelpEntry // string.startedchar
            {
                Name = "string.startedchar",
                Group = "string",
                Info = "Get First Character Of Value",
                Syntax = "string.startedchar(value)",
                Value = "object",
                Return = "string, num"
            },
            new HelpEntry // string.endedchar
            {
                Name = "string.endedchar",
                Group = "string",
                Info = "Get Last Character Of Value",
                Syntax = "string.endedchar(value)",
                Value = "object",
                Return = "string, num"
            },
            new HelpEntry // string.getbyline
            {
                Name = "string.getbyline",
                Group = "string",
                Info = "Get Specific Line From Text",
                Syntax = "string.getbyline(value1,value2)",
                Value = @"num{line}
object{text}",
                Return = "object"
            },
        };
    }
}
