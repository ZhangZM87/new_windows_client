public class DnsIp
{
    public Dns_Servers[] dns_servers { get; set; }
}

public class Dns_Servers
{
    public string name { get; set; }
    public string[] servers { get; set; }
}