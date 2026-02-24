using CustomControlLibrary.ViewModel;
using System.Collections.Generic;

namespace CustomControlLibrary.Model.Vo;

public class CampusPassVo : ViewModelBase
{

    public string Id { get; set; }
    public string Name { get; set; }

    private bool _isSelected;

    /// <summary>
    /// 菜单级别 1 = 1级，2 = 2级
    /// </summary>
    public int CampusPassType { get; set; }


    public string ParentId { get; set; }

    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value, nameof(_isSelected)); }


    public List<CampusPassVo> DataList { get; set; } = new();


    public List<CoverEntryViewModel> Items { get; set; } = new();
}