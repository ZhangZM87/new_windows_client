namespace PrinterUtility.Mib;

internal class PrinterStatus(string description, string oid)
{
    public string StatusDescription { get; set; } = description;
    public string Oid { get; set; } = oid;
}