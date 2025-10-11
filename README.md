# 🏠 Technical Test Backend - Property Management API

API REST para la gestión de propiedades inmobiliarias construida con .NET 8, MongoDB y arquitectura hexagonal (Clean Architecture).

## 📋 Tabla de Contenidos

- [Arquitectura del Proyecto](#-arquitectura-del-proyecto)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Requisitos Previos](#-requisitos-previos)
- [Instalación y Configuración](#-instalación-y-configuración)
- [Ejecución del Proyecto](#-ejecución-del-proyecto)
- [Ejecución con Docker](#-ejecución-con-docker)
- [Testing y Cobertura](#-testing-y-cobertura)
- [API Endpoints](#-api-endpoints)
- [Tecnologías Utilizadas](#-tecnologías-utilizadas)

---

## 🏗️ Arquitectura del Proyecto

Este proyecto implementa **Arquitectura Hexagonal (Ports & Adapters)** también conocida como **Clean Architecture**, organizada en módulos independientes.

### Principios Arquitectónicos

- **Separación de Responsabilidades**: Cada capa tiene una responsabilidad clara y definida
- **Independencia de Frameworks**: La lógica de negocio no depende de frameworks externos
- **Testeable**: Arquitectura diseñada para facilitar el testing unitario
- **Independencia de UI/DB**: El dominio no conoce detalles de implementación

### Capas de la Arquitectura

```
┌─────────────────────────────────────────────────────────┐
│                    Application Layer                     │
│              (Controllers, DTOs, Mappings)               │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                      Domain Layer                        │
│         (Entities, Use Cases, Gateway Interfaces)        │
│                   ← CORE DEL NEGOCIO →                   │
└─────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                    │
│        (MongoDB Services, Mappers, Models, Storage)      │
└─────────────────────────────────────────────────────────┘
```

#### **1. Domain Layer (Capa de Dominio)**

- **Entities**: Modelos de negocio puros (Property, Owner, Image, PropertyTrace)
- **Use Cases**: Lógica de negocio y reglas de aplicación
- **Gateway Interfaces**: Contratos que define el dominio (ports)
- **Características**: Sin dependencias externas, 100% testeable

#### **2. Infrastructure Layer (Capa de Infraestructura)**

- **Services**: Implementaciones de los gateways (MongoDB, File Storage)
- **Mappers**: Conversión entre entidades de dominio y modelos de persistencia
- **Models**: Modelos de datos para MongoDB
- **Características**: Adaptadores que implementan los ports del dominio

#### **3. Application Layer (Capa de Aplicación)**

- **Controllers**: Endpoints de la API REST
- **DTOs**: Objetos de transferencia de datos
- **Mappings**: Perfiles de AutoMapper
- **Características**: Orquesta los use cases y maneja HTTP

---

## 📂 Estructura del Proyecto

```
technical-test-backend/
├── technical-test-backend/              # Proyecto principal
│   ├── Common/                          # Componentes compartidos
│   │   ├── ApiResponse.cs               # Modelo de respuesta estándar
│   │   ├── ApiResponseBuilder.cs        # Constructor de respuestas
│   │   ├── PaginatedResponse.cs         # Respuesta paginada
│   │   ├── PaginationRequest.cs         # Parámetros de paginación
│   │   ├── PropertyNotFoundException.cs # Excepción personalizada
│   │   └── ResponseService.cs           # Servicio de respuestas
│   │
│   ├── Properties-module/               # Módulo de Propiedades
│   │   ├── domain/
│   │   │   ├── entities/                # Entidades del dominio
│   │   │   │   ├── Property.cs
│   │   │   │   ├── Owner.cs
│   │   │   │   └── PropertyFilter.cs
│   │   │   ├── gateway/                 # Interfaces (ports)
│   │   │   │   └── PropertyGateway.cs
│   │   │   └── usecases/                # Casos de uso
│   │   │       ├── Property-GetAll.cs
│   │   │       ├── Property-Get.cs
│   │   │       ├── Property-Save.cs
│   │   │       ├── Property-Update.cs
│   │   │       └── Property-Delete.cs
│   │   ├── infraestructure/
│   │   │   ├── services/                # Implementaciones
│   │   │   │   └── Property-Repository-Mongo.cs
│   │   │   ├── mappers/                 # Mapeo dominio ↔ persistencia
│   │   │   │   ├── Property.map.cs
│   │   │   │   └── Owner.map.cs
│   │   │   └── models/                  # Modelos de MongoDB
│   │   │       ├── Property.Model.cs
│   │   │       └── Owner.Model.cs
│   │   └── aplication/
│   │       ├── Controllers/             # API REST
│   │       │   └── PropertyController.cs
│   │       ├── Dto/                     # DTOs
│   │       │   └── PropertyFilter.dto.cs
│   │       └── Mappings/                # AutoMapper
│   │           └── PropertyProfile.cs
│   │
│   ├── Images-module/                   # Módulo de Imágenes
│   │   ├── domain/
│   │   │   ├── entities/
│   │   │   │   ├── Image.cs
│   │   │   │   └── Buket.cs
│   │   │   ├── gateway/
│   │   │   │   ├── ImageGateway.cs
│   │   │   │   └── Buket-Gateway.cs
│   │   │   └── usecases/
│   │   │       ├── Image-save.cs
│   │   │       ├── Image-get.cs
│   │   │       ├── Image-delete.cs
│   │   │       └── buket-save.cs
│   │   └── infrastructure/
│   │       ├── services/
│   │       │   ├── Image-Repository-Mongo.cs
│   │       │   └── Buket-Local.cs
│   │       ├── mappers/
│   │       │   └── Image.Map.cs
│   │       └── models/
│   │           └── Image.Model.cs
│   │
│   ├── Properties-Trace-module/         # Módulo de Trazabilidad
│   │   ├── domain/
│   │   │   ├── entities/
│   │   │   │   ├── PropertyTrace.cs
│   │   │   │   ├── CreatePropertyTrace.cs
│   │   │   │   └── UpdatePropertyTrace.cs
│   │   │   ├── gateway/
│   │   │   │   └── ProperttTraceGateway.cs
│   │   │   └── usecases/
│   │   │       ├── PropertyTrace-Save.cs
│   │   │       ├── PropertyTrace-GetById.cs
│   │   │       ├── PropertyTrace-Update.cs
│   │   │       └── PropertyTrace-Delete.cs
│   │   ├── infrastructure/
│   │   │   ├── services/
│   │   │   │   └── PropertyTrace-Repository-Mongo.cs
│   │   │   ├── mappers/
│   │   │   │   └── PropertTrace.map.cs
│   │   │   └── models/
│   │   │       └── PropertyTrace.Model.cs
│   │   └── application/
│   │       ├── Controllers/
│   │       │   └── PropertyTraceController.cs
│   │       ├── Dto/
│   │       │   ├── CreatePropertyTraceDto.cs
│   │       │   ├── PropertyTraceDto.cs
│   │       │   └── UpdatePropertyTraceDto.cs
│   │       └── Mappings/
│   │           └── PropertyTraceProfile.cs
│   │
│   ├── Seeds-module/                    # Módulo de Generación de Datos
│   │   ├── domain/
│   │   │   ├── entities/
│   │   │   │   ├── SeedRequest.cs
│   │   │   │   └── SeedResponse.cs
│   │   │   ├── constants/
│   │   │   │   └── PropertyDescriptions.cs
│   │   │   ├── gateway/
│   │   │   │   └── SeedGateway.cs
│   │   │   └── usecases/
│   │   │       └── Seed-Generate.cs
│   │   ├── infrastructure/
│   │   │   └── services/
│   │   │       └── Seed-Service.cs
│   │   └── application/
│   │       ├── Controllers/
│   │       │   └── SeedController.cs
│   │       ├── Dto/
│   │       │   ├── SeedRequestDto.cs
│   │       │   └── SeedResponseDto.cs
│   │       └── Mappings/
│   │           └── SeedProfile.cs
│   │
│   ├── Middleware/                      # Middleware personalizado
│   │   └── ExceptionMiddleware.cs       # Manejo global de excepciones
│   │
│   ├── Program.cs                       # Punto de entrada
│   ├── InjectionDependences.cs          # Inyección de dependencias
│   ├── StoreDatabaseSettings.cs         # Configuración de MongoDB
│   ├── appsettings.json                 # Configuración de la app
│   └── technical-test-backend.csproj    # Archivo de proyecto
│
├── technical-test-backend.Tests/        # Proyecto de tests
│   ├── Properties/
│   │   ├── Domain/
│   │   │   ├── Entities/                # Tests de entidades
│   │   │   └── UseCases/                # Tests de casos de uso
│   │   ├── Infrastructure/
│   │   │   ├── Mappers/                 # Tests de mappers
│   │   │   └── Services/                # Tests de servicios
│   │   └── Application/
│   │       └── Controllers/             # Tests de controllers
│   ├── Images/
│   │   ├── Domain/
│   │   │   ├── Entities/                # Tests de entidades
│   │   │   └── UseCases/                # Tests de casos de uso
│   │   ├── Infrastructure/
│   │   │   ├── mappers/                 # Tests de mappers
│   │   │   ├── models/                  # Tests de modelos
│   │   │   └── Services/                # Tests de servicios
│   │   └── Application/
│   │       └── Controllers/             # Tests de controllers
│   ├── PropertiesTrace/
│   │   ├── Domain/
│   │   │   ├── Entities/                # Tests de entidades
│   │   │   └── UseCases/                # Tests de casos de uso
│   │   ├── Infrastructure/
│   │   │   ├── Mappers/                 # Tests de mappers
│   │   │   └── Services/                # Tests de servicios
│   │   └── Application/
│   │       ├── Controllers/             # Tests de controllers
│   │       └── Mappings/                # Tests de mappings
│   ├── Seeds/
│   │   ├── Domain/
│   │   │   ├── Entities/                # Tests de entidades
│   │   │   ├── Constants/               # Tests de constantes
│   │   │   └── UseCases/                # Tests de casos de uso
│   │   ├── Infrastructure/
│   │   │   └── Services/                # Tests de servicios
│   │   └── Application/
│   │       ├── Controllers/             # Tests de controllers
│   │       ├── Dto/                     # Tests de DTOs
│   │       └── Mappings/                # Tests de mappings
│   ├── Common/                          # Tests de componentes comunes
│   └── Middleware/                      # Tests de middleware
│
├── Dockerfile                           # Dockerfile para la API
├── docker-compose.yml                   # Orquestación de servicios
├── coverage.opencover.xml               # Archivo de cobertura
├── coverlet.runsetting.xml              # Configuración de Coverlet
├── ESTRUCTURA_TESTS.md                  # Documentación de tests
└── RESUMEN_REORGANIZACION.md            # Resumen de cambios
```

---

## 📋 Requisitos Previos

### Para Ejecución Local

- **.NET 8.0 SDK** - [Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MongoDB** - [Descargar aquí](https://www.mongodb.com/try/download/community) o usar Docker
- **ReportGenerator** (para reportes de cobertura):
  ```bash
  dotnet tool install -g dotnet-reportgenerator-globaltool
  ```

### Para Ejecución con Docker

- **Docker Desktop** - [Descargar aquí](https://www.docker.com/products/docker-desktop)
- **Docker Compose** (incluido con Docker Desktop)

---

## 🔧 Instalación y Configuración

### 1. Clonar el Repositorio

```bash
git clone <repository-url>
cd technical-test-backend
```

### 2. Restaurar Dependencias

```bash
dotnet restore
```

### 3. Configurar MongoDB

Edita el archivo `technical-test-backend/appsettings.json`:

```json
{
  "TechnicalTestDatabase": {
    "ConnectionString": "mongodb://admin:password123@localhost:27017/?authSource=admin",
    "DatabaseName": "TechnicalTestStore",
    "PropertyCollectionName": "Properties",
    "OwnerCollectionName": "Owners",
    "PropertyTraceCollectionName": "PropertyTraces",
    "ImageCollectionName": "Images"
  }
}
```

---

## 🚀 Ejecución del Proyecto

### Opción 1: Ejecución Local (Sin Docker)

#### 1. Iniciar MongoDB

Si tienes MongoDB instalado localmente:

```bash
mongod --dbpath <ruta-a-tu-carpeta-de-datos>
```

#### 2. Ejecutar la API

Desde la raíz del proyecto:

```bash
dotnet run --project technical-test-backend --launch-profile https
```

La API estará disponible en:

- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: http://localhost:5000/swagger

---

## 🐳 Ejecución con Docker

### Arquitectura Docker

El proyecto incluye 3 servicios:

1. **api**: La aplicación .NET
2. **mongodb**: Base de datos MongoDB
3. **mongo-express**: Interfaz web para administrar MongoDB

### Paso 1: Construir las Imágenes

Desde la raíz del proyecto:

```bash
docker-compose build
```

Este comando:

- Construye la imagen de la API usando el `Dockerfile`
- Descarga las imágenes de MongoDB y Mongo Express

### Paso 2: Iniciar los Servicios

```bash
docker-compose up
```

O en modo detached (segundo plano):

```bash
docker-compose up -d
```

### Paso 3: Verificar que los Servicios Estén Corriendo

```bash
docker-compose ps
```

### Acceso a los Servicios

Una vez iniciados, los servicios estarán disponibles en:

| Servicio          | URL                           | Credenciales        |
| ----------------- | ----------------------------- | ------------------- |
| **API REST**      | http://localhost:8080         | -                   |
| **Swagger UI**    | http://localhost:8080/swagger | -                   |
| **MongoDB**       | localhost:27017               | admin / password123 |
| **Mongo Express** | http://localhost:8089         | admin / pass123     |

### Comandos Útiles de Docker

```bash
# Ver logs de todos los servicios
docker-compose logs -f

# Ver logs de un servicio específico
docker-compose logs -f api

# Detener los servicios
docker-compose down

# Detener y eliminar volúmenes (borra la base de datos)
docker-compose down -v

# Reiniciar un servicio específico
docker-compose restart api

# Reconstruir y reiniciar
docker-compose up --build
```

### Estructura del docker-compose.yml

```yaml
services:
  api: # Aplicación .NET
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "8080:8080" # Puerto HTTP
      - "8081:8081" # Puerto HTTPS
    depends_on:
      - mongodb # Espera a que MongoDB esté listo
    environment:
      - ASPNETCORE_ENVIRONMENT=Development

  mongodb: # Base de datos
    image: mongo:latest
    ports:
      - "27017:27017"
    environment:
      - MONGO_INITDB_ROOT_USERNAME=admin
      - MONGO_INITDB_ROOT_PASSWORD=password123
    volumes:
      - mongodb_data:/data/db # Persistencia de datos

  mongo-express: # Interfaz web para MongoDB
    image: mongo-express:latest
    ports:
      - "8089:8081"
    environment:
      - ME_CONFIG_MONGODB_ADMINUSERNAME=admin
      - ME_CONFIG_MONGODB_ADMINPASSWORD=password123
      - ME_CONFIG_MONGODB_SERVER=mongodb
    depends_on:
      - mongodb
```

---

## 🧪 Testing y Cobertura

El proyecto cuenta con **241 tests unitarios** con una cobertura del **~65%** (100% en casos de uso del dominio).

### Ejecutar Todos los Tests

```bash
dotnet test
```

### Ejecutar Tests de un Módulo Específico

```bash
# Tests del módulo Properties
dotnet test --filter "FullyQualifiedName~Properties"

# Tests del módulo Images
dotnet test --filter "FullyQualifiedName~Images"

# Tests de Common
dotnet test --filter "FullyQualifiedName~Common"
```

### Generar Reporte de Cobertura

#### Paso 1: Ejecutar Tests con Cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

Este comando genera el archivo `coverage.opencover.xml` en la raíz del proyecto.

#### Paso 2: Generar Reporte HTML

```bash
reportgenerator "-reports:coverage.opencover.xml" "-targetdir:coverage-report" -reporttypes:html
```

#### Paso 3: Abrir el Reporte

El reporte se genera en la carpeta `coverage-report/`. Abre el archivo `index.html` en tu navegador:

```bash
# Windows
start coverage-report/index.html

# Linux/Mac
open coverage-report/index.html
```

### Estadísticas de Tests

| Módulo               | Tests   | Cobertura        |
| -------------------- | ------- | ---------------- |
| **Properties**       | 61      | 100% (use cases) |
| **Images**           | 62      | 100% (use cases) |
| **Properties Trace** | 59      | 100% (use cases) |
| **Seeds**            | 40      | 100% (use cases) |
| **Common**           | 43      | 100%             |
| **Middleware**       | 16      | 100%             |
| **TOTAL**            | **241** | **~65%**         |

### Tecnologías de Testing

- **NUnit**: Framework de testing
- **Moq**: Mocking de dependencias
- **FluentAssertions**: Aserciones expresivas
- **Coverlet**: Recolección de cobertura
- **ReportGenerator**: Generación de reportes HTML

### Patrón de Tests: AAA (Arrange-Act-Assert)

Todos los tests siguen el patrón AAA:

```csharp
[Test]
public void Save_WithValidProperty_ShouldReturnSuccess()
{
    // Arrange - Preparar datos y mocks
    var property = new Property(...);
    var mockGateway = new Mock<IPropertyGateway>();

    // Act - Ejecutar el método bajo prueba
    var result = _useCase.Execute(property);

    // Assert - Verificar el resultado
    result.Should().NotBeNull();
    result.Should().BeOfType<Property>();
}
```

Para más detalles sobre la estructura de tests, consulta [ESTRUCTURA_TESTS.md](ESTRUCTURA_TESTS.md).

---

## 🌐 API Endpoints

### Properties (Propiedades)

| Método | Endpoint             | Descripción                                              |
| ------ | -------------------- | -------------------------------------------------------- |
| GET    | `/api/Property`      | Obtener todas las propiedades (con paginación y filtros) |
| GET    | `/api/Property/{id}` | Obtener una propiedad por ID                             |
| POST   | `/api/Property`      | Crear una nueva propiedad                                |
| PUT    | `/api/Property/{id}` | Actualizar una propiedad existente                       |
| DELETE | `/api/Property/{id}` | Eliminar una propiedad                                   |

#### Ejemplo de Filtros y Paginación

```http
GET /api/Property?pageNumber=1&pageSize=10&minPrice=100000000&maxPrice=500000000&name=Casa
```

**Parámetros de filtro disponibles:**

- `pageNumber`: Número de página (default: 1)
- `pageSize`: Elementos por página (default: 10, máximo: 100)
- `name`: Nombre de la propiedad (búsqueda parcial)
- `address`: Dirección (búsqueda parcial)
- `minPrice`: Precio mínimo
- `maxPrice`: Precio máximo
- `minYear`: Año de construcción mínimo
- `maxYear`: Año de construcción máximo
- `codeInternal`: Código interno (búsqueda parcial)
- `sortBy`: Campo de ordenamiento (default: "Name")
- `sortDirection`: Dirección del ordenamiento - "asc" o "desc" (default: "asc")

### Property Traces (Trazabilidad)

| Método | Endpoint                  | Descripción                           |
| ------ | ------------------------- | ------------------------------------- |
| GET    | `/api/PropertyTrace/{id}` | Obtener trazabilidad de una propiedad |
| POST   | `/api/PropertyTrace`      | Crear registro de trazabilidad        |
| PUT    | `/api/PropertyTrace/{id}` | Actualizar registro de trazabilidad   |
| DELETE | `/api/PropertyTrace/{id}` | Eliminar registro de trazabilidad     |

### Seeds (Generación de Datos de Prueba)

| Método | Endpoint    | Descripción                               |
| ------ | ----------- | ----------------------------------------- |
| POST   | `/api/Seed` | Generar propiedades de prueba (máx. 1000) |

**Ejemplo de uso:**

```json
POST /api/Seed
{
  "count": 50
}
```

**Respuesta:**

```json
{
  "status": "success",
  "data": {
    "propertiesCreated": 50,
    "message": "50 properties generated successfully"
  }
}
```

### Formato de Respuesta Estándar

Todas las respuestas siguen el formato `ApiResponse<T>`:

```json
{
  "status": "success",
  "data": { ... },
  "message": "Operation completed successfully",
  "errors": null
}
```

Para respuestas paginadas:

```json
{
  "status": "success",
  "data": {
    "items": [ ... ],
    "totalCount": 100,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 10
  },
  "message": "Properties retrieved successfully",
  "errors": null
}
```

---

## 🛠️ Tecnologías Utilizadas

### Backend

- **.NET 8.0**: Framework principal
- **ASP.NET Core**: Web API
- **MongoDB.Driver 3.5.0**: Cliente de MongoDB
- **AutoMapper 12.0.1**: Mapeo de objetos
- **Newtonsoft.Json 13.0.4**: Serialización JSON
- **Swashbuckle.AspNetCore 6.6.2**: Documentación Swagger/OpenAPI

### Testing

- **NUnit 4.2.2**: Framework de testing
- **Moq 4.20.70**: Librería de mocking
- **FluentAssertions 6.12.0**: Aserciones fluidas
- **Coverlet 6.0.2**: Cobertura de código
- **ReportGenerator**: Reportes de cobertura

### Base de Datos

- **MongoDB**: Base de datos NoSQL
- **Mongo Express**: Interfaz web de administración

### DevOps

- **Docker**: Containerización
- **Docker Compose**: Orquestación de contenedores

---

## 📝 Características Principales

### ✅ Arquitectura Hexagonal

- Separación clara de responsabilidades
- Dominio independiente de frameworks
- Fácilmente testeable y mantenible

### ✅ Paginación y Filtros Avanzados

- Paginación eficiente en todas las consultas
- Múltiples filtros combinables
- Optimización de queries a MongoDB

### ✅ Manejo de Errores Centralizado

- Middleware de excepciones global
- Respuestas consistentes
- Logging de errores

### ✅ Testing Completo

- 182 tests unitarios
- Cobertura del 100% en casos de uso
- Patrón AAA consistente

### ✅ Documentación API

- Swagger/OpenAPI integrado
- Ejemplos de uso
- Esquemas de datos documentados

### ✅ Containerización

- Docker y Docker Compose
- Fácil despliegue
- Entorno reproducible

---

## 📖 Documentación Adicional

- **[ESTRUCTURA_TESTS.md](ESTRUCTURA_TESTS.md)**: Documentación completa de la estructura de tests
- **[PAGINACION_Y_FILTROS.md](PAGINACION_Y_FILTROS.md)**: Guía detallada de paginación y filtros
- **[Seeds Module Documentation](technical-test-backend/Seeds-module/README.md)**: Documentación del módulo de generación de datos

---

## 📄 Licencia

Este proyecto es parte de una prueba técnica.

---

## 👨‍💻 Autor

Desarrollado como parte de una prueba técnica por Yan Hernandez para demostrar conocimientos en:

- Arquitectura Hexagonal / Clean Architecture
- .NET 8 y ASP.NET Core
- MongoDB
- Testing Unitario
- Docker y Containerización
- Buenas prácticas de desarrollo

**¡Gracias por revisar este proyecto!** 🚀
