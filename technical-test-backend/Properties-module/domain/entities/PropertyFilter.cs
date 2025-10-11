namespace Module.Properties;

/// <summary>
/// Entidad de dominio para filtros de propiedades
/// </summary>
public class PropertyFilter
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
