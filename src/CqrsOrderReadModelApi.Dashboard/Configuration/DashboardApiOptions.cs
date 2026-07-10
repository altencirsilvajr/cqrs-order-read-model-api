namespace CqrsOrderReadModelApi.Dashboard.Configuration;

public sealed class DashboardApiOptions
{
    public const string SectionName = "DashboardApi";

    public string BaseUrl { get; set; } = "http://localhost:5242/";
}
