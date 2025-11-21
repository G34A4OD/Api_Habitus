# 🔗 Configuración de Somee

## 📍 URL de tu API en Somee

La URL de tu API en Somee generalmente sigue este formato:
```
https://[nombre-tu-proyecto].somee.com
```

**Para encontrar tu URL exacta:**
1. Inicia sesión en [Somee.com](https://somee.com)
2. Ve a "My Sites" o "Mis Sitios"
3. Busca tu proyecto "Api_Habitus" o el nombre que le diste
4. La URL aparecerá allí

**Ejemplo de URL:**
```
https://apihabitus.somee.com
```

## 🔧 Configuración para Postman

### Base URL
```
https://[tu-proyecto].somee.com/api/v1
```

### Endpoints completos para probar:

#### 1. Obtener todos los hábitos
```
GET https://[tu-proyecto].somee.com/api/v1/habits
```

#### 2. Obtener un hábito por ID
```
GET https://[tu-proyecto].somee.com/api/v1/habits/1
```

#### 3. Crear un nuevo hábito
```
POST https://[tu-proyecto].somee.com/api/v1/habits
Content-Type: application/json

{
  "title": "Leer 30 minutos",
  "goal": "Leer al menos 30 minutos al día",
  "category": "educación",
  "type": "READ_BOOK",
  "completed": false,
  "points": 10,
  "targetValue": 30.0,
  "targetUnit": "minutos",
  "pagesPerDay": 10
}
```

#### 4. Actualizar un hábito
```
PUT https://[tu-proyecto].somee.com/api/v1/habits/1
Content-Type: application/json

{
  "id": 1,
  "title": "Leer 45 minutos",
  "goal": "Leer al menos 45 minutos al día",
  "category": "educación",
  "type": "READ_BOOK",
  "completed": false,
  "points": 15,
  "targetValue": 45.0,
  "targetUnit": "minutos",
  "pagesPerDay": 15
}
```

#### 5. Eliminar un hábito
```
DELETE https://[tu-proyecto].somee.com/api/v1/habits/1
```

#### 6. Sincronizar múltiples hábitos
```
POST https://[tu-proyecto].somee.com/api/v1/habits/sync
Content-Type: application/json

[
  {
    "id": 0,
    "title": "Ejercicio",
    "goal": "Goal: movimiento detectado",
    "category": "salud",
    "type": "EXERCISE",
    "completed": false,
    "points": 10
  }
]
```

## 📱 Configuración para App Móvil

Actualizar en `HabitApiClient.java`:
```java
private static final String BASE_URL = "https://[tu-proyecto].somee.com/api/v1/";
```

## ⚠️ Notas Importantes

1. **HTTPS**: Somee usa HTTPS por defecto, asegúrate de usar `https://` en la URL
2. **CORS**: Ya está configurado para permitir llamadas desde cualquier origen
3. **Base de Datos**: La connection string ya está configurada en `appsettings.json`
4. **Swagger**: Puedes acceder a la documentación en: `https://[tu-proyecto].somee.com`

## 🔍 Verificar que la API está funcionando

1. Abre tu navegador y ve a: `https://[tu-proyecto].somee.com`
2. Deberías ver la página de Swagger si está en modo desarrollo
3. O prueba directamente: `https://[tu-proyecto].somee.com/api/v1/habits`

