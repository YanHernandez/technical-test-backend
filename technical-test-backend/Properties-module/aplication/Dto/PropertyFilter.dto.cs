using System.ComponentModel;
using technical_test_backend.Common;

namespace Module.Properties;

/// <summary>
/// DTO para filtrar propiedades con paginación
/// </summary>
public class PropertyFilterDto : PaginationRequest
{
    /// <summary>
    /// Filtro por nombre de la propiedad (búsqueda parcial)
    /// </summary>
    [DefaultValue("Casa")]
    public string? Name { get; set; }

    /// <summary>
    /// Filtro por dirección de la propiedad (búsqueda parcial)
    /// </summary>
    [DefaultValue("Cra 8")]
    public string? Address { get; set; }

    /// <summary>
    /// Precio mínimo de la propiedad
    /// </summary>
    [DefaultValue(100000000)]
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// Precio máximo de la propiedad
    /// </summary>
    [DefaultValue(500000000)]
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// Año mínimo de construcción
    /// </summary>
    [DefaultValue(2015)]
    public int? MinYear { get; set; }

    /// <summary>
    /// Año máximo de construcción
    /// </summary>
    [DefaultValue(2024)]
    public int? MaxYear { get; set; }

    /// <summary>
    /// Código interno de la propiedad
    /// </summary>
    [DefaultValue("XDF")]
    public string? CodeInternal { get; set; }
}
