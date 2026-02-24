using CustomControlLibrary.Grids;
using CustomControlLibrary.Template;
using Printer.Constant;
using Printer.Library;
using Printer.Properties;

namespace Printer.Tools;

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
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.ClaimCode));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.ClaimCodeDesc));
                    item.Logo = ResourceLocation.PickupLogo;
                    item.MaxBg = ResourceLocation.PickupBackGround;
                    item.Foreground = Brushs.PickupBrush;
                    break;
                }
            case "Copy":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.DocumentCopy));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.PaperDocumentsScannerCopy));
                    item.Logo = ResourceLocation.CopyLogo;
                    item.MaxBg = ResourceLocation.CopyBackGround;
                    item.Foreground = Brushs.CopyBrush;
                    break;
                }
            case "Scan":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.PhotoCopy));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.IDCopy));
                    item.Logo = ResourceLocation.ScanLogo;
                    item.MaxBg = ResourceLocation.ScanBackGround;
                    item.Foreground = Brushs.ScanBrush;
                    break;
                }
            case "Udisk":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.USBPrint));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.USBPrintDesc));
                    item.Logo = ResourceLocation.UdiskLogo;
                    item.MaxBg = ResourceLocation.UdiskBackGround;
 
                    item.Foreground = Brushs.UdiskBrush;
                    break;
                }
            case "ID":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.IDCopy));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.QuickCopy));
                    item.Logo = ResourceLocation.IDLogo;
                    item.MaxBg = ResourceLocation.IDBackGround;
                    item.Foreground = Brushs.IDBrush;
                    break;
                }
            case "School":
                {
                    item.Title = LangHelper.GetLocalizedString(nameof(Lang.CampusPass));
                    item.Describe = LangHelper.GetLocalizedString(nameof(Lang.CampusPassDesc));
                    item.Logo = ResourceLocation.SchoolLogo;
                    item.MaxBg= ResourceLocation.SchoolBackGround;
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
        return item;
    }
}