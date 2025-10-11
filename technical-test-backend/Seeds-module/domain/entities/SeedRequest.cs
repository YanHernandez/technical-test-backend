namespace Module.Seeds;

public class SeedRequest
{
    public int Count { get; set; } = 30;
}

public class SeedResponse
{
    public int PropertiesCreated { get; set; }
    public string Message { get; set; } = null!;
}
