# Arquitectura del Módulo Seeds

## 📐 Estructura de Capas

```
Seeds-module/
│
├── 📁 domain/ (Capa de Dominio - Lógica de Negocio)
│   ├── constants/
│   │   └── PropertyDescriptions.cs      # 10 descripciones de ~250 palabras
│   ├── entities/
│   │   └── SeedRequest.cs               # Entidades de dominio
│   ├── gateway/
│   │   └── SeedGateway.cs               # Contrato abstracto (puerto)
│   └── usecases/
│       └── Seed-Generate.cs             # Caso de uso con validaciones
│
├── 📁 aplication/ (Capa de Aplicación - Presentación)
│   ├── Controllers/
│   │   └── SeedController.cs           # Endpoint REST
│   ├── Dto/
│   │   ├── SeedRequestDto.cs           # DTO de entrada
│   │   └── SeedResponseDto.cs          # DTO de salida
│   └── Mappings/
│       └── SeedProfile.cs              # AutoMapper profiles
│
└── 📁 infraestructure/ (Capa de Infraestructura - Implementación)
    └── services/
        └── Seed-Service.cs             # Implementación con Bogus
```

## 🔄 Flujo de Datos

```
┌─────────────────────────────────────────────────────────────────┐
│                         CLIENTE HTTP                             │
└──────────────────────────┬──────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                   CAPA DE APLICACIÓN                             │
│  ┌────────────────────────────────────────────────────────┐     │
│  │  SeedController                                        │     │
│  │  - Recibe HTTP Request                                 │     │
│  │  - Valida DTO                                          │     │
│  │  - Mapea DTO → Entity                                  │     │
│  └────────────────┬───────────────────────────────────────┘     │
└───────────────────┼─────────────────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────────────────┐
│                    CAPA DE DOMINIO                               │
│  ┌────────────────────────────────────────────────────────┐     │
│  │  SeedGenerateUseCase                                   │     │
│  │  - Valida reglas de negocio (1 ≤ count ≤ 1000)        │     │
│  │  - Orquesta la lógica                                  │     │
│  └────────────────┬───────────────────────────────────────┘     │
│                   │                                              │
│  ┌────────────────▼───────────────────────────────────────┐     │
│  │  SeedGateway (Abstract)                                │     │
│  │  - Define contrato                                     │     │
│  └────────────────┬───────────────────────────────────────┘     │
└───────────────────┼─────────────────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────────────────┐
│                 CAPA DE INFRAESTRUCTURA                          │
│  ┌────────────────────────────────────────────────────────┐     │
│  │  SeedService                                           │     │
│  │  - Implementa SeedGateway                              │     │
│  │  - Usa Bogus para generar datos fake                   │     │
│  │  - Usa PropertySaveUseCase para persistir              │     │
│  │  - Maneja errores y logging                            │     │
│  └────────────────┬───────────────────────────────────────┘     │
└───────────────────┼─────────────────────────────────────────────┘
                    │
                    ▼
┌─────────────────────────────────────────────────────────────────┐
│              MÓDULO DE PROPERTIES (Dependencia)                  │
│  - PropertySaveUseCase                                           │
│  - Persiste en MongoDB                                           │
└─────────────────────────────────────────────────────────────────┘
```

## 🎯 Principios de Arquitectura Limpia Aplicados

### 1. **Separación de Responsabilidades**
- **Dominio**: Lógica de negocio pura (validaciones, reglas)
- **Aplicación**: Adaptadores de entrada (controllers, DTOs)
- **Infraestructura**: Detalles de implementación (Bogus, servicios externos)

### 2. **Inversión de Dependencias**
```
SeedGenerateUseCase → SeedGateway (abstracción)
                           ↑
                           │ implementa
                           │
                      SeedService
```

### 3. **Independencia de Frameworks**
- El dominio no depende de Bogus, ASP.NET, ni MongoDB
- Los frameworks están en la capa de infraestructura

### 4. **Testeable**
- Cada capa puede ser testeada independientemente
- Los gateways permiten inyectar mocks fácilmente

## 🔌 Inyección de Dependencias

```csharp
// InjectionDependences.cs

// AutoMapper
services.AddAutoMapper(typeof(SeedProfile).Assembly);

// UseCase
services.AddScoped<SeedGenerateUseCase>();

// Gateway → Implementation
services.AddScoped<SeedGateway, SeedService>();
```

## 📊 Diagrama de Clases

```
┌─────────────────────────┐
│   SeedController        │
├─────────────────────────┤
│ - _seedGenerateUseCase  │
│ - _responseService      │
│ - _mapper               │
├─────────────────────────┤
│ + GenerateProperties()  │
└───────────┬─────────────┘
            │ usa
            ▼
┌─────────────────────────┐
│ SeedGenerateUseCase     │
├─────────────────────────┤
│ - _seedGateway          │
├─────────────────────────┤
│ + Invoke(request)       │
└───────────┬─────────────┘
            │ usa
            ▼
┌─────────────────────────┐
│ SeedGateway (abstract)  │
├─────────────────────────┤
│ + GenerateProperties()  │
└───────────△─────────────┘
            │ implementa
            │
┌───────────┴─────────────┐
│   SeedService           │
├─────────────────────────┤
│ - _propertySaveUseCase  │
│ - _logger               │
├─────────────────────────┤
│ + GenerateProperties()  │
└─────────────────────────┘
```

## 🧩 Dependencias Externas

### Directas
- **Bogus**: Generación de datos fake coherentes
- **AutoMapper**: Mapeo entre DTOs y Entities
- **Microsoft.Extensions.Logging**: Logging

### Indirectas (a través de otros módulos)
- **Module.Properties**: Para crear y persistir propiedades
- **MongoDB.Driver**: Persistencia (a través de PropertySaveUseCase)

## 🔒 Validaciones

### Capa de Aplicación (Controller)
- Validación de formato de request
- Binding de parámetros

### Capa de Dominio (UseCase)
- `count > 0`: Mínimo 1 propiedad
- `count ≤ 1000`: Máximo 1000 propiedades

### Capa de Infraestructura (Service)
- Manejo de errores de generación
- Logging de progreso y errores

## 📈 Escalabilidad

El diseño permite:
- ✅ Cambiar la implementación de generación (ej: usar otra librería en lugar de Bogus)
- ✅ Agregar nuevos tipos de seeds (Users, Orders, etc.)
- ✅ Implementar estrategias de generación diferentes
- ✅ Agregar caché o batch processing
- ✅ Testear cada capa independientemente

## 🧪 Testing

```
┌─────────────────────────────────────┐
│  Unit Tests                         │
│  - SeedGenerateUseCase.Tests        │
│  - SeedService.Tests (con mocks)    │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│  Integration Tests                  │
│  - SeedController.Tests             │
│  - End-to-end con DB de prueba      │
└─────────────────────────────────────┘
```
