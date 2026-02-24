namespace PrinterFeeder.Library;

public static class Classify
{
    // 静态属性
    public static string Key { get; set; }
    public static string Id { get; set; }

    // 修改属性的方法
    public static void SetProperty(string newKey, string newId)
    {
        Key = newKey;
        Id = newId;
    }

    // 更新属性的方法
    public static void UpdateProperty(string updatedKey, string updatedId)
    {
        // 先修改属性
        SetProperty(updatedKey, updatedId);

        // 执行其他更新属性的操作（如果有的话）
        // ...
    }
}

public static class PayAfterData
{
    public static string Id { get; set; }
    public static string Image { get; set; }
    public static double Amount { get; set; }
    public static object order { get; set; }

    public new static string ToString()
    {
        return $"Id == {Id},Image == {Image}, Amount == {Amount} order == {order}";
    }
}