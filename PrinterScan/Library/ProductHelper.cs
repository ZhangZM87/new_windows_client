using CustomControlLibrary.Grids;
using CustomControlLibrary.Library;
using CustomControlLibrary.Template;
using PrinterScan.Constant;

namespace PrinterScan.Library;

internal class ProductHelper
{
    public static Product InitCardLang(string code)
    {

        var item = new Product()
        {
            Code = code
        };
        switch (code)
        {
            case "Pickup":
                {
                    item.Title = LangHelper.GetLocalizedString("ClaimCode");
                    item.Describe = LangHelper.GetLocalizedString("ClaimCodeDesc");
                    item.Logo = ResourceLocation.PickupLogo;
                    item.MaxBg = ResourceLocation.PickupBackGround;
                    item.Foreground = Brushs.PickupBrush;
                    break;
                }
            case "Copy":
                {
                    item.Title = LangHelper.GetLocalizedString("DocumentCopy");
                    item.Describe = LangHelper.GetLocalizedString("PaperDocumentsScannerCopy");
                    item.Logo = ResourceLocation.CopyLogo;
                    item.MaxBg = ResourceLocation.CopyBackGround;
                    item.Foreground = Brushs.CopyBrush;
                    break;
                }
            case "Scan":
                {
                    item.Title = LangHelper.GetLocalizedString("PhotoCopy");
                    item.Describe = LangHelper.GetLocalizedString("IDCopy");
                    item.Logo = ResourceLocation.ScanLogo;
                    item.MaxBg = ResourceLocation.ScanBackGround;
                    item.Foreground = Brushs.ScanBrush;
                    break;
                }
            case "Udisk":
                {
                    item.Title = LangHelper.GetLocalizedString("USBPrint");
                    item.Describe = LangHelper.GetLocalizedString("USBPrintDesc");
                    item.Logo = ResourceLocation.UdiskLogo;
                    item.MaxBg = ResourceLocation.UdiskBackGround;

                    item.Foreground = Brushs.UdiskBrush;
                    break;
                }
            case "ID":
                {
                    item.Title = LangHelper.GetLocalizedString("IDCopy");
                    item.Describe = LangHelper.GetLocalizedString("QuickCopy");
                    item.Logo = ResourceLocation.IDLogo;
                    item.MaxBg = ResourceLocation.IDBackGround;
                    item.Foreground = Brushs.IDBrush;
                    break;
                }
            case "School":
                {
                    item.Title = LangHelper.GetLocalizedString("CampusPass");
                    item.Describe = LangHelper.GetLocalizedString("CampusPassDesc");
                    item.Logo = ResourceLocation.SchoolLogo;
                    item.MaxBg = ResourceLocation.SchoolBackGround;
                    item.Foreground = Brushs.CampusBrush;
                    break;
                }
            default:
                break;
        }
        item.Margin = 15;
        return item;
    }
}