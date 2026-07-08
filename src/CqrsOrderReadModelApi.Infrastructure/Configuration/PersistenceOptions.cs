namespace CqrsOrderReadModelApi.Infrastructure.Configuration;

public sealed class PersistenceOptions
{
    public const string SectionName = "Persistence";

    public string WriteModelPath { get; set; } = "App_Data/write-model.db";

    public string ReadModelPath { get; set; } = "App_Data/read-model.db";
}
