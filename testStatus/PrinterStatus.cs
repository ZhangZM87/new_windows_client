namespace testStatus
{
    public class PrinterStatus
    {
        public PrinterStatus(string description, string oid)
        {
            StatusDescription = description;
            Oid = oid;
        }

        public string StatusDescription { get; set; }
        public string Oid { get; set; }
    }
}