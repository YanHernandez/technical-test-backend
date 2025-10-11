using System.ComponentModel;
using technical_test_backend.Common;

namespace Module.Properties;

public class PropertyFilterDto : PaginationRequest
{
    [DefaultValue("Casa")]
    public string? Name { get; set; }

    [DefaultValue("Cra 8")]
    public string? Address { get; set; }

    [DefaultValue(100000000)]
    public decimal? MinPrice { get; set; }

    [DefaultValue(500000000)]
    public decimal? MaxPrice { get; set; }

    [DefaultValue(2015)]
    public int? MinYear { get; set; }

    [DefaultValue(2024)]
    public int? MaxYear { get; set; }

    [DefaultValue("XDF")]
    public string? CodeInternal { get; set; }
}
