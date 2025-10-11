namespace Module.Seeds;

public abstract class SeedGateway
{
    public abstract Task<SeedResponse> GenerateProperties(int count);
}
