# Implementación de Paginación y Filtros para Propiedades

## Resumen

Se ha implementado un sistema completo de paginación y filtros para el endpoint de consulta de propiedades, siguiendo la arquitectura limpia del proyecto y las mejores prácticas de REST API.

## Estructura Implementada

### 1. Common Layer (Capa Común)

#### `PaginationRequest.cs`
Clase base para solicitudes de paginación con:
- **PageNumber**: Número de página (por defecto: 1)
- **PageSize**: Elementos por página (por defecto: 10, máximo: 100)
- **SortBy**: Campo de ordenamiento
- **SortDirection**: Dirección del ordenamiento (asc/desc)
- **Skip**: Cálculo automático de elementos a saltar
- **Validate()**: Método de validación

#### `PaginatedResponse.cs`
Respuesta genérica paginada con:
- **Items**: Lista de elementos
- **PageNumber**: Página actual
- **PageSize**: Tamaño de página
- **TotalCount**: Total de elementos
- **TotalPages**: Total de páginas (calculado)
- **HasPreviousPage**: Indicador de página anterior
- **HasNextPage**: Indicador de página siguiente

### 2. Application Layer (Capa de Aplicación)

#### `PropertyFilterDto.cs`
DTO para filtros de propiedades con ejemplos para Swagger:
- **Name**: Filtro por nombre (búsqueda parcial, ejemplo: "Casa")
- **Address**: Filtro por dirección (búsqueda parcial, ejemplo: "Cra 8")
- **MinPrice**: Precio mínimo (ejemplo: 100000000)
- **MaxPrice**: Precio máximo (ejemplo: 500000000)
- **MinYear**: Año mínimo de construcción (ejemplo: 2015)
- **MaxYear**: Año máximo de construcción (ejemplo: 2024)
- **CodeInternal**: Código interno (búsqueda parcial, ejemplo: "XDF")

Hereda de `PaginationRequest` para incluir paginación.

#### `PropertyProfile.cs` (Actualizado)
Agregado mapeo de `PropertyFilterDto` a `PropertyFilter`:
```csharp
CreateMap<PropertyFilterDto, PropertyFilter>()
    .ConstructUsing(src => new PropertyFilter(...));
```

#### `PropertyController.cs` (Actualizado)

Endpoint principal con filtros integrados:

```csharp
[HttpGet]
public async Task<ActionResult<ApiResponse<PaginatedResponse<PropertyDto>>>> GetAll(
    [FromQuery] PropertyFilterDto filterDto
)
```

**Ruta**: `GET /Property`

**Descripción**: Siguiendo las mejores prácticas de REST API, el endpoint principal `GET /Property` incluye los filtros y paginación como parámetros query string opcionales. Esto permite tanto obtener todas las propiedades como aplicar filtros específicos desde la misma ruta.

**Parámetros Query String** (todos opcionales):

- **name**: Filtro por nombre (búsqueda parcial, case-insensitive)
- **address**: Filtro por dirección (búsqueda parcial, case-insensitive)
- **minPrice**: Precio mínimo
- **maxPrice**: Precio máximo
- **minYear**: Año mínimo de construcción
- **maxYear**: Año máximo de construcción
- **codeInternal**: Código interno (búsqueda parcial)
- **pageNumber**: Número de página (default: 1)
- **pageSize**: Elementos por página (default: 10, máximo: 100)
- **sortBy**: Campo de ordenamiento (default: "Name")
- **sortDirection**: Dirección del ordenamiento - "asc" o "desc" (default: "asc")

### 3. Domain Layer (Capa de Dominio)

#### `PropertyFilter.cs`
Entidad de dominio para filtros con todos los campos necesarios.

#### `PropertyGateway.cs` (Actualizado)
Nuevo método abstracto:
```csharp
abstract public Task<PaginatedResponse<Property>> GetFiltered(PropertyFilter filter);
```

#### `Property-GetAll.cs`

Caso de uso principal que maneja tanto la consulta de todas las propiedades como las consultas filtradas y paginadas.

### 4. Infrastructure Layer (Capa de Infraestructura)

#### `Property-Repository-Mongo.cs` (Actualizado)
Implementación del método `GetFiltered`:

**Características**:
- Construcción dinámica de filtros MongoDB usando BsonDocument
- Búsquedas case-insensitive con regex para texto
- Filtros de rango para precio y año
- Pipeline de agregación completo con lookups (Owner, Image)
- Ordenamiento dinámico
- Conteo total antes de paginación
- Aplicación de skip y limit para paginación

**Pipeline MongoDB**:
1. `$match`: Aplicar filtros
2. `$addFields`: Convertir IDs a ObjectId
3. `$lookup`: Join con Owners
4. `$lookup`: Join con Images
5. `$unwind`: Descomponer arrays
6. `$lookup`: Join con imagen del Owner
7. `$sort`: Ordenamiento (si se especifica)
8. `$skip`: Saltar elementos
9. `$limit`: Limitar resultados

### 5. Dependency Injection

#### `InjectionDependences.cs` (Actualizado)

Registrado el caso de uso:

```csharp
services.AddScoped<PropertyGetAllUseCase>();
```

## Ejemplos de Uso

### Ejemplo 1: Obtener todas las propiedades (sin filtros)

```http
GET /Property
```

Retorna todas las propiedades con paginación por defecto (página 1, 10 elementos).

### Ejemplo 2: Filtrar por nombre y precio

```http
GET /Property?name=Casa&minPrice=200000000&maxPrice=400000000&pageNumber=1&pageSize=10
```

### Ejemplo 3: Filtrar por dirección y año con ordenamiento

```http
GET /Property?address=Cra&minYear=2020&maxYear=2024&sortBy=Price&sortDirection=desc
```

### Ejemplo 4: Paginación personalizada

```http
GET /Property?pageNumber=2&pageSize=20
```

### Ejemplo 5: Filtro por código interno con ordenamiento

```http
GET /Property?codeInternal=XDF&sortBy=Year&sortDirection=asc
```

### Ejemplo 6: Filtros combinados

```http
GET /Property?name=Casa&address=Bogotá&minPrice=150000000&maxPrice=300000000&minYear=2018&pageSize=15&sortBy=Price&sortDirection=asc
```

## Respuesta de Ejemplo

```json
{
  "status": {
    "code": 200,
    "message": "Success"
  },
  "data": {
    "items": [
      {
        "idProperty": "507f1f77bcf86cd799439011",
        "name": "Casa en las cabañas",
        "address": "Cra 8 # 98 - 45",
        "price": 250000000,
        "codeInternal": "XDF123",
        "year": 2020,
        "owner": { ... },
        "image": { ... }
      }
    ],
    "pageNumber": 1,
    "pageSize": 10,
    "totalCount": 45,
    "totalPages": 5,
    "hasPreviousPage": false,
    "hasNextPage": true
  }
}
```

## Validaciones

- **PageNumber**: Mínimo 1 (se valida en `PaginationRequest.Validate()`)
- **PageSize**: Mínimo 1, máximo 100 (se valida en `PaginationRequest.Validate()`)
- **Filtros de texto**: Case-insensitive, búsqueda parcial usando regex
- **Filtros numéricos**: Rangos inclusivos (minPrice ≤ price ≤ maxPrice)
- **Filtros opcionales**: Si no se especifican, no se aplican restricciones

## Swagger

Todos los parámetros tienen valores de ejemplo configurados con `[DefaultValue]` para facilitar las pruebas en Swagger UI.

**Acceso a Swagger**: `http://localhost:5000/swagger` (local) o `http://localhost:8080/swagger` (Docker)

El endpoint aparece como:

- **GET /Property**: Obtiene propiedades con filtros y paginación opcionales

## Arquitectura Limpia

La implementación sigue estrictamente la arquitectura limpia:
- **Common**: Clases compartidas reutilizables
- **Application**: DTOs con validaciones y ejemplos
- **Domain**: Entidades y casos de uso de negocio
- **Infrastructure**: Implementación específica de MongoDB

## Notas Técnicas

- **Filtros opcionales**: Si no se especifican filtros, se devuelven todas las propiedades
- **Paginación por defecto**: Siempre activa con valores por defecto (página 1, 10 elementos)
- **Ordenamiento**: Case-sensitive en los nombres de campos
- **Campos válidos para ordenar**: Los campos del modelo PropertyModel (Name, Price, Year, Address, CodeInternal)
- **REST API Best Practices**: Un solo endpoint `GET /Property` maneja todas las consultas (con y sin filtros)
- **Performance**: Los filtros se aplican a nivel de base de datos (MongoDB) para optimizar el rendimiento

## Ventajas de esta Implementación

### ✅ Siguiendo REST API Best Practices

- **Un solo endpoint para recursos**: `GET /Property` maneja todas las consultas
- **Filtros como query parameters**: Más intuitivo y estándar
- **Idempotencia**: Las consultas GET son idempotentes y cacheables
- **Autodescriptivo**: Los parámetros en la URL son claros y explícitos

### ✅ Flexibilidad

- Todos los filtros son opcionales y combinables
- Paginación configurable con límites de seguridad
- Ordenamiento dinámico por cualquier campo

### ✅ Performance

- Filtros aplicados en MongoDB (no en memoria)
- Pipeline de agregación optimizado
- Índices recomendados para campos filtrados frecuentemente

### ✅ Mantenibilidad

- Arquitectura limpia con separación de responsabilidades
- Código reutilizable (`PaginationRequest`, `PaginatedResponse`)
- Fácil de extender con nuevos filtros
