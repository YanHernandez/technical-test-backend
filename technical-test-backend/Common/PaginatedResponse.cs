namespace technical_test_backend.Common;

/// <summary>
/// Respuesta paginada genérica
/// </summary>
/// <typeparam name="T">Tipo de datos en la lista</typeparam>
public class PaginatedResponse<T>
{
    /// <summary>
    /// Lista de elementos de la página actual
    /// </summary>
    public List<T> Items { get; set; } = new List<T>();

    /// <summary>
    /// Número de página actual
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Cantidad de elementos por página
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total de elementos en la base de datos
    /// </summary>
    public long TotalCount { get; set; }

    /// <summary>
    /// Total de páginas disponibles
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    /// <summary>
    /// Indica si hay una página anterior
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Indica si hay una página siguiente
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    public PaginatedResponse() { }

    public PaginatedResponse(List<T> items, long totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}
