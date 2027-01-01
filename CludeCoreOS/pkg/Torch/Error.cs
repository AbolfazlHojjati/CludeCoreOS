using System;

namespace Torch
{
    public class Error
    {        
        public enum Message
        {
            Syntax,
            FormatNotSupported,
            CommandExecutionBlocked,
            CallbackNotInitialized,
            FileNotFound,
            FolderNotFound,
            MethodNotFound,
            VariableNotFound,
            MethodAlreadyExist,
            CantCreateMethodInMethod,
            MethodSelfInvocation,
            EnterVariableForMethod,
            EnterVariableForLoop,
            MethodDontHaveEnd,
            LoopDontHaveEnd,
            NamingProblem,
            MethodNeedArgButNotEntered,
            ValueIsEmpty,
            NotEnoughArgEntered,
            MethodDontNeedArgButEntered,
            VariableAlreadyExist,
            VariableFormat,
            EnterNumberOrValidOperation,
            EnterNumber,
            NotSetVariableIsUsed,
            VariableIsEmpty,
            WSLMethodNeedArg,
            NumberLimit,
            ColorNotFound,
            FeatureNotAvailable,
            CantConvertNumToBool,
            CantConvertBoolToNum,
            FileAlreadyExist,
            FolderAlreadyExist,
            SomethingWrongInMethod,
            ThereIsFileWithSameName,
            ThereIsFolderWithSameName,
            AddressNotFound,
            FolderIsNotEmpty,
            EnterBool,
            NothingEntered,
            AppNotFound,
            ExecutionTerminatedInfLoop,
            EnterKey,
            CSCantRemoveFile,
            CSCantRemoveFolder,
            CSCantMoveFile,
            CSCantMoveFolder,
            FeatureNotAvailableInShell,
            EnterFilenameNotFoldername,
            VariableReservedBySystem,
            CantCreateMethodInLoop,
            LoopIsTerminateBecauseItertion,
            LoopIsTerminateToPreventInfinite,
            CantRemoveReadOnlyFile,
            FileIsSoBig,
            CantEditReadOnlyFile,
            MethodNameIsReserved,
            InvalidLink,
            NoBrowserFound,
            CantFreeLocalVariable,
            LibraryMustHaveMethodOnly,
            AssertionFailed,
            CantImportMainProjectAgain,
            LibraryAlreadyImported,
            ThisFeatureOnlySupportedOnWindows,
            DirectoryAccess,
            DebugNotAvailable
        }
        public static void Show(Message message)
        {
            string text = $"Error[{Core.Line}]: ";
            switch (message)
            {
                case Message.DirectoryAccess:
                    text += "Cant Access This Directory";
                    break;
                case Message.ThisFeatureOnlySupportedOnWindows:
                    text += "This Feature Only Supported On Windows";
                    break;
                case Message.LibraryAlreadyImported:
                    text += "Library Already Imported";
                    break;
                case Message.CantImportMainProjectAgain:
                    text += "Cant Import Main Project Again";
                    break;
                case Message.AssertionFailed:
                    text += "Assertion Failed";
                    break;
                case Message.LibraryMustHaveMethodOnly:
                    text += "Library Must Have Method Only";
                    break;
                case Message.CantFreeLocalVariable:
                    text += "Cant Free Local Variable";
                    break;
                case Message.CallbackNotInitialized:
                    text += "Required Torch Callback Is Not Initialized";
                    break;
                case Message.NoBrowserFound:
                    text += "No Browser Found In This System";
                    break;
                case Message.InvalidLink:
                    text += "Invalid Link";
                    break;
                case Message.MethodNameIsReserved:
                    text += "This Method Name Is Reserved By System Use";
                    break;
                case Message.FileIsSoBig:
                    text += "File Is So Big";
                    break;
                case Message.CantEditReadOnlyFile:
                    text += "Cant Edit This File Because Its ReadOnly";
                    break;
                case Message.CantRemoveReadOnlyFile:
                    text += "Cant Remove ReadOnly File";
                    break;
                case Message.LoopIsTerminateToPreventInfinite:
                    text += "Loop Process Is Terminated To Prevent Infinite Loop";
                    break;
                case Message.LoopIsTerminateBecauseItertion:
                    text += "Loop Process Is Terminated Because It Reached Max Itertions";
                    break;
                case Message.CSCantMoveFolder:
                    text += "System Folders Are Protected And Cannot Be Move";
                    break;
                case Message.CSCantRemoveFolder:
                    text += "System Folders Are Protected And Cannot Be Remove";
                    break;
                case Message.CSCantMoveFile:
                    text += "System Files Are Protected And Cannot Be Move";
                    break;
                case Message.CSCantRemoveFile:
                    text += "System Files Are Protected And Cannot Be Remove";
                    break;
                case Message.Syntax:
                    text += "Syntax Error";
                    break;
                case Message.FormatNotSupported:
                    text += "File Format Not Sopported";
                    break;
                case Message.CommandExecutionBlocked:
                    text += "Execution Of This Command Is Blocked";
                    break;
                case Message.FileNotFound:
                    text += "File Not Found";
                    break;
                case Message.FolderNotFound:
                    text += "Folder Not Found";
                    break;
                case Message.MethodNotFound:
                    text += "Method Not Found";
                    break;
                case Message.VariableNotFound:
                    text += "Variable Not Found";
                    break;
                case Message.MethodAlreadyExist:
                    text += "Method Already Exist";
                    break;
                case Message.CantCreateMethodInMethod:
                    text += "Cant Create Method In Method";
                    break;
                case Message.CantCreateMethodInLoop:
                    text += "Cant Create Method In Loop";
                    break;
                case Message.MethodSelfInvocation:
                    text += "Method Cant Call ItSelf";
                    break;
                case Message.EnterVariableForMethod:
                    text += "Enter Variable For Method";
                    break;
                case Message.EnterVariableForLoop:
                    text += "Enter Variable For Loop";
                    break;
                case Message.MethodDontHaveEnd:
                    text += "Method Does Not Ended";
                    break;
                case Message.LoopDontHaveEnd:
                    text += "Loop Does Not Ended";
                    break;
                case Message.NamingProblem:
                    text += "Naming Problem";
                    break;
                case Message.MethodNeedArgButNotEntered:
                    text += "Method Need Arg But Not Entered";
                    break;
                case Message.ValueIsEmpty:
                    text += "Value Is Empty";
                    break;
                case Message.NotEnoughArgEntered:
                    text += "Not Enough Arg Entered";
                    break;
                case Message.MethodDontNeedArgButEntered:
                    text += "Method Dont Need Arg But Entered";
                    break;
                case Message.VariableAlreadyExist:
                    text += "Variable Already Exist";
                    break;
                case Message.VariableFormat:
                    text += "Variable Format Is Not Correct";
                    break;
                case Message.EnterNumberOrValidOperation:
                    text += "Enter Number Or Valid Math Operation";
                    break;
                case Message.EnterNumber:
                    text += "Enter Number";
                    break;
                case Message.NotSetVariableIsUsed:
                    text += "Not Set Variable Is Used";
                    break;
                case Message.VariableIsEmpty:
                    text += "Variable Is Empty";
                    break;
                case Message.WSLMethodNeedArg:
                    text += "Method Need Arg But Arg Is Empty";
                    break;
                case Message.NumberLimit:
                    text += "Number Limit";
                    break;
                case Message.ColorNotFound:
                    text += "Color Not Found";
                    break;
                case Message.FeatureNotAvailable:
                    text += "Feature Is Not Available In This Version";
                    break;
                case Message.FeatureNotAvailableInShell:
                    text += "Feature Is Not Available In Shell";
                    break;
                case Message.CantConvertNumToBool:
                    text += "Cant Convert Num To Bool";
                    break;
                case Message.CantConvertBoolToNum:
                    text += "Cant Convert Bool To Num";
                    break;
                case Message.FileAlreadyExist:
                    text += "File Already Exists";
                    break;
                case Message.FolderAlreadyExist:
                    text += "Folder Already Exists";
                    break;
                case Message.SomethingWrongInMethod:
                    text += "Somethings Wrong In Method";
                    break;
                case Message.ThereIsFileWithSameName:
                    text += "There Is A File With Same Name";
                    break;
                case Message.ThereIsFolderWithSameName:
                    text += "There Is A Folder With Same Name";
                    break;
                case Message.AddressNotFound:
                    text += "Address Not Found";
                    break;
                case Message.FolderIsNotEmpty:
                    text += "Folder Is Not Empty";
                    break;
                case Message.EnterBool:
                    text += "Enter Bool";
                    break;
                case Message.NothingEntered:
                    text += "Nothing Entered";
                    break;
                case Message.AppNotFound:
                    text += "Application Not Found";
                    break;
                case Message.ExecutionTerminatedInfLoop:
                    text += "Execution Terminated To Prevent Infinite Loop";
                    break;
                case Message.EnterKey:
                    text += "Enter Character Key";
                    break;
                case Message.EnterFilenameNotFoldername:
                    text += "Enter Filename Not Foldername";
                    break;
                case Message.VariableReservedBySystem:
                    text += "This Variable Name Is Reserved For System Use";
                    break;
                    case Message.DebugNotAvailable:
                    text += "Debug Is Not Available";
                    break;
            }
            RedColor();
            Console.WriteLine(text + ".");
            Console.ResetColor();
            Core.OffSystem = true;
        }
        public static void NotSupportedError(string message)
        {
            RedColor();
            Console.WriteLine($"Error[{Core.Line}]: Not Supported Error Happend, More Info: " + message);
            Console.ResetColor();
            Core.OffSystem = true;
        }

        private static void RedColor()
        {
            switch (Core.color_bg_value)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
        }







    } 
}