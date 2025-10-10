using Newtonsoft.Json;

namespace technical_test_backend.Common;

public class ApiResponse<T>
{
    public Status Status { get; set; } = new Status();

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public T? Data { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public List<string>? Errors { get; set; }
}

public class Status
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
}
