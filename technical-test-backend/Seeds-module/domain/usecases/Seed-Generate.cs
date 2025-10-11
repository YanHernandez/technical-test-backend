namespace Module.Seeds;

public class SeedGenerateUseCase
{
    private readonly SeedGateway _seedGateway;

    public SeedGenerateUseCase(SeedGateway seedGateway)
    {
        _seedGateway = seedGateway;
    }

    public virtual async Task<SeedResponse> Invoke(SeedRequest request)
    {
        if (request.Count <= 0)
        {
            throw new ArgumentException("Count must be greater than 0", nameof(request.Count));
        }

        if (request.Count > 1000)
        {
            throw new ArgumentException("Count cannot exceed 1000 properties", nameof(request.Count));
        }

        return await _seedGateway.GenerateProperties(request.Count);
    }
}
