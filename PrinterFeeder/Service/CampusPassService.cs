using CustomControlLibrary.Model.Vo;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models;
using PrinterCommon.Models.RequestModel;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterFeeder.Library;
using PrinterUtility.Http;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PrinterFeeder.Service;

internal class CampusPassService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CampusPassService));

    private async Task<CategoryArr[]> GetCategory()
    {
        var deviceId = Properties.Settings.Default.DeviceId;
        var url = $"/{Properties.Settings.Default.API_Route}/windows/getCategory";
        var result = await CurlClient.PostAsync<ResultVo<CategoryArr[]>>(url, new { device_id = deviceId });
        return result is { success: true, code: 200 } ? result.data : null;
    }

    /// <summary>
    /// 获取菜单目录
    /// </summary>
    /// <returns></returns>
    public async Task<List<CampusPassVo>> Category()
    {
        var campusPass = await GetCategory();

        if (campusPass is null)
        {
            return [];
        }

        var result = new List<CampusPassVo>();
        var campusPassCategoryOneArr = campusPass;
        Array.Sort(campusPassCategoryOneArr, (a, b) => b.Weight.CompareTo(a.Weight));

        foreach (var categoryOneArr in campusPassCategoryOneArr)
        {
            var campusPassCategoryTwoArr = categoryOneArr.Children;
            Array.Sort(campusPassCategoryTwoArr, (a, b) => b.Weight.CompareTo(a.Weight));
            var passVo = new CampusPassVo
            {
                Id = categoryOneArr.Id,
                Name = categoryOneArr.Name,
                CampusPassType = 1
            };
            foreach (var categoryTwoArr in campusPassCategoryTwoArr)
            {
                var passTowVo = new CampusPassVo
                {
                    Id = categoryTwoArr.Id,
                    Name = categoryTwoArr.Name,
                    CampusPassType = 2,
                    ParentId = categoryOneArr.Id,
                };
                passVo.DataList.Add(passTowVo);
            }

            result.Add(passVo);
        }

        return result;
    }


    public async Task GetItems(CampusPassVo campusPass)
    {

        var categoryOneId = string.Empty;
        var categoryTwoId = string.Empty;
        switch (campusPass.CampusPassType)
        {
            case 1:
                {
                    categoryOneId = campusPass.Id;
                    break;
                }
            case 2:
                {
                    categoryTwoId = campusPass.Id;
                    categoryOneId = campusPass.ParentId;
                    break;
                }
        }


        var coverEntries = await GetDocument(categoryOneId, categoryTwoId);
        coverEntries.Sort((a, b) => b.Weight.CompareTo(a.Weight));

        var coverEntryViewModels = coverEntries.Select(coverEntry => new CoverEntryViewModel
        {
            Id = coverEntry.Id,
            Title = coverEntry.Name,
            FileUrl = coverEntry.Path,
            CoverPath = coverEntry.CoverPath
        });
        campusPass.Items.AddRange(coverEntryViewModels);
    }


    private async Task<List<CoverEntry>> GetDocument(string categoryOneId, string categoryTwoId)
    {
        var deviceId = Properties.Settings.Default.DeviceId;
        var url = $"/{Properties.Settings.Default.API_Route}/windows/getDocument";
        var result = await CurlClient.PostAsync<ResultVo<CoverEntryItems>>(url, new { device_id = deviceId, category_one = categoryOneId, category_two = categoryTwoId });
        return result is { success: true, code: 200 } ? result.data.Items : [];
    }

    public async Task<bool> InitPrint(CoverEntryViewModel coverEntryViewModel)
    {
        GlobalFilePages.FilePages.Clear();
        var fileUrl = coverEntryViewModel.FileUrl;
        var fileDir = DrawingImage.GetFileDir();
        var downLoader = new DownloaderManager();
        downLoader.DownloadErrorEvent += Aria2DownLoader_DownloadErrorEvent;
        var aria2DownloadFileByDirAsync = await downLoader.DownloadFileByDirAsync(fileUrl, fileDir);
        if (!aria2DownloadFileByDirAsync.Item1)
        {
            return false;
        }

        var fileName = aria2DownloadFileByDirAsync.Item2;
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadFile";
        var deviceId = Properties.Settings.Default.DeviceId;
        var postData = new Dictionary<string, string>
        {
            { "device_id", deviceId }
        };
        var result = await CurlClient.UploadFileAsync<ResultVo<FilePage>>(url, fileName, postData);
        if (result?.code != 200) return false;
        var filePage = result.data;
        filePage.Icon = FileIconUtil.GetIcon(fileName);
        filePage.Ext = Path.GetExtension(fileName);
        filePage.OldPath = fileName;
        GlobalFilePages.FilePages.Add(filePage);
        return true;

    }

    private void Aria2DownLoader_DownloadErrorEvent(string obj)
    {
        Growl.Warning($"文件下载失败 : {Aria2DownLoader.ErrorCodeToMessage(obj)}");
    }
}