using System;
using System.IO;
using System.Security.Cryptography;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterFeeder.Properties;
using Qiniu.IO;
using Qiniu.IO.Model;
using Qiniu.Util;

namespace PrinterFeeder.Library;

internal class QiniuJob : IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(QiniuJob));

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public static string UploadLocalFile(string localFile)
    {
        var ext = Path.GetExtension(localFile);
        var saveKey = CalculateMD5(localFile) + ext;
        try
        {
            var token = GetToken();
            var um = new UploadManager();
            var res = um.UploadFile(localFile, saveKey, token);
            if (res.Code == 200)
            {
                um = null;
                return saveKey;
            }

            um = null;
            log.Info("UploadFile：" + JsonConvert.SerializeObject(res));
        }
        catch (Exception ex)
        {
            log.Error("UploadFile", ex);
            Growl.Warning("上传文件失败");
        }

        return null;
    }

    private static string CalculateMD5(string filePath)
    {
        using (var md5 = MD5.Create())
        {
            using (var stream = File.OpenRead(filePath))
            {
                var hashBytes = md5.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }

    private static string GetToken()
    {
        try
        {
            // 生成(上传)凭证时需要使用此Mac
            // 这个示例单独使用了一个Settings类，其中包含AccessKey和SecretKey
            // 实际应用中，请自行设置您的AccessKey和SecretKey
            var AccessKey = Settings.Default.AccessKey;
            var SecretKey = Settings.Default.SecretKey;
            var bucket = "36jing";

            Qiniu.Common.Config.AutoZone(AccessKey, bucket, true);

            var mac = new Mac(AccessKey, SecretKey);
            // 上传策略，参见 
            // https://developer.qiniu.com/kodo/manual/put-policy
            var putPolicy = new PutPolicy();
            // 如果需要设置为"覆盖"上传(如果云端已有同名文件则覆盖)，请使用 SCOPE = "BUCKET:KEY"
            // putPolicy.Scope = bucket + ":" + saveKey;
            putPolicy.Scope = bucket;
            // 上传策略有效期(对应于生成的凭证的有效期)          
            putPolicy.SetExpires(300);
            // 上传到云端多少天后自动删除该文件，如果不设置（即保持默认默认）则不删除
            putPolicy.DeleteAfterDays = 1;
            var jstr = putPolicy.ToJsonString();
            return Auth.CreateUploadToken(mac, jstr);
        }
        catch (Exception ex)
        {
            log.Error("GetToken", ex);
        }

        return null;
    }

    ~QiniuJob()
    {
        GC.SuppressFinalize(this);
    }
}

public class TokenDto
{
    public string token { get; set; }
}

public class QiniuConfig
{
    public string AccessKey { get; set; }
    public string SecretKey { get; set; }
    public string bucket { get; set; }
}