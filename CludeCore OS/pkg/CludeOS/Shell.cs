using System;
using Version_Info;
using Home_Clear;
using Helps;
using ShortCut;
using Error;
using HistoryCommand;

namespace Shell
{

    public class Shell : Commands
    {
        public static void Break()//Shell
        {
            ///////////////////////////////////////////////////	

            //Shell   
            Console.WriteLine();
            #region prompt color
            switch (prompt_color)
            {
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "red":
                    switch (colorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    break;
                case "blue":
                    switch (colorCH)
                    {
                        case "blue":
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                    }
                    break;
                case "cyan":
                    switch (colorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    break;
                case "green":
                    switch (colorCH)
                    {
                        case "green":
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                    }
                    break;
                case "yellow":
                    switch (colorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
                case "magenta":
                    switch (colorCH)
                    {
                        case "magenta":
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                    }
                    break;
                case "darkred":
                    switch (colorCH)
                    {
                        case "darkred":
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                    }
                    break;
                case "darkblue":
                    switch (colorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    break;
                case "darkcyan":
                    switch (colorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    break;
                case "darkgreen":
                    switch (colorCH)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    break;
                case "darkyellow":
                    switch (colorCH)
                    {
                        case "darkyellow":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                    }
                    break;
                case "darkmagenta":
                    switch (colorCH)
                    {
                        case "darkmagenta":
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                    }
                    break;
                case "darkgray":
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
                case "gray":
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
            }
            #endregion
            Console.Write(Commands.Shell_Prompt);
            Console.ForegroundColor = ConsoleColor.White;
            string Input = Console.ReadLine().ToLower().Trim();
            switch (Input)
            {
                case "help.cboot":
                    Helps.Helps.help_cboot();
                    break;
                case "help.web":
                case "help.49":
                    Helps.Helps.help_web();
                    break;
                case "help.sleep":
                case "help.48":
                    Helps.Helps.help_sleep();
                    break;
                case "help.paint":
                case "help.47":
                    Helps.Helps.help_paint();
                    break;
                case "help.music":
                case "help.46":
                    Helps.Helps.help_music();
                    break;
                case "help.tag":
                    Helps.Helps.help_tag();
                    break;
                case "help.war":
                case "help.45":
                    Helps.Helps.help_war();
                    break;
                case "help.pwd":
                    Helps.Helps.help_pwd();
                    break;
                case "help.round":
                case "help.44":
                    Helps.Helps.help_round();
                    break;
                case "help.sqrt":
                case "help.43":
                    Helps.Helps.help_sqrt();
                    break;
                case "help.hello":
                case "help.hi":
                    Helps.Helps.help_hello();
                    break;
                case "help.uname":
                    Helps.Helps.help_uname();
                    break;
                case "help.whoami":
                    Helps.Helps.help_whoami();
                    break;
                case "help.file":
                case "help.42":
                    Helps.Helps.help_file();
                    break;
                case "help.reboot":
                    Helps.Helps.help_reboot();
                    break;
                case "help.clearhistory":
                case "help.clear_history":
                case "help.clear history":
                    Helps.Helps.help_clearhistory();
                    break;
                case "help.notepad":
                case "help.note pad":
                case "help.note_pad":
                case "help.41":
                    Helps.Helps.help_notepad();
                    break;
                case "help.history":
                    Helps.Helps.help_history();
                    break;
                case "help.spell":
                case "help.40":
                    Helps.Helps.help_spell();
                    break;
                case "help.persiandate":
                case "help.persian date":
                case "help.persian_date":
                case "help.39":
                    Helps.Helps.help_persian_date();
                    break;
                case "help.versionnote":
                case "help.version note":
                case "help.version_note":
                case "help.38":
                    Helps.Helps.help_version_note();
                    break;
                case "help.age calc":
                case "help.agecalc":
                case "help.age_calc":
                case "help.age calculator":
                case "help.agecalculator":
                case "help.age_calculator":
                case "help.37":
                    Helps.Helps.help_age_calc();
                    break;
                case "help.geometry":
                case "help.36":
                    Helps.Helps.help_geometry();
                    break;
                case "help.password":
                case "help.35":
                    Helps.Helps.help_password();
                    break;
                case "help.color":
                case "help.34":
                    Helps.Helps.help_color();
                    break;
                case "help.space":
                    Helps.Helps.help_space();
                    break;
                case "help.version":
                case "help.ver":
                case "help.33":
                    Helps.Helps.help_version();
                    break;
                case "help.timer":
                case "help.32":
                    Helps.Helps.help_timer();
                    break;
                case "help.time":
                case "help.31":
                    Helps.Helps.help_time();
                    break;
                case "help.spin":
                case "help.30":
                    Helps.Helps.help_spin();
                    break;
                case "help.shortcut":
                case "help.s":
                case "help.short cut":
                case "help.short_cut":
                    Helps.Helps.help_shortcut();
                    break;
                case "help.rps":
                case "help.rockpaperscissors":
                case "help.rock paper scissors":
                case "help.rock_paper_scissors":
                case "help.rockpaper scissors":
                case "help.rockpaper_scissors":
                case "help.rock paperscissors":
                case "help.rock_paperscissors":
                case "help.29":
                    Helps.Helps.help_rps();
                    break;
                case "help.randomletter":
                case "help.random letter":
                case "help.random_letter":
                case "help.27":
                    Helps.Helps.help_random_letter();
                    break;
                case "help.randomnumber":
                case "help.random number":
                case "help.random_number":
                case "help.28":
                    Helps.Helps.help_random_number();
                    break;
                case "help.randomgame":
                case "help.random game":
                case "help.random_game":
                case "help.26":
                    Helps.Helps.help_random_game();
                    break;
                case "help.prompt":
                case "help.25":
                    Helps.Helps.help_prompt();
                    break;
                case "help.print":
                case "help.24":
                    Helps.Helps.help_print();
                    break;
                case "help.percen":
                case "help.23":
                    Helps.Helps.help_percen();
                    break;
                case "help.pause":
                    Helps.Helps.help_pause();
                    break;
                case "help.multiplication":
                case "help.22":
                    Helps.Helps.help_multiplication();
                    break;
                case "help.mathpower":
                case "help.mpower":
                case "help.math power":
                case "help.m power":
                case "help.math_power":
                case "help.m_power":
                case "help.21":
                    Helps.Helps.help_math_power();
                    break;
                case "help.math":
                case "help.20":
                    Helps.Helps.help_math();
                    break;
                case "help.luckydraw":
                case "help.lucky draw":
                case "help.lucky_draw":
                case "help.19":
                    Helps.Helps.help_lucky_draw();
                    break;
                case "help.letter":
                case "help.18":
                    Helps.Helps.help_letter();
                    break;
                case "help.info":
                case "help.17":
                    Helps.Helps.help_info();
                    break;
                case "help.home":
                    Helps.Helps.help_home();
                    break;
                case "help.help":
                    Helps.Helps.help_help();
                    break;
                case "help.game":
                case "help.16":
                    Helps.Helps.help_game();
                    break;
                case "help.familyname":
                case "help.family name":
                case "help.family_name":
                case "help.15":
                    Helps.Helps.help_familyname();
                    break;
                case "help.exit":
                    Helps.Helps.help_exit();
                    break;
                case "help.odd":
                case "help.14":
                    Helps.Helps.help_odd();
                    break;
                case "help.even":
                    Helps.Helps.help_even();
                    break;
                case "help.echo":
                case "help.13":
                    Helps.Helps.help_echo();
                    break;
                case "help.division":
                case "help.12":
                    Helps.Helps.help_division();
                    break;
                case "help.dice":
                case "help.11":
                    Helps.Helps.help_dice();
                    break;
                case "help.average":
                case "help.1":
                case "help.01":
                    Helps.Helps.help_average();
                    break;
                case "help.banner":
                case "help.2":
                case "help.02":
                    Helps.Helps.help_banner();
                    break;
                case "help.big to small":
                case "help.bigtosmall":
                case "help.big_to_small":
                case "help.bigto small":
                case "help.bigto_small":
                case "help.big tosmall":
                case "help.big_tosmall":
                case "help.3":
                case "help.03":
                    Helps.Helps.help_bigtosmall();
                    break;
                case "help.small_to_big":
                case "help.smallto big":
                case "help.smallto_big":
                case "help.small tobig":
                case "help.small_tobig":
                case "help.small to big":
                case "help.smalltobig":
                    Helps.Helps.help_smalltobig();
                    break;
                case "help.bmi":
                case "help.4":
                case "help.04":
                    Helps.Helps.help_bmi();
                    break;
                case "help.break":
                case "help.00":
                    Helps.Helps.help_break();
                    break;
                case "help.calculator":
                case "help.calc":
                case "help.5":
                case "help.05":
                    Helps.Helps.help_calculator();
                    break;
                case "help.character":
                case "help.char":
                case "help.6":
                case "help.06":
                    Helps.Helps.help_character();
                    break;
                case "help.clear":
                case "help.cls":
                    Helps.Helps.help_clear();
                    break;
                case "help.clearall":
                case "help.clear all":
                case "help.clear_all":
                    Helps.Helps.help_clearall();
                    break;
                case "help.coin":
                case "help.7":
                case "help.07":
                    Helps.Helps.help_coin();
                    break;
                case "help.comparator":
                case "help.comp":
                case "help.8":
                case "help.08":
                    Helps.Helps.help_comparator();
                    break;
                case "help.counter":
                case "help.9":
                case "help.09":
                    Helps.Helps.help_counter();
                    break;
                case "help.date":
                case "help.10":
                    Helps.Helps.help_date();
                    break;
                ////////////////////////////////////////////////////////////////////////////////////////////////////////////					 
                case "ver.date":
                case "version.date":
                case "ver.10":
                case "version.10":
                    Versions.ver_command_date();
                    break;
                case "ver.counter":
                case "version.counter":
                case "ver.9":
                case "version.9":
                case "ver.09":
                case "version.09":
                    Versions.ver_command_counter();
                    break;
                case "ver.comp":
                case "version.comp":
                case "ver.comparator":
                case "version.comparator":
                case "ver.8":
                case "version.8":
                case "ver.08":
                case "version.08":
                    Versions.ver_command_comparator();
                    break;
                case "ver.coin":
                case "version.coin":
                case "ver.7":
                case "version.7":
                case "ver.07":
                case "version.07":
                    Versions.ver_command_coin();
                    break;
                case "ver.clearall":
                case "ver.clear all":
                case "ver.clear_all":
                case "version.clearall":
                case "version.clear all":
                case "version.clear_all":
                    Versions.ver_command_clearall();
                    break;
                case "ver.clear":
                case "version.clear":
                    Versions.ver_command_clear();
                    break;
                case "ver.char":
                case "version.char":
                case "ver.character":
                case "version.character":
                case "ver.6":
                case "version.6":
                case "ver.06":
                case "version.06":
                    Versions.ver_command_character();
                    break;
                case "ver.calc":
                case "version.calc":
                case "ver.calculator":
                case "version.calculator":
                case "ver.5":
                case "version.5":
                case "ver.05":
                case "version.05":
                    Versions.ver_command_calculator();
                    break;
                case "ver.bmi":
                case "version.bmi":
                case "ver.4":
                case "version.4":
                case "ver.04":
                case "version.04":
                    Versions.ver_command_bmi();
                    break;
                case "ver.big to small":
                case "ver.bigtosmall":
                case "ver.big_to_small":
                case "ver.bigto small":
                case "ver.bigto_small":
                case "ver.big tosmall":
                case "ver.big_tosmall":
                case "version.big to small":
                case "version.bigtosmall":
                case "version.big_to_small":
                case "version.bigto small":
                case "version.bigto_small":
                case "version.big tosmall":
                case "version.big_tosmall":
                case "ver.small to big":
                case "ver.smalltobig":
                case "ver.small_to_big":
                case "ver.smallto big":
                case "ver.smallto_big":
                case "ver.small tobig":
                case "ver.small_tobig":
                case "version.small to big":
                case "version.smalltobig":
                case "version.small_to_big":
                case "version.smallto big":
                case "version.smallto_big":
                case "version.small tobig":
                case "version.small_tobig":
                case "ver.3":
                case "version.3":
                case "ver.03":
                case "version.03":
                    Versions.ver_command_bigtosmall();
                    break;
                case "ver.banner":
                case "version.banner":
                case "ver.2":
                case "version.2":
                case "ver.02":
                case "version.02":
                    Versions.ver_command_banner();
                    break;
                case "ver.average":
                case "version.average":
                case "ver.1":
                case "version.1":
                case "ver.01":
                case "version.01":
                    Versions.ver_command_average();
                    break;
                case "ver.dice":
                case "version.dice":
                case "ver.11":
                case "version.11":
                    Versions.ver_command_dice();
                    break;
                case "ver.division":
                case "version.division":
                case "ver.12":
                case "version.12":
                    Versions.ver_command_division();
                    break;
                case "ver.echo":
                case "version.echo":
                case "ver.13":
                case "version.13":
                    Versions.ver_command_echo();
                    break;
                case "ver.odd":
                case "version.odd":
                case "ver.even":
                case "version.even":
                case "ver.14":
                case "version.14":
                    Versions.ver_command_odd();
                    break;
                case "ver.exit":
                case "version.exit":
                    Versions.ver_command_exit();
                    break;
                case "ver.familyname":
                case "version.familyname":
                case "ver.family name":
                case "version.family name":
                case "ver.family_name":
                case "version.family_name":
                case "ver.15":
                case "version.15":
                    Versions.ver_command_familyname();
                    break;
                case "ver.game":
                case "version.game":
                case "ver.16":
                case "version.16":
                    Versions.ver_command_game();
                    break;
                case "ver.help":
                case "version.help":
                    Versions.ver_command_help();
                    break;
                case "ver.home":
                case "version.home":
                    Versions.ver_command_home();
                    break;
                case "ver.info":
                case "version.info":
                case "ver.17":
                case "version.17":
                    Versions.ver_command_info();
                    break;
                case "ver.letter":
                case "version.letter":
                case "ver.18":
                case "version.18":
                    Versions.ver_command_letter();
                    break;
                case "ver.luckydraw":
                case "version.luckydraw":
                case "ver.lucky draw":
                case "version.lucky draw":
                case "ver.lucky_draw":
                case "version.lucky_draw":
                case "ver.19":
                case "version.19":
                    Versions.ver_command_luckydraw();
                    break;
                case "ver.math":
                case "version.math":
                case "ver.20":
                case "version.20":
                    Versions.ver_command_math();
                    break;
                case "ver.mathpower":
                case "ver.mpower":
                case "ver.math power":
                case "ver.m power":
                case "ver.math_power":
                case "ver.m_power":
                case "version.mathpower":
                case "version.mpower":
                case "version.math power":
                case "version.m power":
                case "version.math_power":
                case "version.m_power":
                case "ver.21":
                case "version.21":
                    Versions.ver_command_mathpower();
                    break;
                case "ver.multiplication":
                case "version.multiplication":
                case "ver.22":
                case "version.22":
                    Versions.ver_command_multiplication();
                    break;
                case "ver.pause":
                case "version.pause":
                    Versions.ver_command_pause();
                    break;
                case "ver.percen":
                case "version.percen":
                case "ver.23":
                case "version.23":
                    Versions.ver_command_percen();
                    break;
                case "ver.print":
                case "version.print":
                case "ver.24":
                case "version.24":
                    Versions.ver_command_print();
                    break;
                case "ver.prompt":
                case "version.prompt":
                case "ver.25":
                case "version.25":
                    Versions.ver_command_prompt();
                    break;
                case "ver.randomgame":
                case "ver.random game":
                case "ver.random_game":
                case "version.randomgame":
                case "version.random game":
                case "version.random_game":
                case "ver.26":
                case "version.26":
                    Versions.ver_command_randomgame();
                    break;
                case "ver.randomnumber":
                case "ver.random number":
                case "ver.random_number":
                case "version.randomnumber":
                case "version.random number":
                case "version.random_number":
                case "ver.28":
                case "version.28":
                    Versions.ver_command_randomnumber();
                    break;
                case "ver.randomletter":
                case "ver.random letter":
                case "ver.random_letter":
                case "version.randomletter":
                case "version.random letter":
                case "version.random_letter":
                case "ver.27":
                case "version.27":
                    Versions.ver_command_randomletter();
                    break;
                case "ver.rps":
                case "ver.rockpaperscissors":
                case "ver.rock paper scissors":
                case "ver.rock_paper_scissors":
                case "ver.rockpaper scissors":
                case "ver.rockpaper_scissors":
                case "ver.rock paperscissors":
                case "ver.rock_paperscissors":
                case "version.rps":
                case "version.rockpaperscissors":
                case "version.rock paper scissors":
                case "version.rock_paper_scissors":
                case "version.rockpaper scissors":
                case "version.rockpaper_scissors":
                case "version.rock paperscissors":
                case "version.rock_paperscissors":
                case "ver.29":
                case "version.29":
                    Versions.ver_command_rps();
                    break;
                case "ver.spin":
                case "version.spin":
                case "ver.30":
                case "version.30":
                    Versions.ver_command_spin();
                    break;
                case "ver.time":
                case "version.time":
                case "ver.31":
                case "version.31":
                    Versions.ver_command_time();
                    break;
                case "ver.timer":
                case "version.timer":
                case "ver.32":
                case "version.32":
                    Versions.ver_command_timer();
                    break;
                case "ver.version":
                case "version.version":
                case "ver.ver":
                case "version.ver":
                case "ver.33":
                case "version.33":
                    Versions.ver_command_version();
                    break;
                case "ver.space":
                case "version.space":
                    Versions.ver_command_space();
                    break;
                case "ver.color":
                case "version.color":
                case "ver.34":
                case "version.34":
                    Versions.ver_command_color();
                    break;
                case "ver.password":
                case "version.password":
                case "ver.35":
                case "version.35":
                    Versions.ver_command_password();
                    break;
                case "ver.geometry":
                case "version.geometry":
                case "ver.36":
                case "version.36":
                    Versions.ver_command_geometry();
                    break;
                case "ver.agecalc":
                case "ver.age calc":
                case "ver.age_calc":
                case "ver.age calculator":
                case "ver.agecalculator":
                case "ver.age_calculator":
                case "version.agecalc":
                case "version.age calc":
                case "version.age_calc":
                case "version.age calculator":
                case "version.agecalculator":
                case "version.age_calculator":
                case "ver.37":
                case "version.37":
                    Versions.ver_command_agecalc();
                    break;
                case "ver.versionnote":
                case "ver.version note":
                case "ver.version_note":
                case "version.versionnote":
                case "version.version note":
                case "version.version_note":
                case "ver.38":
                case "version.38":
                    Versions.ver_command_versionnote();
                    break;
                case "ver.persiandate":
                case "ver.persian date":
                case "ver.persian_date":
                case "version.persiandate":
                case "version.persian date":
                case "version.persian_date":
                case "ver.39":
                case "version.39":
                    Versions.ver_command_persiandate();
                    break;
                case "ver.spell":
                case "version.spell":
                case "ver.40":
                case "version.40":
                    Versions.ver_command_spell();
                    break;
                case "ver.history":
                case "version.history":
                    Versions.ver_command_history();
                    break;
                case "ver.notepad":
                case "ver.note pad":
                case "ver.note_pad":
                case "version.notepad":
                case "version.note pad":
                case "version.note_pad":
                case "ver.41":
                case "version.41":
                    Versions.ver_command_notepad();
                    break;
                case "ver.clearhistory":
                case "ver.clear history":
                case "ver.clear_history":
                case "version.clearhistory":
                case "version.clear history":
                case "version.clear_history":
                    Versions.ver_command_clearhistory();
                    break;
                case "ver.reboot":
                case "version.reboot":
                    Versions.ver_command_reboot();
                    break;
                case "ver.file":
                case "version.file":
                case "ver.42":
                case "version.42":
                    Versions.ver_command_file();
                    break;
                case "ver.whoami":
                case "version.whoami":
                    Versions.ver_command_whoami();
                    break;
                case "ver.hello":
                case "version.hello":
                    Versions.ver_command_hello();
                    break;
                case "ver.uname":
                case "version.uname":
                    Versions.ver_command_uname();
                    break;
                case "ver.sqrt":
                case "version.sqrt":
                case "ver.43":
                case "version.43":
                    Versions.ver_command_sqrt();
                    break;
                case "ver.round":
                case "version.round":
                case "ver.44":
                case "version.44":
                    Versions.ver_command_round();
                    break;
                case "ver.pwd":
                case "version.pwd":
                    Versions.ver_command_pwd();
                    break;
                case "ver.war":
                case "version.war":
                case "ver.45":
                case "version.45":
                    Versions.ver_command_war();
                    break;
                case "ver.tag":
                case "version.tag":
                    Versions.ver_command_tag();
                    break;
                case "ver.music":
                case "version.music":
                case "ver.46":
                case "version.46":
                    Versions.ver_command_music();
                    break;
                case "ver.paint":
                case "version.paint":
                case "ver.47":
                case "version.47":
                    Versions.ver_command_paint();
                    break;
                case "ver.sleep":
                case "version.sleep":
                case "ver.48":
                case "version.48":
                    Versions.ver_command_sleep();
                    break;
                case "ver.web":
                case "version.web":
                case "ver.49":
                case "version.49":
                    Versions.ver_command_web();
                    break;              
                case "color.0":
                case "color.no":
                case "color.not":
                case "color.nothing":
                    Commands.Color_Not();
                    break;
                case "color.1":
                case "color.01":
                case "color.yellow":
                    Commands.Color_Yellow();
                    break;
                case "color.3":
                case "color.03":
                case "color.green":
                    Commands.Color_Green();
                    break;
                case "color.5":
                case "color.05":
                case "color.cyan":
                    Commands.Color_Cyan();
                    break;
                case "color.7":
                case "color.07":
                case "color.blue":
                    Commands.Color_Blue();
                    break;
                case "color.9":
                case "color.09":
                case "color.magenta":
                    Commands.Color_Magenta();
                    break;
                case "color.11":
                case "color.red":
                    Commands.Color_Red();
                    break;
                case "color.6":
                case "color.06":
                case "color.darkcyan":
                case "color.dark cyan":
                case "color.dark_cyan":
                    Commands.Color_DarkCyan();
                    break;
                case "color.12":
                case "color.darkred":
                case "color.dark red":
                case "color.dark_red":
                    Commands.Color_DarkRed();
                    break;
                case "color.8":
                case "color.08":
                case "color.darkblue":
                case "color.dark blue":
                case "color.dark_blue":
                    Commands.Color_DarkBlue();
                    break;
                case "color.4":
                case "color.04":
                case "color.darkgreen":
                case "color.dark green":
                case "color.dark_green":
                    Commands.Color_DarkGreen();
                    break;
                case "color.2":
                case "color.02":
                case "color.darkyellow":
                case "color.dark yellow":
                case "color.dark_yellow":
                    Commands.Color_DarkYellow();
                    break;
                case "color.10":
                case "color.darkmagenta":
                case "color.dark magenta":
                case "color.dark_magenta":
                    Commands.Color_DarkMagenta();
                    break;
                case "date.d":
                case "date.day":
                    Commands.Date_Day();
                    break;
                case "date.m":
                case "date.month":
                    Commands.Date_Month();
                    break;
                case "date.y":
                case "date.year":
                    Commands.Date_Year();
                    break;
                case "echo.red":
                    Commands.echo_red();
                    break;
                case "echo.darkgreen":
                case "echo.dark green":
                case "echo.dark_green":
                    Commands.echo_darkgreen();
                    break;
                case "echo.blue":
                    Commands.echo_blue();
                    break;
                case "echo.green":
                    Commands.echo_green();
                    break;
                case "echo.yellow":
                    Commands.echo_yellow();
                    break;
                case "echo.magenta":
                    Commands.echo_magenta();
                    break;
                case "echo.darkred":
                case "echo.dark red":
                case "echo.dark_red":
                    Commands.echo_darkred();
                    break;
                case "echo.cyan":
                    Commands.echo_cyan();
                    break;
                case "echo.darkyellow":
                case "echo.dark yellow":
                case "echo.dark_yellow":
                    Commands.echo_darkyellow();
                    break;
                case "echo.darkgray":
                case "echo.dark gray":
                case "echo.dark_gray":
                    Commands.echo_darkgray();
                    break;
                case "echo.white":
                    Commands.echo_white();
                    break;
                case "echo.darkmagenta":
                case "echo.dark magenta":
                case "echo.dark_magenta":
                    Commands.echo_darkmagenta();
                    break;
                case "echo.darkcyan":
                case "echo.dark cyan":
                case "echo.dark_cyan":
                    Commands.echo_darkcyan();
                    break;
                case "echo.gray":
                    Commands.echo_gray();
                    break;
                case "echo.darkblue":
                case "echo.dark blue":
                case "echo.dark_blue":
                    Commands.echo_darkblue();
                    break;
                case "time.s":
                case "time.second":
                    Commands.Time_Second();
                    break;
                case "time.m":
                case "time.minute":
                    Commands.Time_Minute();
                    break;
                case "time.h":
                case "time.hour":
                    Commands.Time_Hour();
                    break;
                case "file.new":
                case "file.create":
                case "file.1":
                case "file.01":
                    Commands.Set_File_New();
                    break;
                case "file.search":
                case "file.2":
                case "file.02":
                    Commands.Set_File_Search();
                    break;
                case "file.write":
                case "file.3":
                case "file.03":
                    Commands.Set_File_Write();
                    break;
                case "file.read":
                case "file.4":
                case "file.04":
                    Commands.Set_File_Read();
                    break;
                case "file.delete":
                case "file.del":
                case "file.5":
                case "file.05":
                    Commands.Set_File_Delete();
                    break;
                case "file.rename":
                case "file.6":
                case "file.06":
                    Commands.Set_File_Rename();
                    break;
                case "file.copy":
                case "file.7":
                case "file.07":
                    Commands.Set_File_Copy();
                    break;
                case "file.info":
                case "file.8":
                case "file.08":
                    Commands.Set_File_Info();
                    break;
                case "persiandate.day":
                case "persian date.day":
                case "persian_date.day":
                case "persiandate.d":
                case "persian date.d":
                case "persian_date.d":
                    Commands.Persian_Date_Day();
                    break;
                case "persiandate.month":
                case "persian date.month":
                case "persian_date.month":
                case "persiandate.m":
                case "persian date.m":
                case "persian_date.m":
                    Commands.Persian_Date_Month();
                    break;
                case "persiandate.year":
                case "persian date.year":
                case "persian_date.year":
                case "persiandate.y":
                case "persian date.y":
                case "persian_date.y":
                    Commands.Persian_Date_Year();
                    break;
                case "geometry.square":
                case "geometry.1":
                case "geometry.01":
                    Commands.Set_Square();
                    break;
                case "geometry.rectangle":
                case "geometry.2":
                case "geometry.02":
                    Commands.Set_Rectangle();
                    break;
                case "geometry.parallelogram":
                case "geometry.3":
                case "geometry.03":
                    Commands.Set_Parallelogram();
                    break;
                case "geometry.rhombus":
                case "geometry.4":
                case "geometry.04":
                    Commands.Set_Rhombus();
                    break;
                case "geometry.triangle":
                case "geometry.5":
                case "geometry.05":
                    Commands.Set_Triangle();
                    break;
                case "geometry.trapezoid":
                case "geometry.6":
                case "geometry.06":
                    Commands.Set_Trapezoid();
                    break;
                case "geometry.pentagon":
                case "geometry.7":
                case "geometry.07":
                    Commands.Set_Pentagon();
                    break;
                case "geometry.hexagon":
                case "geometry.8":
                case "geometry.08":
                    Commands.Set_Hexagon();
                    break;
                case "geometry.octagonal":
                case "geometry.9":
                case "geometry.09":
                    Commands.Set_Octagonal();
                    break;
                case "history.clear":
                    History.ClearHistory();
                    break;
                case "version.cludeos":
                case "version.clude":
                case "version.clude os":
                case "version.clude_os":
                case "version.os":
                case "ver.cludeos":
                case "ver.clude":
                case "ver.clude os":
                case "ver.clude_os":
                case "ver.os":
                    Versions.Version_CludeOS();
                    break;
                case "version.shell":
                case "version.break":
                case "ver.shell":
                case "ver.break":
                case "ver.00":
                case "version.00":
                case "ver.s":
                case "ver.shortcut":
                case "ver.short cut":
                case "ver.short_cut":
                case "version.s":
                case "version.shortcut":
                case "version.short cut":
                case "version.short_cut":
                    Versions.Version_Shell();
                    break;
                case "version.security":
                case "version.cs":
                case "ver.security":
                case "ver.cs":
                    Versions.Version_Security();
                    break;
                case "version.system":
                case "ver.system":
                    Versions.Version_System();
                    break;
                case "info.1":
                case "info.01":
                    Commands.Info_1();
                    break;
                case "info.2":
                case "info.02":
                    Commands.Info_2();
                    break;
                case "info.3":
                case "info.03":
                    Commands.Info_3();
                    break;
                case "info.4":
                case "info.04":
                    Commands.Info_4();
                    break;
                case "whoami.username":
                case "whoami.user name":
                case "whoami.user_name":
                    Commands.Whoami_username();
                    break;
                case "whoami.hostname":
                case "whoami.host name":
                case "whoami.host_name":
                    Commands.Whoami_hostname();
                    break;
                case "age calc.month":
                case "agecalc.month":
                case "age_calc.month":
                case "age calculator.month":
                case "agecalculator.month":
                case "age_calculator.month":
                    Commands.Age_Calc_Month();
                    break;
                case "age calc.week":
                case "agecalc.week":
                case "age_calc.week":
                case "age calculator.week":
                case "agecalculator.week":
                case "age_calculator.week":
                    Commands.Age_Calc_Week();
                    break;
                case "age calc.day":
                case "agecalc.day":
                case "age_calc.day":
                case "age calculator.day":
                case "agecalculator.day":
                case "age_calculator.day":
                    Commands.Age_Calc_Day();
                    break;
                case "age calc.hour":
                case "agecalc.hour":
                case "age_calc.hour":
                case "age calculator.hour":
                case "agecalculator.hour":
                case "age_calculator.hour":
                    Commands.Age_Calc_Hour();
                    break;
                case "age calc.minute":
                case "agecalc.minute":
                case "age_calc.minute":
                case "age calculator.minute":
                case "agecalculator.minute":
                case "age_calculator.minute":
                    Commands.Age_Calc_Minute();
                    break;
                case "age calc.second":
                case "agecalc.second":
                case "age_calc.second":
                case "age calculator.second":
                case "agecalculator.second":
                case "age_calculator.second":
                    Commands.Age_Calc_Second();
                    break;
                case "math.plus":
                case "math.+":
                    Commands.Math_Plus();
                    break;
                case "math.minus":
                case "math.-":
                    Commands.Math_Minus();
                    break;
                case "math.multiplication":
                case "math.*":
                    Commands.Math_Multiplication();
                    break;
                case "math.division":
                case "math./":
                    Commands.Math_Division();
                    break;
                case "math.power":
                case "math.**":
                    Commands.Math_Command_Power();
                    break;
                case "letter.1":
                case "letter.01":
                    Commands.Letter_1();
                    break;
                case "letter.2":
                case "letter.02":
                    Commands.Letter_2();
                    break;
                case "letter.3":
                case "letter.03":
                    Commands.Letter_3();
                    break;
                case "letter.4":
                case "letter.04":
                    Commands.Letter_4();
                    break;
                case "letter.5":
                case "letter.05":
                    Commands.Letter_5();
                    break;
                case "letter.6":
                case "letter.06":
                    Commands.Letter_6();
                    break;
                case "letter.7":
                case "letter.07":
                    Commands.Letter_7();
                    break;
                case "letter.8":
                case "letter.08":
                    Commands.Letter_8();
                    break;
                case "letter.9":
                case "letter.09":
                    Commands.Letter_9();
                    break;
                case "letter.10":
                    Commands.Letter_10();
                    break;
                case "letter.11":
                    Commands.Letter_11();
                    break;
                case "letter.12":
                    Commands.Letter_12();
                    break;
                case "letter.13":
                    Commands.Letter_13();
                    break;
                case "letter.14":
                    Commands.Letter_14();
                    break;
                case "letter.15":
                    Commands.Letter_15();
                    break;
                case "letter.16":
                    Commands.Letter_16();
                    break;
                case "letter.17":
                    Commands.Letter_17();
                    break;
                case "letter.18":
                    Commands.Letter_18();
                    break;
                case "letter.19":
                    Commands.Letter_19();
                    break;
                case "letter.20":
                    Commands.Letter_20();
                    break;
                case "letter.21":
                    Commands.Letter_21();
                    break;
                case "letter.22":
                    Commands.Letter_22();
                    break;
                case "letter.23":
                    Commands.Letter_23();
                    break;
                case "letter.24":
                    Commands.Letter_24();
                    break;
                case "letter.25":
                    Commands.Letter_25();
                    break;
                case "letter.26":
                    Commands.Letter_26();
                    break;
                case "letter.a":
                    Commands.Letter_A();
                    break;
                case "letter.b":
                    Commands.Letter_B();
                    break;
                case "letter.c":
                    Commands.Letter_C();
                    break;
                case "letter.d":
                    Commands.Letter_D();
                    break;
                case "letter.e":
                    Commands.Letter_E();
                    break;
                case "letter.f":
                    Commands.Letter_F();
                    break;
                case "letter.g":
                    Commands.Letter_G();
                    break;
                case "letter.h":
                    Commands.Letter_H();
                    break;
                case "letter.i":
                    Commands.Letter_I();
                    break;
                case "letter.j":
                    Commands.Letter_J();
                    break;
                case "letter.k":
                    Commands.Letter_K();
                    break;
                case "letter.l":
                    Commands.Letter_L();
                    break;
                case "letter.m":
                    Commands.Letter_M();
                    break;
                case "letter.n":
                    Commands.Letter_N();
                    break;
                case "letter.o":
                    Commands.Letter_O();
                    break;
                case "letter.p":
                    Commands.Letter_P();
                    break;
                case "letter.q":
                    Commands.Letter_Q();
                    break;
                case "letter.r":
                    Commands.Letter_R();
                    break;
                case "letter.s":
                    Commands.Letter_S();
                    break;
                case "letter.t":
                    Commands.Letter_T();
                    break;
                case "letter.u":
                    Commands.Letter_U();
                    break;
                case "letter.v":
                    Commands.Letter_V();
                    break;
                case "letter.w":
                    Commands.Letter_W();
                    break;
                case "letter.x":
                    Commands.Letter_X();
                    break;
                case "letter.y":
                    Commands.Letter_Y();
                    break;
                case "letter.z":
                    Commands.Letter_Z();
                    break;
                case "letter.total":
                    Commands.Letter_Total();
                    break;
                case "rps.rock":
                case "rockpaperscissors.rock":
                case "rock paper scissors.rock":
                case "rock_paper_scissors.rock":
                case "rockpaper scissors.rock":
                case "rockpaper_scissors.rock":
                case "rock paperscissors.rock":
                case "rock_paperscissors.rock":
                    Commands.Rps_Rock();
                    break;
                case "rps.paper":
                case "rockpaperscissors.paper":
                case "rock paper scissors.paper":
                case "rock_paper_scissors.paper":
                case "rockpaper scissors.paper":
                case "rockpaper_scissors.paper":
                case "rock paperscissors.paper":
                case "rock_paperscissors.paper":
                    Commands.Rps_Paper();
                    break;
                case "rps.scissors":
                case "rockpaperscissors.scissors":
                case "rock paper scissors.scissors":
                case "rock_paper_scissors.scissors":
                case "rockpaper scissors.scissors":
                case "rockpaper_scissors.scissors":
                case "rock paperscissors.scissors":
                case "rock_paperscissors.scissors":
                    Commands.Rps_Scissors();
                    break;
                case "notepad.new":
                case "note pad.new":
                case "note_pad.new":
                    Commands.NotePad_New();
                    break;
                case "notepad.show":
                case "note pad.show":
                case "note_pad.show":
                    Commands.NotePad_Show();
                    break;
                case "notepad.delete":
                case "note pad.delete":
                case "note_pad.delete":
                case "notepad.del":
                case "note pad.del":
                case "note_pad.del":
                    Commands.NotePad_Delete();
                    break;
                case "notepad.number":
                case "note pad.number":
                case "note_pad.number":
                    Commands.NotePad_Number();
                    break;
                case "music.custom":
                    Commands.Music_Custom();
                    break;
                case "music.1":
                case "music.!":
                    Commands.music_1();
                    break;
                case "music.2":
                case "music.@":
                    Commands.music_2();
                    break;
                case "music.3":
                case "music.#":
                    Commands.music_3();
                    break;
                case "music.4":
                case "music.$":
                    Commands.music_4();
                    break;
                case "music.5":
                case "music.%":
                    Commands.music_5();
                    break;
                case "music.6":
                case "music.^":
                    Commands.music_6();
                    break;
                case "music.7":
                case "music.&":
                    Commands.music_7();
                    break;
                case "music.8":
                case "music.*":
                    Commands.music_8();
                    break;
                case "music.9":
                case "music.(":
                    Commands.music_9();
                    break;
                case "music.0":
                case "music.)":
                    Commands.music_0();
                    break;
                case "music.q":
                    Commands.music_q();
                    break;
                case "music.w":
                    Commands.music_w();
                    break;
                case "music.e":
                    Commands.music_e();
                    break;
                case "music.r":
                    Commands.music_r();
                    break;
                case "music.t":
                    Commands.music_t();
                    break;
                case "music.y":
                    Commands.music_y();
                    break;
                case "music.u":
                    Commands.music_u();
                    break;
                case "music.i":
                    Commands.music_i();
                    break;
                case "music.o":
                    Commands.music_o();
                    break;
                case "music.p":
                    Commands.music_p();
                    break;
                case "music.a":
                    Commands.music_a();
                    break;
                case "music.s":
                    Commands.music_s();
                    break;
                case "music.d":
                    Commands.music_d();
                    break;
                case "music.f":
                    Commands.music_f();
                    break;
                case "music.g":
                    Commands.music_g();
                    break;
                case "music.h":
                    Commands.music_h();
                    break;
                case "music.j":
                    Commands.music_j();
                    break;
                case "music.k":
                    Commands.music_k();
                    break;
                case "music.l":
                    Commands.music_l();
                    break;
                case "music.z":
                    Commands.music_z();
                    break;
                case "music.x":
                    Commands.music_x();
                    break;
                case "music.c":
                    Commands.music_c();
                    break;
                case "music.v":
                    Commands.music_v();
                    break;
                case "music.b":
                    Commands.music_b();
                    break;
                case "music.n":
                    Commands.music_n();
                    break;
                case "music.m":
                    Commands.music_m();
                    break;
                case "game.1":
                case "game.01":
                case "game.coin":
                    Commands.Coin();
                    break;
                case "game.2":
                case "game.02":
                case "game.dice":
                    Commands.Dice();
                    break;
                case "game.3":
                case "game.03":
                case "game.familyname":
                case "game.family name":
                case "game.family_name":
                    Commands.FamilyName();
                    break;
                case "game.4":
                case "game.04":
                case "game.luckydraw":
                case "game.lucky draw":
                case "game.lucky_draw":
                    Commands.LuckyDraw();
                    break;
                case "game.5":
                case "game.05":
                case "game.randomgame":
                case "game.random game":
                case "game.random_game":
                    Commands.Random_Game();
                    break;
                case "game.6":
                case "game.06":
                case "game.rps":
                case "game.rockpaperscissors":
                case "game.rock paper scissors":
                case "game.rock_paper_scissors":
                case "game.rockpaper scissors":
                case "game.rockpaper_scissors":
                case "game.rock paperscissors":
                case "game.rock_paperscissors":
                    Commands.Rps();
                    break;
                case "game.7":
                case "game.07":
                case "game.spin":
                    Commands.Spin();
                    break;
                case "game.8":
                case "game.08":
                case "game.war":
                    Commands.War();
                    break;
                case "calculator.1":
                case "calc.1":
                case "calculator.01":
                case "calc.01":
                case "calculator.average":
                case "calc.average":
                    Commands.Average();
                    break;
                case "calculator.2":
                case "calc.2":
                case "calculator.02":
                case "calc.02":
                case "calculator.big to small":
                case "calculator.bigtosmall":
                case "calculator.small to big":
                case "calculator.smalltobig":
                case "calculator.big_to_small":
                case "calculator.small_to_big":
                case "calculator.smallto big":
                case "calculator.smallto_big":
                case "calculator.small tobig":
                case "calculator.small_tobig":
                case "calculator.bigto small":
                case "calculator.bigto_small":
                case "calculator.big tosmall":
                case "calculator.big_tosmall":
                case "calc.big to small":
                case "calc.bigtosmall":
                case "calc.small to big":
                case "calc.smalltobig":
                case "calc.big_to_small":
                case "calc.small_to_big":
                case "calc.smallto big":
                case "calc.smallto_big":
                case "calc.small tobig":
                case "calc.small_tobig":
                case "calc.bigto small":
                case "calc.bigto_small":
                case "calc.big tosmall":
                case "calc.big_tosmall":
                    Commands.Big_To_Small();
                    break;
                case "calculator.3":
                case "calc.3":
                case "calculator.03":
                case "calc.03":
                case "calculator.bmi":
                case "calc.bmi":
                    Commands.Bmi();
                    break;
                case "calculator.4":
                case "calc.4":
                case "calculator.04":
                case "calc.04":
                case "calculator.comparator":
                case "calculator.comp":
                case "calc.comparator":
                case "calc.comp":
                    Commands.Comparator();
                    break;
                case "calculator.5":
                case "calc.5":
                case "calculator.05":
                case "calc.05":
                case "calculator.counter":
                case "calc.counter":
                    Commands.Counter();
                    break;
                case "calculator.6":
                case "calc.6":
                case "calculator.06":
                case "calc.06":
                case "calculator.division":
                case "calc.division":
                    Commands.Division();
                    break;
                case "calculator.7":
                case "calc.7":
                case "calculator.07":
                case "calc.07":
                case "calculator.odd":
                case "calc.odd":
                case "calculator.even":
                case "calc.even":
                    Commands.Odd();
                    break;
                case "calculator.8":
                case "calc.8":
                case "calculator.08":
                case "calc.08":
                case "calculator.math":
                case "calc.math":
                    Commands.Math_Command();
                    break;
                case "calculator.9":
                case "calc.9":
                case "calculator.09":
                case "calc.09":
                case "calculator.mathpower":
                case "calculator.mpower":
                case "calculator.math power":
                case "calculator.m power":
                case "calculator.math_power":
                case "calculator.m_power":
                case "calc.mathpower":
                case "calc.mpower":
                case "calc.math power":
                case "calc.m power":
                case "calc.math_power":
                case "calc.m_power":
                    Commands.Math_Power();
                    break;
                case "calculator.10":
                case "calc.10":
                case "calculator.multiplication":
                case "calc.multiplication":
                    Commands.Multiplication();
                    break;
                case "calculator.11":
                case "calc.11":
                case "calculator.percen":
                case "calc.percen":
                    Commands.Percen();
                    break;
                case "calculator.12":
                case "calc.12":
                case "calculator.randomnumber":
                case "calculator.random number":
                case "calculator.random_number":
                case "calc.randomnumber":
                case "calc.random number":
                case "calc.random_number":
                    Commands.Random_Number();
                    break;
                case "calculator.13":
                case "calc.13":
                case "calculator.geometry":
                case "calc.geometry":
                    Commands.Geometry();
                    break;
                case "calculator.14":
                case "calc.14":
                case "calculator.age calc":
                case "calculator.agecalc":
                case "calculator.age_calc":
                case "calculator.age calculator":
                case "calculator.agecalculator":
                case "calculator.age_calculator":
                case "calc.age calc":
                case "calc.agecalc":
                case "calc.age_calc":
                case "calc.age calculator":
                case "calc.agecalculator":
                case "calc.age_calculator":
                    Commands.Age_Calc();
                    break;
                case "calculator.15":
                case "calc.15":
                case "calculator.sqrt":
                case "calc.sqrt":
                    Commands.Sqrt();
                    break;
                case "calculator.16":
                case "calc.16":
                case "calculator.round":
                case "calc.round":
                    Commands.Round();
                    break;

                case "time.":
                case "echo.":
                case "date.":
                case "color.":
                case "file.":
                case "persiandate.":
                case "persian date.":
                case "persian_date.":
                case "geometry.":
                case "history.":
                case "version.":
                case "ver.":
                case "info.":
                case "whoami.":
                case "age calc.":
                case "agecalc.":
                case "age_calc.":
                case "age calculator.":
                case "agecalculator.":
                case "age_calculator.":
                case "math.":
                case "letter.":
                case "rps.":
                case "rockpaperscissors.":
                case "rock paper scissors.":
                case "rock_paper_scissors.":
                case "rockpaper scissors.":
                case "rockpaper_scissors.":
                case "rock paperscissors.":
                case "rock_paperscissors.":
                case "notepad.":
                case "note pad.":
                case "note_pad.":
                case "music.":
                case "game.":
                case "calc.":
                case "calculator.":
                    Errors.error_option();
                    break;
                case "help.":
                    Errors.error_ForHelp();
                    break;
                //////////////////////////////////////////////////////
                //invalid System
                default:
                    Commands.Invalid();
                    break;
                //invalid System  
                case "":
                    Shell.Break();
                    break;
                case "q":
                case "y":
                case "j":
                case "k":
                case "z":
                case "x":
                    Errors.did_Q_Y_J_K_Z_X();
                    break;
                case "u":
                    Errors.did_U();
                    break;
                case "w":
                    Errors.did_W();
                    break;
                case "n":
                    Errors.did_N();
                    break;
                case "a":
                    Errors.did_A();
                    break;
                case "e":
                    Errors.did_E();
                    break;
                case "r":
                    Errors.did_R();
                    break;
                case "t":
                    Errors.did_T();
                    break;
                case "i":
                    Errors.did_I();
                    break;
                case "o":
                    Errors.did_O();
                    break;
                case "p":
                    Errors.did_P();
                    break;
                case "d":
                    Errors.did_D();
                    break;
                case "f":
                    Errors.did_F();
                    break;
                case "g":
                    Errors.did_G();
                    break;
                case "h":
                    Errors.did_H();
                    break;
                case "l":
                    Errors.did_L();
                    break;
                case "c":
                    Errors.did_C();
                    break;
                case "v":
                    Errors.did_V();
                    break;
                case "b":
                    Errors.did_B();
                    break;
                case "m":
                    Errors.did_M();
                    break;
                case "ver":
                case "version":
                case "s //33":
                case "s//33":
                case "s // 33":
                case "s// 33":
                    Versions.Version();
                    break;
                case "time":
                case "s //31":
                case "s//31":
                case "s // 31":
                case "s// 31":
                    Commands.Time();
                    break;
                case "date":
                case "s //10":
                case "s//10":
                case "s // 10":
                case "s// 10":
                    Commands.Date();
                    break;
                case "help":
                case "#":
                    Helps.Helps.Help();
                    break;
                case "hi":
                case "hello":
                    Commands.Hello();
                    break;
                case "echo":
                case "s //13":
                case "s//13":
                case "s // 13":
                case "s// 13":
                    Commands.Echo();
                    break;
                case "math":
                case "s //20":
                case "s//20":
                case "s // 20":
                case "s// 20":
                    Commands.Math_Command();
                    break;
                case "odd":
                case "even":
                case "s //14":
                case "s//14":
                case "s // 14":
                case "s// 14":
                    Commands.Odd();
                    break;
                case "average":
                case "s //1":
                case "s//1":
                case "s // 1":
                case "s// 1":
                case "s //01":
                case "s//01":
                case "s // 01":
                case "s// 01":
                    Commands.Average();
                    break;
                case "comparator":
                case "comp":
                case "s //8":
                case "s//8":
                case "s // 8":
                case "s// 8":
                case "s //08":
                case "s//08":
                case "s // 08":
                case "s// 08":
                    Commands.Comparator();
                    break;
                case "banner":
                case "s //2":
                case "s//2":
                case "s // 2":
                case "s// 2":
                case "s //02":
                case "s//02":
                case "s // 02":
                case "s// 02":
                    Commands.Banner();
                    break;
                case "letter":
                case "s //18":
                case "s//18":
                case "s // 18":
                case "s// 18":
                    Commands.Letter();
                    break;
                case "pause":
                    Commands.Pause();
                    break;
                case "break":
                case "00":
                    Shell.Break();
                    break;
                case "cls":
                case "clear":
                    Homes.Clear();
                    break;
                case "coin":
                case "s //7":
                case "s//7":
                case "s // 7":
                case "s// 7":
                case "s //07":
                case "s//07":
                case "s // 07":
                case "s// 07":
                    Commands.Coin();
                    break;
                case "bmi":
                case "s //4":
                case "s//4":
                case "s // 4":
                case "s// 4":
                case "s //04":
                case "s//04":
                case "s // 04":
                case "s// 04":
                    Commands.Bmi();
                    break;
                case "dice":
                case "s //11":
                case "s//11":
                case "s // 11":
                case "s// 11":
                    Commands.Dice();
                    break;
                case "info":
                case "s //17":
                case "s//17":
                case "s // 17":
                case "s// 17":
                    Commands.Info();
                    break;
                case "prompt":
                case "s //25":
                case "s//25":
                case "s // 25":
                case "s// 25":
                    Commands.Prompt();
                    break;
                case "s":
                case "shortcut":
                case "short cut":
                case "short_cut":
                    ShortCut.ShortCut.Shortcut();
                    break;
                case "mathpower":
                case "mpower":
                case "math power":
                case "m power":
                case "math_power":
                case "m_power":
                case "s //21":
                case "s//21":
                case "s // 21":
                case "s// 21":
                    Commands.Math_Power();
                    break;
                case "big to small":
                case "bigtosmall":
                case "small to big":
                case "smalltobig":
                case "big_to_small":
                case "small_to_big":
                case "smallto big":
                case "smallto_big":
                case "small tobig":
                case "small_tobig":
                case "bigto small":
                case "bigto_small":
                case "big tosmall":
                case "big_tosmall":
                case "s //3":
                case "s//3":
                case "s // 3":
                case "s// 3":
                case "s //03":
                case "s//03":
                case "s // 03":
                case "s// 03":
                    Commands.Big_To_Small();
                    break;
                case "character":
                case "char":
                case "s //6":
                case "s//6":
                case "s // 6":
                case "s// 6":
                case "s //06":
                case "s//06":
                case "s // 06":
                case "s// 06":
                    Commands.Character();
                    break;
                case "counter":
                case "s //9":
                case "s//9":
                case "s // 9":
                case "s// 9":
                case "s //09":
                case "s//09":
                case "s // 09":
                case "s// 09":
                    Commands.Counter();
                    break;
                case "randomgame":
                case "random game":
                case "random_game":
                case "s //26":
                case "s//26":
                case "s // 26":
                case "s// 26":
                    Commands.Random_Game();
                    break;
                case "timer":
                case "s //32":
                case "s//32":
                case "s // 32":
                case "s// 32":
                    Commands.Timer();
                    break;
                case "division":
                case "s //12":
                case "s//12":
                case "s // 12":
                case "s// 12":
                    Commands.Division();
                    break;
                case "multiplication":
                case "s //22":
                case "s//22":
                case "s // 22":
                case "s// 22":
                    Commands.Multiplication();
                    break;
                case "percen":
                case "s //23":
                case "s//23":
                case "s // 23":
                case "s// 23":
                    Commands.Percen();
                    break;
                case "familyname":
                case "family name":
                case "family_name":
                case "s //15":
                case "s//15":
                case "s // 15":
                case "s// 15":
                    Commands.FamilyName();
                    break;
                case "game":
                case "s //16":
                case "s//16":
                case "s // 16":
                case "s// 16":
                    Commands.Game();
                    break;
                case "rps":
                case "rockpaperscissors":
                case "rock paper scissors":
                case "rock_paper_scissors":
                case "rockpaper scissors":
                case "rockpaper_scissors":
                case "rock paperscissors":
                case "rock_paperscissors":
                case "s //29":
                case "s//29":
                case "s // 29":
                case "s// 29":
                    Commands.Rps();
                    break;
                case "spin":
                case "s //30":
                case "s//30":
                case "s // 30":
                case "s// 30":
                    Commands.Spin();
                    break;
                case "home":
                    Homes.Home();
                    break;
                case "clearall":
                case "clear all":
                case "clear_all":
                    Commands.ClearAll();
                    break;
                case "print":
                case "s //24":
                case "s//24":
                case "s // 24":
                case "s// 24":
                    Commands.Print();
                    break;
                case "calculator":
                case "calc":
                case "s //5":
                case "s//5":
                case "s // 5":
                case "s// 5":
                case "s //05":
                case "s//05":
                case "s // 05":
                case "s// 05":
                    Commands.Calculator();
                    break;
                case "randomnumber":
                case "random number":
                case "random_number":
                case "s //28":
                case "s//28":
                case "s // 28":
                case "s// 28":
                    Commands.Random_Number();
                    break;
                case "randomletter":
                case "random letter":
                case "random_letter":
                case "s //27":
                case "s//27":
                case "s // 27":
                case "s// 27":
                    Commands.Random_Letter();
                    break;
                case "luckydraw":
                case "lucky draw":
                case "lucky_draw":
                case "s //19":
                case "s//19":
                case "s // 19":
                case "s// 19":
                    Commands.LuckyDraw();
                    break;
                case "exit":
                    Environment.Exit(0);
                    break;
                case "space":
                    Commands.Space();
                    break;
                case "color":
                case "s //34":
                case "s//34":
                case "s // 34":
                case "s// 34":
                    Commands.Color();
                    break;
                case "password":
                case "s //35":
                case "s//35":
                case "s // 35":
                case "s// 35":
                    Commands.Password();
                    break;
                case "geometry":
                case "s //36":
                case "s//36":
                case "s // 36":
                case "s// 36":
                    Commands.Geometry();
                    break;
                case "age calc":
                case "agecalc":
                case "age_calc":
                case "age calculator":
                case "agecalculator":
                case "age_calculator":
                case "s //37":
                case "s//37":
                case "s // 37":
                case "s// 37":
                    Commands.Age_Calc();
                    break;
                case "versionnote":
                case "version note":
                case "version_note":
                case "s //38":
                case "s//38":
                case "s // 38":
                case "s// 38":
                    Versions.Version_Note();
                    break;
                case "persiandate":
                case "persian date":
                case "persian_date":
                case "s //39":
                case "s//39":
                case "s // 39":
                case "s// 39":
                    Commands.Persian_Date();
                    break;
                case "spell":
                case "s //40":
                case "s//40":
                case "s // 40":
                case "s// 40":
                    Commands.Spell();
                    break;
                case "history":
                    History.HistoryCode();
                    break;
                case "notepad":
                case "note pad":
                case "note_pad":
                case "s //41":
                case "s//41":
                case "s // 41":
                case "s// 41":
                    Commands.NotePad();
                    break;
                case "clearhistory":
                case "clear history":
                case "clear_history":
                    History.ClearHistory();
                    break;
                case "reboot":
                    Commands.Reboot();
                    break;
                case "file":
                case "s //42":
                case "s//42":
                case "s // 42":
                case "s// 42":
                    Commands.File_Manager();
                    break;
                case "whoami":
                    Commands.Whoami();
                    break;
                case "uname":
                    Commands.UName();
                    break;
                case "sqrt":
                case "s //43":
                case "s//43":
                case "s // 43":
                case "s// 43":
                    Commands.Sqrt();
                    break;
                case "round":
                case "s //44":
                case "s//44":
                case "s // 44":
                case "s// 44":
                    Commands.Round();
                    break;
                case "pwd":
                    Commands.Pwd();
                    break;
                case "war":
                case "s //45":
                case "s//45":
                case "s // 45":
                case "s// 45":
                    Commands.War();
                    break;
                case "tag":
                    Commands.Tag();
                    break;
                case "music":
                case "s //46":
                case "s//46":
                case "s // 46":
                case "s// 46":
                    Commands.Music();
                    break;
                case "paint":
                case "s //47":
                case "s//47":
                case "s // 47":
                case "s// 47":
                    Commands.Paint();
                    break;
                case "sleep":
                case "s //48":
                case "s//48":
                case "s // 48":
                case "s// 48":
                    Commands.Sleep();
                    break;
                case "web":
                case "s //49":
                case "s//49":
                case "s // 49":
                case "s// 49":
                    Commands.Web();
                    break;
                case "cboot":
                    CludeCoreOS.Kernel.CBoot_Page2();
                    break;











            }
        }
    }
}

