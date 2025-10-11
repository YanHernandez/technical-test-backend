# Notas Técnicas del Módulo Seeds

## ⚙️ Decisiones de Diseño

### 1. **Uso de Bogus para Datos Fake**
**Decisión**: Usar la librería Bogus v35.6.1

**Razones**:
- ✅ Genera datos coherentes y realistas
- ✅ Ampliamente usada en la comunidad .NET
- ✅ Soporta múltiples locales y tipos de datos
- ✅ API fluida y fácil de usar
- ✅ Mantenida activamente

**Alternativas consideradas**:
- AutoFixture: Más orientado a testing unitario
- Faker.NET: Menos mantenida
- Datos hardcodeados: No escalable

### 2. **Descripciones Predefinidas**
**Decisión**: Crear 10 descripciones de ~250 palabras en un archivo de constantes

**Razones**:
- ✅ Bogus no genera textos largos coherentes en español
- ✅ Las descripciones son realistas y contextuales
- ✅ Reutilización eficiente (no genera textos repetitivos)
- ✅ Fácil de mantener y actualizar
- ✅ Mejor rendimiento que generar textos largos dinámicamente

**Implementación**:
```csharp
PropertyDescriptions.Descriptions[_random.Next(PropertyDescriptions.Descriptions.Length)]
```

### 3. **Manejo de IFormFile Nulo**
**Decisión**: Establecer `Photo` y `File` como `null!`

**Razones**:
- ✅ No es posible crear IFormFile fake sin archivos reales
- ✅ El sistema debe manejar propiedades sin imágenes
- ✅ Simplifica la generación de seeds
- ✅ Permite testing sin dependencias de archivos

**Nota**: En producción, las propiedades deberían tener imágenes. Los seeds son para desarrollo/testing.

### 4. **Límite de 1000 Propiedades**
**Decisión**: Máximo 1000 propiedades por request

**Razones**:
- ✅ Previene sobrecarga del servidor
- ✅ Evita timeouts en requests HTTP
- ✅ Protege la base de datos
- ✅ Permite logging de progreso manejable

**Para más propiedades**: Hacer múltiples requests

### 5. **Logging de Progreso**
**Decisión**: Log cada 10 propiedades

**Razones**:
- ✅ Feedback visual del progreso
- ✅ No satura los logs
- ✅ Útil para debugging
- ✅ Permite detectar problemas durante la generación

## 🔧 Configuración de Bogus

### Faker para Propiedades
```csharp
var propertyFaker = new Faker<CreateProperty>()
    .RuleFor(p => p.Name, f => f.Company.CompanyName() + " " + f.Address.BuildingNumber())
    .RuleFor(p => p.Address, f => f.Address.FullAddress())
    .RuleFor(p => p.Price, f => f.Finance.Amount(50000, 5000000))
    .RuleFor(p => p.CodeInternal, f => "PROP-" + f.Random.AlphaNumeric(8).ToUpper())
    .RuleFor(p => p.Year, f => f.Date.Between(new DateTime(1950, 1, 1), DateTime.Now).Year)
    .RuleFor(p => p.SqFt, f => f.Random.Decimal(500, 10000));
```

**Rangos seleccionados**:
- **Price**: $50,000 - $5,000,000 (rango realista de propiedades)
- **Year**: 1950 - presente (propiedades históricas y modernas)
- **SqFt**: 500 - 10,000 (desde apartamentos pequeños hasta casas grandes)

### Faker para Owners
```csharp
.RuleFor(p => p.Owner, f => new CreateOwner
{
    Name = f.Name.FullName(),
    Address = f.Address.FullAddress(),
    Birthday = f.Date.Past(50, DateTime.Now.AddYears(-18))
})
```

**Lógica de Birthday**:
- Edad mínima: 18 años
- Edad máxima: 68 años (18 + 50)
- Rango realista para propietarios

## 🚀 Rendimiento

### Tiempo Estimado de Generación
- **30 propiedades**: ~3-5 segundos
- **100 propiedades**: ~10-15 segundos
- **1000 propiedades**: ~2-3 minutos

**Factores que afectan el rendimiento**:
- Velocidad de escritura en MongoDB
- Latencia de red (si MongoDB es remoto)
- Recursos del servidor
- Validaciones en PropertySaveUseCase

### Optimizaciones Posibles
1. **Batch Insert**: Insertar múltiples propiedades en una sola operación
2. **Async Parallel**: Generar y guardar en paralelo
3. **Background Job**: Usar un job queue para grandes cantidades
4. **Caché**: Reutilizar owners generados

## ⚠️ Limitaciones Conocidas

### 1. **Sin Imágenes**
Las propiedades generadas no tienen imágenes reales.

**Solución futura**: Integrar con APIs de imágenes placeholder (ej: Unsplash, Lorem Picsum)

### 2. **Datos en Inglés**
Bogus genera algunos datos en inglés por defecto.

**Solución futura**: Configurar locale español:
```csharp
var faker = new Faker("es");
```

### 3. **Sin Relaciones Complejas**
Cada propiedad tiene un owner único, no hay reutilización.

**Solución futura**: Pool de owners reutilizables

### 4. **Sin PropertyTrace**
Las propiedades no tienen historial de cambios.

**Solución futura**: Generar PropertyTrace fake también

## 🔒 Seguridad

### Consideraciones
- ✅ Validación de input (count entre 1-1000)
- ✅ No expone información sensible
- ✅ Manejo de errores sin stack traces al cliente
- ⚠️ **IMPORTANTE**: Este endpoint debe estar protegido en producción

### Recomendaciones para Producción
```csharp
[Authorize(Roles = "Admin")]
[ApiExplorerSettings(IgnoreApi = true)] // Ocultar en Swagger en producción
public class SeedController : ControllerBase
```

O mejor aún:
```csharp
#if DEBUG
[ApiController]
[Route("[controller]")]
public class SeedController : ControllerBase
#endif
```

## 🧪 Testing

### Unit Tests Recomendados

```csharp
// SeedGenerateUseCase.Tests.cs
[Fact]
public void Invoke_WithCountZero_ThrowsArgumentException()

[Fact]
public void Invoke_WithCountOver1000_ThrowsArgumentException()

[Fact]
public async Task Invoke_WithValidCount_ReturnsCorrectCount()
```

```csharp
// SeedService.Tests.cs
[Fact]
public async Task GenerateProperties_CreatesCorrectNumberOfProperties()

[Fact]
public async Task GenerateProperties_GeneratesUniqueCodeInternal()

[Fact]
public async Task GenerateProperties_HandlesErrorsGracefully()
```

### Integration Tests Recomendados

```csharp
// SeedController.Integration.Tests.cs
[Fact]
public async Task GenerateProperties_WithoutBody_Creates30Properties()

[Fact]
public async Task GenerateProperties_WithCustomCount_CreatesCorrectAmount()

[Fact]
public async Task GenerateProperties_PropertiesArePersisted()
```

## 📊 Métricas y Monitoreo

### Logs Generados
```
[Information] Starting generation of 30 fake properties
[Information] Progress: 10/30 properties created
[Information] Progress: 20/30 properties created
[Information] Progress: 30/30 properties created
[Information] Completed: 30/30 properties created successfully
```

### Métricas Útiles
- Tiempo promedio de generación por propiedad
- Tasa de errores durante la generación
- Número total de propiedades generadas
- Distribución de precios/años generados

## 🔄 Mejoras Futuras

### Prioridad Alta
1. ✅ Agregar imágenes placeholder
2. ✅ Configurar locale español para Bogus
3. ✅ Agregar autorización al endpoint

### Prioridad Media
4. ⏳ Implementar batch insert para mejor rendimiento
5. ⏳ Agregar opción de limpiar seeds (DELETE endpoint)
6. ⏳ Generar PropertyTrace junto con propiedades
7. ⏳ Pool de owners reutilizables

### Prioridad Baja
8. ⏳ Soporte para diferentes tipos de propiedades (casa, apartamento, terreno)
9. ⏳ Generación de datos geográficos coherentes
10. ⏳ Exportar seeds a archivos JSON

## 📚 Referencias

- [Bogus Documentation](https://github.com/bchavez/Bogus)
- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [ASP.NET Core Best Practices](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/best-practices)

## 🤝 Contribuciones

Para agregar nuevas características al módulo:
1. Mantener la separación de capas
2. Seguir el patrón Gateway para abstracciones
3. Agregar tests unitarios
4. Actualizar documentación
5. Validar que compile sin errores
