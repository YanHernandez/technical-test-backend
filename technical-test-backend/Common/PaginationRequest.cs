using System.ComponentModel;

namespace technical_test_backend.Common;

/// <summary>
/// Clase base para solicitudes de paginación
/// </summary>
public class PaginationRequest
{
    /// <summary>
    /// Número de página (comienza en 1)
    /// </summary>
    [DefaultValue(1)]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Cantidad de elementos por página
    /// </summary>
    [DefaultValue(10)]
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Campo por el cual ordenar
    /// </summary>
    [DefaultValue("Name")]
    public string? SortBy { get; set; }

    /// <summary>
    /// Dirección del ordenamiento (asc o desc)
    /// </summary>
    [DefaultValue("asc")]
    public string SortDirection { get; set; } = "asc";

    public int Skip => (PageNumber - 1) * PageSize;

    public void Validate()
    {
        if (PageNumber < 1)
            PageNumber = 1;

        if (PageSize < 1)
            PageSize = 10;

        if (PageSize > 100)
            PageSize = 100;
    }
}
