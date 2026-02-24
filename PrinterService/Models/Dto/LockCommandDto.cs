using Newtonsoft.Json;

namespace PrinterService.Models.Dto;

internal class LockCommandDto
{
    ///// <summary>
    /////  板地址
    ///// </summary>
    //public byte BoardAddress { get; set; }

    /// <summary>
    /// 锁地址
    /// </summary>
    [JsonProperty("lock_address")]
    public byte LockAddress { get; set; }

    /// <summary>
    /// 1 开锁，0 全开锁
    /// </summary>
    [JsonProperty("command_type")]
    public int CommandType { get; set; }


    [JsonProperty("command")]
    public byte[] Command { get; set; }

}


internal class LockReportDto
{
    [JsonProperty("sn")]
    public string Sn { get; set; }

    /// <summary>
    /// 锁地址
    /// </summary>
    [JsonProperty("lock_address")]
    public int LockAddress { get; set; }

    /// <summary>
    /// 是否开锁
    /// </summary>
    [JsonProperty("un_lock")]
    public bool UnLock { get; set; } = true;

    /// <summary>
    /// 是否异常
    /// </summary>
    [JsonProperty("has_error")]
    public bool HasError { get; set; }

    /// <summary>
    /// 异常信息
    /// </summary>
    [JsonProperty("error_message")]
    public string ErrorMessage { get; set; }
}

internal class LockQueryDto
{
    ///// <summary>
    /////  板地址
    ///// </summary>
    //public byte BoardAddress { get; set; }

    /// <summary>
    /// 锁地址
    /// </summary>
    [JsonProperty("lock_address")]
    public int LockAddress { get; set; }

    /// <summary>
    /// 查询全部锁
    /// </summary>
    [JsonProperty("all_locks")]
    public bool AllLocks { get; set; }
}
