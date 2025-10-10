namespace technical_test_backend.Common;

public class NotFoundException : Exception
{
    public NotFoundException(string entity, string id)
        : base($"{entity} with id {id} was not found.")
    {
    }
}
