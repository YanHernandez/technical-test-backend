# Documentación Swagger del Endpoint de Seeds

## Endpoint Disponible

### POST /Seed/generate

**Descripción**: Genera propiedades fake para pruebas

**Tags**: Seed

**Request Body** (opcional):
```json
{
  "count": 30
}
```

**Parámetros**:
- `count` (integer, opcional): Número de propiedades a crear. Por defecto: 30. Rango: 1-1000

**Responses**:

#### 201 Created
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

**Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {
      "type": "boolean"
    },
    "data": {
      "type": "object",
      "properties": {
        "propertiesCreated": {
          "type": "integer",
          "format": "int32"
        },
        "message": {
          "type": "string"
        }
      }
    },
    "message": {
      "type": "string"
    },
    "statusCode": {
      "type": "integer",
      "format": "int32"
    }
  }
}
```

#### 400 Bad Request
```json
{
  "success": false,
  "data": null,
  "message": "Count must be greater than 0",
  "statusCode": 400
}
```

#### 500 Internal Server Error
```json
{
  "success": false,
  "data": null,
  "message": "Error generating properties",
  "statusCode": 500
}
```

## Modelos

### SeedRequestDto
```json
{
  "count": 30
}
```

**Propiedades**:
- `count` (integer): Número de propiedades a generar
  - Valor por defecto: 30
  - Mínimo: 1
  - Máximo: 1000

### SeedResponseDto
```json
{
  "propertiesCreated": 30,
  "message": "Successfully created 30 properties"
}
```

**Propiedades**:
- `propertiesCreated` (integer): Número de propiedades creadas exitosamente
- `message` (string): Mensaje descriptivo del resultado

## Ejemplo de Uso en Swagger UI

1. Navega a `/swagger` en tu navegador
2. Busca el endpoint `POST /Seed/generate`
3. Click en "Try it out"
4. Modifica el body (opcional):
   ```json
   {
     "count": 50
   }
   ```
5. Click en "Execute"
6. Revisa la respuesta en la sección "Response body"

## Notas

- Si no se envía body, se crean 30 propiedades por defecto
- El endpoint valida que el count esté entre 1 y 1000
- Las propiedades se crean con datos coherentes usando la librería Bogus
- Cada propiedad incluye un owner con datos fake
- Las descripciones son textos de ~250 palabras seleccionados de un pool de 10 descripciones predefinidas
