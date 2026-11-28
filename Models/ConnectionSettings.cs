 

namespace IKAMark.Utils.Aggregations.Models;


public class ConnectionSettings
{

    public string HonestSignHost { get; set; } = "localhost";
    public int HonestSignPort { get; set; } = 443;
    public bool HonestSignUseHttps { get; set; } = true;

    public string DatabaseHost { get; set; } = "localhost";
    public int DatabasePort { get; set; } = 5432;
    public string DatabaseName { get; set; } = "IKAMark";
}
