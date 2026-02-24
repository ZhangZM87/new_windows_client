using CustomControlLibrary.Grids;
using CustomControlLibrary.Library;
using CustomControlLibrary.Properties;
using CustomControlLibrary.Template;
using PrinterFeeder.Constant;

namespace PrinterFeeder.Library;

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
                    item.Title = Lang.ClaimCode;
                    item.Describe = Lang.ClaimCodeDesc;
                    item.Logo = ResourceLocation.PickupLogo;
                    item.MaxBg = ResourceLocation.PickupBackGround;
                    item.Foreground = Brushs.PickupBrush;
                    break;
                }
            case "Copy":
                {
                    item.Title = Lang.DocumentCopy;
                    item.Describe = Lang.PaperDocumentsScannerCopy;
                    item.Logo = ResourceLocation.CopyLogo;
                    item.MaxBg = ResourceLocation.CopyBackGround;
                    item.Foreground = Brushs.CopyBrush;
                    break;
                }
            case "Scan":
                {
                    item.Title = Lang.PhotoCopy;
                    item.Describe = Lang.IDCopy;
                    item.Logo = ResourceLocation.ScanLogo;
                    item.MaxBg = ResourceLocation.ScanBackGround;
                    item.Foreground = Brushs.ScanBrush;
                    break;
                }
            case "Udisk":
                {
                    item.Title = Lang.USBPrint;
                    item.Describe = Lang.USBPrintDesc;
                    item.Logo = ResourceLocation.UdiskLogo;
                    item.MaxBg = ResourceLocation.UdiskBackGround;

                    item.Foreground = Brushs.UdiskBrush;
                    break;
                }
            case "ID":
                {
                    item.Title = Lang.IDCopy;
                    item.Describe = Lang.QuickCopy;
                    item.Logo = ResourceLocation.IDLogo;
                    item.MaxBg = ResourceLocation.IDBackGround;
                    item.Foreground = Brushs.IDBrush;
                    break;
                }
            case "School":
                {
                    item.Title = Lang.CampusPass;
                    item.Describe = Lang.CampusPassDesc;
                    item.Logo = ResourceLocation.SchoolLogo;
                    item.MaxBg = ResourceLocation.SchoolBackGround;
                    item.Foreground = Brushs.CampusBrush;
                    break;
                }
            case "Shoot":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.Shoot));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.Shoot));
                    item.Logo = ResourceLocation.ShootLogo;
                    item.MaxBg = ResourceLocation.ShootBackGround;
                    item.Foreground = Brushs.CopyBrush;
                    break;
                }
            default:
                break;
        }
        item.Margin = 15;
        return item;
    }
}