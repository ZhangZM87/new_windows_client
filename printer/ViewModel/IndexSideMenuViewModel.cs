using CustomControlLibrary.ViewModel;
using System.Windows.Media;

namespace Printer.ViewModel;

public class IndexSideMenuViewModel : SelectableViewModel
{

    public Geometry IconImage { get; set; }
    public string Key { get; set; }
    public string Title { get; set; }
    /// <summary>
    /// 提示信息
    /// </summary>
    public string Promp { get; set; }

    private bool _showBadge;
    public bool ShowBadge { get => _showBadge; set => SetProperty(ref _showBadge, value, nameof(ShowBadge)); }
}