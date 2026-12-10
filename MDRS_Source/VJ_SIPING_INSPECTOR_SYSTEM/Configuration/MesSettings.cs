namespace VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

public sealed record MesSettings
{
    public string Server { get; set; } = "172.30.22.7";
    public int Port { get; set; } = 1433;
    public string Database { get; set; } = "DEFECTDB";
    public string UserId { get; set; } = "sa";
    public string Password { get; set; } = "1q2w3e$R";
    public bool TrustServerCertificate { get; set; } = true;
}
