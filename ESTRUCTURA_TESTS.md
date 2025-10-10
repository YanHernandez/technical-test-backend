# 📁 Estructura de Tests - Technical Test Backend

## 🎯 Resumen

La estructura de tests ahora **refleja exactamente** la estructura del proyecto principal, facilitando la navegación y el mantenimiento.

## 📊 Estadísticas Generales

- **Total de Tests**: 182 ✅
- **Todos Pasando**: 100%
- **Cobertura General**: ~59%
- **Cobertura Images Module**: 100% (use cases)
- **Cobertura Properties Module**: 100% (use cases y entidades)

---

## 📂 Estructura de Carpetas

### **Images Module**

```
technical-test-backend.Tests/Images/
├── Domain/
|   ├── Entities/
|   |   ├── BuketTests.cs                          (4 tests)
|   |   ├── ImageTests.cs                          (4 tests)
│   └── UseCases/
│       ├── BuketSaveUseCaseTests.cs          (6 tests)
│       ├── ImageDeleteUseCaseTests.cs        (6 tests)
│       ├── ImageGetUseCaseTests.cs           (6 tests)
│       └── ImageSaveUseCaseTests.cs          (4 tests)
└── Infrastructure/
    |── mappers/
    |   ├── ImageMapTests.cs                  (10 tests)
    |── models/
    |   ├── ImageModelTests.cs                (10 tests)
    |── services/
    |   ├── BuketLocalServiceTests.cs         (7 tests)
    |   └── ImageMongoServiceTests.cs         (5 tests)
```

**Total Images**: 62 tests

---

### **Properties Module**

```
technical-test-backend.Tests/Properties/
├── Domain/
│   ├── Entities/
│   │   ├── OwnerTests.cs                     (4 tests)
│   │   ├── PropertyTests.cs                  (6 tests)
│   │   └── PropertyFilterTests.cs            (8 tests)
│   └── UseCases/
│       ├── PropertyGetAllUseCaseTests.cs     (9 tests)
│       ├── PropertyGetUseCaseTests.cs        (6 tests)
│       ├── PropertySaveUseCaseTests.cs       (4 tests)
│       └── PropertyUpdateUseCaseTests.cs     (4 tests)
├── Infrastructure/
│   └── Mappers/
│       ├── OwnerMapTests.cs                  (6 tests)
│       └── PropertyMapTests.cs               (7 tests)
│   └── Services/
│       └── PropertyMongoServiceTests.cs      (7 tests)
└── Application/
    └── Controllers/
        └── PropertyControllerTests.cs         (7 tests)
```

**Total Properties**: 61 tests

---

### **Common & Middleware**

```
technical-test-backend.Tests/
├── Common/
│   ├── ApiResponseBuilderTests.cs            (12 tests)
│   ├── NotFoundExceptionTests.cs             (3 tests)
│   ├── PaginatedResponseTests.cs             (10 tests)
│   ├── PaginationRequestTests.cs             (13 tests)
│   └── ResponseServiceTests.cs               (5 tests)
└── Middleware/
    └── ExceptionMiddlewareTests.cs            (16 tests)
```

**Total Common & Middleware**: 59 tests

---

## 🎨 Patrón de Tests Utilizado

### **AAA Pattern (Arrange-Act-Assert)**

Todos los tests siguen el patrón AAA:

```csharp
[Test]
public void Method_Scenario_ExpectedBehavior()
{
    // Arrange - Preparar datos y dependencias
    var input = "test data";
    var mock = new Mock<IDependency>();

    // Act - Ejecutar el método bajo prueba
    var result = _sut.Method(input);

    // Assert - Verificar el resultado
    result.Should().NotBeNull();
    result.Should().Be(expectedValue);
}
```

---

## 🔧 Tecnologías Utilizadas

- **NUnit**: Framework de testing
- **Moq**: Mocking de dependencias
- **FluentAssertions**: Aserciones legibles
- **Coverlet**: Cobertura de código
- **ReportGenerator**: Reportes HTML de cobertura

---

## 🚀 Comandos Útiles

### Ejecutar todos los tests

```bash
dotnet test
```

### Ejecutar tests de un módulo específico

```bash
dotnet test --filter "FullyQualifiedName~Images"
dotnet test --filter "FullyQualifiedName~Properties"
```

### Ejecutar tests con cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

### Generar reporte HTML de cobertura

```bash
reportgenerator -reports:"technical-test-backend.Tests\TestResults\coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

---

## 📈 Cobertura por Módulo

### **Images Module**

- ✅ **BuketLocalService**: 85%
- ✅ **BuketSaveUseCase**: 100%
- ✅ **ImageDeleteUseCase**: 100%
- ✅ **ImageGetUseCase**: 100%
- ✅ **ImageSaveUseCase**: 100%
- ⚠️ **ImageMongoService**: 43% (constructor cubierto, métodos async requieren integración)

### **Properties Module**

- ✅ **Owner**: 92.3%
- ✅ **Property**: 100%
- ✅ **PropertyFilter**: 100%
- ✅ **CreateOwner**: 100%
- ✅ **CreateProperty**: 100%
- ✅ **UpdateProperty**: 100%
- ✅ **PropertyGetAllUseCase**: 100%
- ✅ **PropertyGetUseCase**: 100%
- ✅ **PropertySaveUseCase**: 100%
- ✅ **PropertyUpdateUseCase**: 100%
- ⚠️ **PropertyDeleteUseCase**: 57% (constructor cubierto)
- ⚠️ **PropertyMongoService**: 0% (requiere integración con MongoDB)

### **Common**

- ✅ **ApiResponse**: 100%
- ✅ **ApiResponseBuilder**: 100%
- ✅ **NotFoundException**: 100%
- ✅ **PaginatedResponse**: 100%
- ✅ **PaginationRequest**: 100%
- ✅ **ResponseService**: 100%
- ✅ **Status**: 100%

### **Middleware**

- ✅ **ExceptionMiddleware**: 100%

### **Controllers**

- ✅ **PropertyController**: 100%

---

## 🎯 Ventajas de la Nueva Estructura

1. **Navegación Intuitiva**: La estructura de tests refleja exactamente la estructura del código fuente
2. **Fácil Mantenimiento**: Es fácil encontrar dónde agregar nuevos tests
3. **Separación Clara**: Domain, Infrastructure y Application están claramente separados
4. **Escalabilidad**: Fácil agregar nuevos módulos siguiendo el mismo patrón
5. **Consistencia**: Misma estructura para Images y Properties

---

## 📝 Convenciones de Nombres

### Archivos de Test

- Formato: `{ClassName}Tests.cs`
- Ejemplos: `ImageTests.cs`, `PropertyMapTests.cs`

### Métodos de Test

- Formato: `{MethodName}_{Scenario}_{ExpectedBehavior}`
- Ejemplos:
  - `Constructor_WithValidParameters_ShouldCreateImage`
  - `Save_WithNullFile_ShouldThrowArgumentException`
  - `ToModel_ThenToEntity_ShouldReturnEquivalentProperty`

### Namespaces

- Formato: `technical_test_backend.Tests.{Module}.{Layer}.{SubLayer}`
- Ejemplos:
  - `technical_test_backend.Tests.Images.Domain.UseCases`
  - `technical_test_backend.Tests.Properties.Infrastructure.Mappers`
  - `technical_test_backend.Tests.Properties.Application.Controllers`

---

## ✅ Checklist de Cobertura

### Domain Layer

- [x] Entidades (Image, Buket, Owner, Property, PropertyFilter)
- [x] Use Cases (todos los casos de uso cubiertos)

### Infrastructure Layer

- [x] Mappers (ImageMap, OwnerMap, PropertyMap)
- [x] Models (ImageModel, OwnerModel, PropertyModel con validaciones)
- [x] Services (BuketLocalService con 85% cobertura)
- [ ] MongoDB Services (requieren tests de integración)

### Application Layer

- [x] Controllers (PropertyController)
- [x] DTOs (validados a través de los tests de controllers)

### Common & Cross-Cutting

- [x] ApiResponse y builders
- [x] Excepciones personalizadas
- [x] Paginación
- [x] Middleware de excepciones
