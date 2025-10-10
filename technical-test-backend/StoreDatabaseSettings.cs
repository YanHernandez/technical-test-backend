public class StoreDatabaseSettings
{
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;

    public string PropertyCollectionName { get; set; } = null!;

    public string OwnerCollectionName { get; set; } = null!;

    public string ImageCollectionName { get; set; } = null!;

    public string PropertyTraceCollectionName { get; set; } = null!;
}