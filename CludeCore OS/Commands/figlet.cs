using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void figlet(string text)
        {
            History.Add("figlet");
            char[] ch = text.ToCharArray();
            string line1 = "", line2 = "", line3 = "", line4 = "", line5 = "";
            foreach (var item in ch)
            {
                switch (item.ToString())
                {
                    #region characters
                    case "Q":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \__\_\";
                        break;
                    case "W":
                        line1 += @"__        __";
                        line2 += @"\ \      / /";
                        line3 += @" \ \ /\ / / ";
                        line4 += @"  \ V  V /  ";
                        line5 += @"   \_/\_/   ";
                        break;
                    case "E":
                        line1 += @" _____ ";
                        line2 += @"| ____|";
                        line3 += @"|  _|  ";
                        line4 += @"| |___ ";
                        line5 += @"|_____|";
                        break;
                    case "R":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| |_) |";
                        line4 += @"|  _ < ";
                        line5 += @"|_| \_\";
                        break;
                    case "T":
                        line1 += @" _____ ";
                        line2 += @"|_   _|";
                        line3 += @"  | |  ";
                        line4 += @"  | |  ";
                        line5 += @"  |_|  ";
                        break;
                    case "Y":
                        line1 += @"__   __";
                        line2 += @"\ \ / /";
                        line3 += @" \ V / ";
                        line4 += @"  | |  ";
                        line5 += @"  |_|  ";
                        break;
                    case "U":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "I":
                        line1 += @" ___ ";
                        line2 += @"|_ _|";
                        line3 += @" | | ";
                        line4 += @" | | ";
                        line5 += @"|___|";
                        break;
                    case "O":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "P":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| |_) |";
                        line4 += @"|  __/ ";
                        line5 += @"|_|    ";
                        break;
                    case "A":
                        line1 += @"    _    ";
                        line2 += @"   / \   ";
                        line3 += @"  / _ \  ";
                        line4 += @" / ___ \ ";
                        line5 += @"/_/   \_\";
                        break;
                    case "S":
                        line1 += @" ____  ";
                        line2 += @"/ ___| ";
                        line3 += @"\___ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "D":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @"|____/ ";
                        break;
                    case "F":
                        line1 += @" _____ ";
                        line2 += @"| ___ |";
                        line3 += @"| |_   ";
                        line4 += @"|  _|  ";
                        line5 += @"|_|    ";
                        break;
                    case "G":
                        line1 += @"  ____ ";
                        line2 += @" / ___|";
                        line3 += @"| |  _ ";
                        line4 += @"| |_| |";
                        line5 += @" \____|";
                        break;
                    case "H":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| |_| |";
                        line4 += @"|  _  |";
                        line5 += @"|_| |_|";
                        break;
                    case "J":
                        line1 += @"     _ ";
                        line2 += @"    | |";
                        line3 += @" _  | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "K":
                        line1 += @" _  __ ";
                        line2 += @"| |/ / ";
                        line3 += @"| ' /  ";
                        line4 += @"| . \  ";
                        line5 += @"|_|\_\ ";
                        break;
                    case "L":
                        line1 += @" _     ";
                        line2 += @"| |    ";
                        line3 += @"| |    ";
                        line4 += @"| |___ ";
                        line5 += @"|_____|";
                        break;
                    case "Z":
                        line1 += @" _____ ";
                        line2 += @"|__  / ";
                        line3 += @"  / /  ";
                        line4 += @" / /_  ";
                        line5 += @"/____| ";
                        break;
                    case "X":
                        line1 += @"__  __ ";
                        line2 += @"\ \/ / ";
                        line3 += @" \  /  ";
                        line4 += @" /  \  ";
                        line5 += @"/_/\_\ ";
                        break;
                    case "C":
                        line1 += @"  ____ ";
                        line2 += @" / ___|";
                        line3 += @"| |    ";
                        line4 += @"| |___ ";
                        line5 += @" \____|";
                        break;
                    case "V":
                        line1 += @"__     __";
                        line2 += @"\ \   / /";
                        line3 += @" \ \ / / ";
                        line4 += @"  \ V /  ";
                        line5 += @"   \_/   ";
                        break;
                    case "B":
                        line1 += @" ____  ";
                        line2 += @"| __ ) ";
                        line3 += @"|  _ \ ";
                        line4 += @"| |_) |";
                        line5 += @"|____/ ";
                        break;
                    case "N":
                        line1 += @" _   _ ";
                        line2 += @"| \ | |";
                        line3 += @"|  \| |";
                        line4 += @"| |\  |";
                        line5 += @"|_| \_|";
                        break;
                    case "M":
                        line1 += @" __  __ ";
                        line2 += @"|  \/  |";
                        line3 += @"| |\/| |";
                        line4 += @"| |  | |";
                        line5 += @"|_|  |_|";
                        break;
                    case "q":
                        line1 += @"  __ _ ";
                        line2 += @" / _` |";
                        line3 += @"| (_| |";
                        line4 += @" \__, |";
                        line5 += @"    |_|";
                        break;
                    case "w":
                        line1 += @"          ";
                        line2 += @"__      __";
                        line3 += @"\ \ /\ / /";
                        line4 += @" \ V  V / ";
                        line5 += @"  \_/\_/  ";
                        break;
                    case "e":
                        line1 += @"      ";
                        line2 += @"  ___ ";
                        line3 += @" / _ \";
                        line4 += @"|  __/";
                        line5 += @" \___|";
                        break;
                    case "r":
                        line1 += @"      ";
                        line2 += @" _ __ ";
                        line3 += @"| '__|";
                        line4 += @"| |   ";
                        line5 += @"|_|   ";
                        break;
                    case "t":
                        line1 += @" _   ";
                        line2 += @"| |_ ";
                        line3 += @"| __|";
                        line4 += @"| |_ ";
                        line5 += @" \__|";
                        break;
                    case "y":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| |_| |";
                        line4 += @" \__, |";
                        line5 += @" |___/ ";
                        break;
                    case "u":
                        line1 += @"       ";
                        line2 += @" _   _ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \__,_|";
                        break;
                    case "i":
                        line1 += @" _ ";
                        line2 += @"(_)";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "o":
                        line1 += @"       ";
                        line2 += @"  ___  ";
                        line3 += @" / _ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "p":
                        line1 += @" _ __  ";
                        line2 += @"| '_ \ ";
                        line3 += @"| |_) |";
                        line4 += @"| .__/ ";
                        line5 += @"|_|    ";
                        break;
                    case "a":
                        line1 += @"       ";
                        line2 += @"  __ _ ";
                        line3 += @" / _` |";
                        line4 += @"| (_| |";
                        line5 += @" \__,_|";
                        break;
                    case "s":
                        line1 += @"     ";
                        line2 += @" ___ ";
                        line3 += @"/ __|";
                        line4 += @"\__ \";
                        line5 += @"|___/";
                        break;
                    case "d":
                        line1 += @"     _ ";
                        line2 += @"  __| |";
                        line3 += @" / _` |";
                        line4 += @"| (_| |";
                        line5 += @" \__,_|";
                        break;
                    case "f":
                        line1 += @"  __ ";
                        line2 += @" / _|";
                        line3 += @"| |_ ";
                        line4 += @"|  _|";
                        line5 += @"|_|  ";
                        break;
                    case "g":
                        line1 += @"  __ _ ";
                        line2 += @" / _` |";
                        line3 += @"| (_| |";
                        line4 += @" \__, |";
                        line5 += @" |___/ ";
                        break;
                    case "h":
                        line1 += @" _     ";
                        line2 += @"| |__  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| | | |";
                        line5 += @"|_| |_|";
                        break;
                    case "j":
                        line1 += @"  (_)";
                        line2 += @"  | |";
                        line3 += @"  | |";
                        line4 += @" _/ |";
                        line5 += @"|__/ ";
                        break;
                    case "k":
                        line1 += @" _    ";
                        line2 += @"| | __";
                        line3 += @"| |/ /";
                        line4 += @"|   < ";
                        line5 += @"|_|\_\";
                        break;
                    case "l":
                        line1 += @" _ ";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "z":
                        line1 += @"     ";
                        line2 += @" ____";
                        line3 += @"|_  /";
                        line4 += @" / / ";
                        line5 += @"/___|";
                        break;
                    case "x":
                        line1 += @"      ";
                        line2 += @"__  __";
                        line3 += @"\ \/ /";
                        line4 += @" >  < ";
                        line5 += @"/_/\_\";
                        break;
                    case "c":
                        line1 += @"      ";
                        line2 += @"  ___ ";
                        line3 += @" / __|";
                        line4 += @"| (__ ";
                        line5 += @" \___|";
                        break;
                    case "v":
                        line1 += @"       ";
                        line2 += @"__   __";
                        line3 += @"\ \ / /";
                        line4 += @" \ V / ";
                        line5 += @"  \_/  ";
                        break;
                    case "b":
                        line1 += @" _     ";
                        line2 += @"| |__  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| |_) |";
                        line5 += @"|_.__/ ";
                        break;
                    case "n":
                        line1 += @"       ";
                        line2 += @" _ __  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| | | |";
                        line5 += @"|_| |_|";
                        break;
                    case "m":
                        line1 += @"           ";
                        line2 += @" _ __ ___  ";
                        line3 += @"| '_ ` _ \ ";
                        line4 += @"| | | | | |";
                        line5 += @"|_| |_| |_|";
                        break;
                    case "1":
                        line1 += @" _ ";
                        line2 += @"/ |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "2":
                        line1 += @" ____  ";
                        line2 += @"|___ \ ";
                        line3 += @"  __) |";
                        line4 += @" / __/ ";
                        line5 += @"|_____|";
                        break;
                    case "3":
                        line1 += @" _____ ";
                        line2 += @"|___ / ";
                        line3 += @"  |_ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "4":
                        line1 += @" _  _   ";
                        line2 += @"| || |  ";
                        line3 += @"| || |_ ";
                        line4 += @"|__   _|";
                        line5 += @"   |_|  ";
                        break;
                    case "5":
                        line1 += @" ____  ";
                        line2 += @"| ___| ";
                        line3 += @"|___ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "6":
                        line1 += @"  __   ";
                        line2 += @" / /_  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "7":
                        line1 += @" _____ ";
                        line2 += @"|___  |";
                        line3 += @"   / / ";
                        line4 += @"  / /  ";
                        line5 += @" /_/   ";
                        break;
                    case "8":
                        line1 += @"  ___  ";
                        line2 += @" ( _ ) ";
                        line3 += @" / _ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "9":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| (_) |";
                        line4 += @" \__, |";
                        line5 += @"   /_/ ";
                        break;
                    case "0":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case " ":
                        line1 += @"     ";
                        line2 += @"     ";
                        line3 += @"     ";
                        line4 += @"     ";
                        line5 += @"     ";
                        break;
                    case "!":
                        line1 += @" _ ";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"|_|";
                        line5 += @"(_)";
                        break;
                    case "@":
                        line1 += @"  ____  ";
                        line2 += @" / __ \ ";
                        line3 += @"/ / _` |";
                        line4 += @"\ \__,_|";
                        line5 += @" \____ /";
                        break;
                    case "#":
                        line1 += @"   _  _   ";
                        line2 += @" _| || |_ ";
                        line3 += @"|_  ..  _|";
                        line4 += @"|_      _|";
                        line5 += @"  |_||_|  ";
                        break;
                    case "$":
                        line1 += @" | | ";
                        line2 += @"/ __)";
                        line3 += @"\__ \";
                        line4 += @"(   /";
                        line5 += @" |_| ";
                        break;
                    case "%":
                        line1 += @" _  __";
                        line2 += @"(_)/ /";
                        line3 += @"  / / ";
                        line4 += @" / /_ ";
                        line5 += @"/_/(_)";
                        break;
                    case "^":
                        line1 += @" /\ ";
                        line2 += @"|/\|";
                        line3 += @"    ";
                        line4 += @"    ";
                        line5 += @"    ";
                        break;
                    case "&":
                        line1 += @"  ___   ";
                        line2 += @" ( _ )  ";
                        line3 += @" / _ \/\";
                        line4 += @"| (_>  <";
                        line5 += @" \___/\/";
                        break;
                    case "*":
                        line1 += @"      ";
                        line2 += @"__/\__";
                        line3 += @"\    /";
                        line4 += @"/_  _\";
                        line5 += @"  \/  ";
                        break;
                    case "(":
                        line1 += @" / /";
                        line2 += @"| | ";
                        line3 += @"| | ";
                        line4 += @"| | ";
                        line5 += @" \_\";
                        break;
                    case ")":
                        line1 += @"\ \ ";
                        line2 += @" | |";
                        line3 += @" | |";
                        line4 += @" | |";
                        line5 += @"/_/ ";
                        break;
                    case "-":
                        line1 += @"       ";
                        line2 += @"       ";
                        line3 += @" _____ ";
                        line4 += @"|_____|";
                        line5 += @"       ";
                        break;
                    case "_":
                        line1 += @"        ";
                        line2 += @"        ";
                        line3 += @"        ";
                        line4 += @" ______ ";
                        line5 += @"|______|";
                        break;
                    case "=":
                        line1 += @"        ";
                        line2 += @"        ";
                        line3 += @" ______ ";
                        line4 += @"|______|";
                        line5 += @"|______|";
                        break;
                    case "+":
                        line1 += @"       ";
                        line2 += @"   _   ";
                        line3 += @" _| |_ ";
                        line4 += @"|_   _|";
                        line5 += @"  |_|  ";
                        break;
                    case "~":
                        line1 += @" /\/|";
                        line2 += @"|/\/ ";
                        line3 += @"     ";
                        line4 += @"     ";
                        line5 += @"     ";
                        break;
                    case "`":
                        line1 += @" _ ";
                        line2 += @"( )";
                        line3 += @" \|";
                        line4 += @"   ";
                        line5 += @"   ";
                        break;
                    case "<":
                        line1 += @"  __";
                        line2 += @" / /";
                        line3 += @"/ / ";
                        line4 += @"\ \ ";
                        line5 += @" \_\";
                        break;
                    case ">":
                        line1 += @"__  ";
                        line2 += @"\ \ ";
                        line3 += @" \ \";
                        line4 += @" / /";
                        line5 += @"/_/ ";
                        break;
                    case ".":
                        line1 += @"   ";
                        line2 += @"   ";
                        line3 += @"   ";
                        line4 += @" _ ";
                        line5 += @"(_)";
                        break;
                    case ",":
                        line1 += @"   ";
                        line2 += @"   ";
                        line3 += @" _ ";
                        line4 += @"( )";
                        line5 += @"|/ ";
                        break;
                    case "?":
                        line1 += @" ___ ";
                        line2 += @"|__ \";
                        line3 += @"  / /";
                        line4 += @" |_| ";
                        line5 += @" (_) ";
                        break;
                    case "/":
                        line1 += @"    __";
                        line2 += @"   / /";
                        line3 += @"  / / ";
                        line4 += @" / /  ";
                        line5 += @"/_/   ";
                        break;
                    case ";":
                        line1 += @" _ ";
                        line2 += @"(_)";
                        line3 += @" _ ";
                        line4 += @"( )";
                        line5 += @"|/ ";
                        break;
                    case ":":
                        line1 += @"   ";
                        line2 += @" _ ";
                        line3 += @"(_)";
                        line4 += @" _ ";
                        line5 += @"(_)";
                        break;
                    case "[":
                        line1 += @"| _|";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|__|";
                        break;
                    case "]":
                        line1 += @"|_ |";
                        line2 += @" | |";
                        line3 += @" | |";
                        line4 += @" | |";
                        line5 += @"|__|";
                        break;
                    case "{":
                        line1 += @" / /";
                        line2 += @"| | ";
                        line3 += @"< < ";
                        line4 += @"| | ";
                        line5 += @" \_\";
                        break;
                    case "}":
                        line1 += @"\ \ ";
                        line2 += @" | |";
                        line3 += @" > >";
                        line4 += @" | |";
                        line5 += @"/_/ ";
                        break;
                    case "|":
                        line1 += @"| |";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "'":
                        line1 += @" _ ";
                        line2 += @"( )";
                        line3 += @"|/ ";
                        line4 += @"   ";
                        line5 += @"   ";
                        break;
                    default:
                        break;
                        #endregion
                }
            }
            if (line1 == "" && line2 == "" && line3 == "" && line4 == "" && line5 == "") { }
            else
            {
                Console.WriteLine(line1);
                Console.WriteLine(line2);
                Console.WriteLine(line3);
                Console.WriteLine(line4);
                Console.WriteLine(line5);
                Result = line1 + Environment.NewLine + line2 + Environment.NewLine + line3 + Environment.NewLine + line4 + Environment.NewLine + line5;
            }
        }
    }
}
