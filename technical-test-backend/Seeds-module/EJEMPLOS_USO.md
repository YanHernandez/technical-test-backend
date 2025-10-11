# Ejemplos de Uso del Endpoint de Seeds

## 🚀 Endpoint

```
POST /Seed/generate
```

## 📋 Ejemplo 1: Crear 30 propiedades (por defecto)

### Request
```bash
curl -X POST http://localhost:5000/Seed/generate \
  -H "Content-Type: application/json"
```

### Response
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

## 📋 Ejemplo 2: Crear cantidad específica (50 propiedades)

### Request
```bash
curl -X POST http://localhost:5000/Seed/generate \
  -H "Content-Type: application/json" \
  -d '{
    "count": 50
  }'
```

### Response
```json
{
  "success": true,
  "data": {
    "propertiesCreated": 50,
    "message": "Successfully created 50 properties"
  },
  "message": "Created",
  "statusCode": 201
}
```

## 📋 Ejemplo 3: PowerShell

```powershell
# Crear 30 propiedades (por defecto)
Invoke-RestMethod -Uri "http://localhost:5000/Seed/generate" -Method Post

# Crear 100 propiedades
$body = @{ count = 100 } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/Seed/generate" -Method Post -Body $body -ContentType "application/json"
```

## 📋 Ejemplo 4: JavaScript/Fetch

```javascript
// Crear 30 propiedades (por defecto)
fetch('http://localhost:5000/Seed/generate', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  }
})
.then(response => response.json())
.then(data => console.log(data));

// Crear 75 propiedades
fetch('http://localhost:5000/Seed/generate', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({ count: 75 })
})
.then(response => response.json())
.then(data => console.log(data));
```

## 📋 Ejemplo 5: Postman

### Configuración
- **Method**: POST
- **URL**: `http://localhost:5000/Seed/generate`
- **Headers**: 
  - `Content-Type: application/json`
- **Body** (raw JSON):
```json
{
  "count": 30
}
```

## ⚠️ Validaciones

### Error: Count menor a 1
```json
{
  "count": 0
}
```
**Response**: Error 400 - "Count must be greater than 0"

### Error: Count mayor a 1000
```json
{
  "count": 1500
}
```
**Response**: Error 400 - "Count cannot exceed 1000 properties"

## 📊 Datos Generados

Cada propiedad incluye:
- **Name**: "Acme Corp 123"
- **Address**: "123 Main Street, Springfield, IL 62701"
- **Price**: $1,234,567.89
- **CodeInternal**: "PROP-A1B2C3D4"
- **Description**: Texto de ~250 palabras (una de 10 descripciones predefinidas)
- **Year**: 1985
- **SqFt**: 2,500.50
- **Owner**:
  - Name: "John Doe"
  - Address: "456 Oak Avenue, Chicago, IL 60601"
  - Birthday: "1975-05-15"

## 🔍 Verificar Propiedades Creadas

Después de ejecutar el seed, puedes verificar las propiedades creadas:

```bash
# Obtener todas las propiedades
curl -X GET http://localhost:5000/Property

# Obtener con paginación
curl -X GET "http://localhost:5000/Property?pageNumber=1&pageSize=10"
```

## 💡 Casos de Uso

1. **Desarrollo Local**: Crear datos de prueba rápidamente
2. **Testing**: Generar datasets para pruebas automatizadas
3. **Demos**: Poblar la base de datos para demostraciones
4. **QA**: Crear escenarios de prueba con datos realistas
