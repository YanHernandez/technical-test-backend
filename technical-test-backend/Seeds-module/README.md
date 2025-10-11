# Módulo de Seeds

Este módulo proporciona funcionalidad para generar datos fake de propiedades para pruebas y desarrollo.

## Arquitectura

El módulo sigue la arquitectura limpia con 3 capas:

### 1. **Capa de Dominio** (`domain/`)
- **entities/**: Define las entidades `SeedRequest` y `SeedResponse`
- **gateway/**: Define el contrato abstracto `SeedGateway`
- **usecases/**: Implementa `SeedGenerateUseCase` con validaciones
- **constants/**: Contiene 10 descripciones reutilizables de ~250 palabras cada una

### 2. **Capa de Aplicación** (`aplication/`)
- **Controllers/**: `SeedController` expone el endpoint POST `/Seed/generate`
- **Dto/**: DTOs para request y response
- **Mappings/**: Perfiles de AutoMapper

### 3. **Capa de Infraestructura** (`infraestructure/`)
- **services/**: `SeedService` implementa la lógica de generación usando Bogus

## Endpoint

### POST `/Seed/generate`

Genera propiedades fake con datos coherentes.

**Request Body (opcional):**
```json
{
  "count": 30
}
```

Si no se envía body, se crean 30 propiedades por defecto.

**Response:**
```json
{
  "success": true,
  "data": {
    "propertiesCreated": 30,
    "message": "Successfully created 30 properties"
  },
  "message": "Created",
  "statusCode": 201
}
```

## Características

- ✅ Usa la librería **Bogus** para generar datos fake coherentes
- ✅ Genera nombres, direcciones, precios, códigos internos, años, etc.
- ✅ Incluye 10 descripciones predefinidas de ~250 palabras que se reutilizan aleatoriamente
- ✅ Crea propietarios (owners) con datos fake
- ✅ Validación: mínimo 1, máximo 1000 propiedades
- ✅ Logging de progreso cada 10 propiedades
- ✅ Manejo de errores con reporte detallado

## Datos Generados

Cada propiedad incluye:
- **Name**: Nombre de compañía + número de edificio
- **Address**: Dirección completa generada
- **Price**: Entre $50,000 y $5,000,000
- **CodeInternal**: Código único formato "PROP-XXXXXXXX"
- **Description**: Una de las 10 descripciones predefinidas (~250 palabras)
- **Year**: Entre 1950 y año actual
- **SqFt**: Entre 500 y 10,000 pies cuadrados
- **Owner**: Con nombre, dirección y fecha de nacimiento

## Uso

```bash
# Crear 30 propiedades (por defecto)
POST /Seed/generate

# Crear cantidad específica
POST /Seed/generate
Content-Type: application/json

{
  "count": 50
}
```

## Dependencias

- **Bogus**: Generación de datos fake
- **Module.Properties**: Para crear las propiedades usando `PropertySaveUseCase`
