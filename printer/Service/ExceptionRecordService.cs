using NamedPipe;
using NamedPipe.Messages;
using Printer.Config;
using Printer.Dto;
using Printer.Models.Vo;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
namespace Printer.Service;

public class ExceptionRecordService(IFreeSql dbContext) : BaseServiceAsync<ExceptionRecord, int>(dbContext), IMessageHandler<PrinterStatusMessage>
{

    public static ConcurrentDictionary<string, PrinterStatusMessage> LastPrinters = new();

    public async Task<ExceptionRecordViewModelVo> PageList(ExceptionRecordSearchDto search)
    {
        // 查询记录
        var data = await DbContext.Select<ExceptionRecord>()
            .WhereIf(!string.IsNullOrEmpty(search.Description), x => x.Description.Contains(search.Description))
            .Where(x =>
                (!search.StartTime.HasValue || x.CreateTime >= search.StartTime) &&
                (!search.EndTime.HasValue || x.CreateTime <= search.EndTime))
            .OrderByDescending(x => x.CreateTime)
            .Page(search.PageNumber, search.PageSize)
            .ToListAsync<ExceptionRecordVo>();

        // 获取总记录数
        var totalRecords = await DbContext.Select<ExceptionRecord>()
            .Where(x => !x.Deleted)
            .Where(x =>
                (!search.StartTime.HasValue || x.CreateTime >= search.StartTime) &&
                (!search.EndTime.HasValue || x.CreateTime <= search.EndTime))
            .WhereIf(!string.IsNullOrEmpty(search.Description), x => x.Description.Contains(search.Description))
            .CountAsync();
        // 计算总页数
        var totalPages = (int)Math.Ceiling((double)totalRecords / search.PageSize);

        // 返回结果
        return new ExceptionRecordViewModelVo
        {
            TotalPages = totalPages,
            TotalRecords = totalRecords,
            Data = data
        };
    }

    public async Task<int> Create(ExceptionRecord exceptionRecord)
    {
        return await this.DbContext.Insert(exceptionRecord).ExecuteAffrowsAsync();
    }


    public void Handle(PrinterStatusMessage message)
    {
        if (string.IsNullOrEmpty(message.DeviceName))
        {
            return;
        }
        Task.Run(async () =>
        {

            // 判断和上一次状态是否有变化
            if (LastPrinters.TryGetValue(message.DeviceName, out var p))
            {
                if (!message.Equals(p))
                {
                    if (AutoMapperConfig.Mapper != null)
                        AutoMapperConfig.Mapper.Map<PrinterStatusMessage, PrinterStatusMessage>(message, p);
                    var generatePrinterStatus = PrinterStatusHelper.GeneratePrinterStatus(message);
                    await this.Create(new ExceptionRecord() { Description = generatePrinterStatus });
                }
            }
            else
            {
                var newPrinter = new PrinterStatusMessage();
                if (AutoMapperConfig.Mapper != null)
                    AutoMapperConfig.Mapper.Map<PrinterStatusMessage, PrinterStatusMessage>(message, newPrinter);
                LastPrinters.TryAdd(message.DeviceName, newPrinter);
                var generatePrinterStatus = PrinterStatusHelper.GeneratePrinterStatus(message);
                await this.Create(new ExceptionRecord() { Description = generatePrinterStatus });
            }

        });

    }
}