namespace PrinterService.Helper
{
    internal class Aria2Helper
    {
        public static string ErrCodeToMessage(string errorCode)
        {
            return errorCode switch
            {
                "1" => LangHelper.GetLocalizedString("Aria2Err1"),
                "2" => LangHelper.GetLocalizedString("Aria2Err2"),
                "3" => LangHelper.GetLocalizedString("Aria2Err3"),
                "4" => LangHelper.GetLocalizedString("Aria2Err4"),
                "5" => LangHelper.GetLocalizedString("Aria2Err5"),
                "6" => LangHelper.GetLocalizedString("Aria2Err6"),
                "7" => LangHelper.GetLocalizedString("Aria2Err7"),
                "8" => LangHelper.GetLocalizedString("Aria2Err8"),
                "9" => LangHelper.GetLocalizedString("Aria2Err9"),
                "10" => LangHelper.GetLocalizedString("Aria2Err10"),
                "11" => LangHelper.GetLocalizedString("Aria2Err11"),
                "12" => LangHelper.GetLocalizedString("Aria2Err12"),
                "13" => LangHelper.GetLocalizedString("Aria2Err13"),
                "14" => LangHelper.GetLocalizedString("Aria2Err14"),
                "15" => LangHelper.GetLocalizedString("Aria2Err15"),
                "16" => LangHelper.GetLocalizedString("Aria2Err16"),
                "17" => LangHelper.GetLocalizedString("Aria2Err17"),
                "18" => LangHelper.GetLocalizedString("Aria2Err18"),
                "19" => LangHelper.GetLocalizedString("Aria2Err19"),
                "20" => LangHelper.GetLocalizedString("Aria2Err20"),
                "21" => LangHelper.GetLocalizedString("Aria2Err21"),
                "22" => LangHelper.GetLocalizedString("Aria2Err22"),
                "23" => LangHelper.GetLocalizedString("Aria2Err23"),
                "24" => LangHelper.GetLocalizedString("Aria2Err24"),
                "25" => LangHelper.GetLocalizedString("Aria2Err25"),
                "26" => LangHelper.GetLocalizedString("Aria2Err26"),
                "27" => LangHelper.GetLocalizedString("Aria2Err27"),
                "28" => LangHelper.GetLocalizedString("Aria2Err28"),
                "29" => LangHelper.GetLocalizedString("Aria2Err29"),
                "30" => LangHelper.GetLocalizedString("Aria2Err30"),
                //"31" => LangHelper.GetLocalizedString("Aria2Err31"),
                "32" => LangHelper.GetLocalizedString("Aria2Err32"),
                _ => LangHelper.GetLocalizedString("Aria2ErrUnKnown",formatArgs: errorCode),
            };
        }
    }
}
