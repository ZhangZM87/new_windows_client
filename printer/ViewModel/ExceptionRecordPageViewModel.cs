using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using Printer.Dto;
using Printer.Models.Vo;
using Printer.Service;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Printer.ViewModel;

public class ExceptionRecordPageViewModel : ViewModelBase
{
    private readonly ExceptionRecordService _exceptionRecord;
    public ObservableCollection<ExceptionRecordVo> ExceptionRecords { get; private set; } =
        new ObservableCollection<ExceptionRecordVo>();
    public ICommand SearchCommand { get; }

    private long _totalCount;

    public long TotalCount
    {
        get => _totalCount;
        set => SetProperty(ref _totalCount, value, nameof(TotalCount));
    }

    private int _pageNumber;
    private const int PAGE_SIZE = 5;
    private string _description;
    private long _maxPageCount;
    public int PageNumber
    {
        get => _pageNumber;
        set => SetProperty(ref _pageNumber, value, nameof(PageNumber));
    }

    public long MaxPageCount
    {
        get => _maxPageCount;
        set => SetProperty(ref _maxPageCount, value, nameof(MaxPageCount));
    }
    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value, nameof(Description));
    }

    private DateTime? _starTime;
    private DateTime? _endTime;
    public DateTime? StarTime { get => _starTime; set => SetProperty(ref _starTime, value, nameof(StarTime)); }
    public DateTime? EndTime { get => _endTime; set => SetProperty(ref _endTime, value, nameof(EndTime)); }

    public ExceptionRecordPageViewModel(ExceptionRecordService exceptionRecord)
    {
        _exceptionRecord = exceptionRecord;
        SearchCommand = new AsyncRelayCommand(Search);
        PageNumber = 1;
    }

    private async Task Search()
    {
        var result = await _exceptionRecord.PageList(
            new ExceptionRecordSearchDto()
            {
                PageNumber = _pageNumber,
                PageSize = PAGE_SIZE,
                Description = _description,
                StartTime = _starTime,
                EndTime = _endTime
            }
        );

        TotalCount = result.TotalRecords;
        MaxPageCount = result.TotalPages;
        ExceptionRecords.Clear();
        foreach (var exceptionRecordVo in result.Data)
        {
            ExceptionRecords.Add(exceptionRecordVo);
        }
    }
}
