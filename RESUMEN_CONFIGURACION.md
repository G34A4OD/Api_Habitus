# ✅ Resumen de Configuración - API Habitus+ en Somee

## 📋 Estado Actual

### ✅ Configurado Correctamente:

1. **appsettings.json** ✅
   - Connection string de Somee configurada
   - JWT configurado (opcional)
   - CORS configurado para permitir llamadas desde la app móvil

2. **Program.cs** ✅
   - CORS habilitado para `*` (permite llamadas desde cualquier origen)
   - Swagger configurado
   - Middleware de excepciones configurado

3. **Base de Datos** ✅
   - Migraciones ejecutadas
   - Tablas creadas en Somee

## 🔗 URL de tu API

**Para encontrar tu URL:**
1. Ve a [somee.com](https://somee.com) e inicia sesión
2. Ve a "My Sites" o "Mis Sitios"
3. Busca tu proyecto "Api_Habitus"
4. La URL será: `https://[nombre-proyecto].somee.com`

**Formato completo de la API:**
```
https://[tu-proyecto].somee.com/api/v1
```

## 🧪 Probar en Postman

### Opción 1: Importar Colección
1. Abre Postman
2. Click en "Import"
3. Selecciona el archivo `Postman_Collection.json`
4. Edita la variable `baseUrl` con tu URL real
5. Prueba los endpoints

### Opción 2: Probar Manualmente

**Base URL:** `https://[tu-proyecto].somee.com/api/v1`

**Ejemplo - Obtener todos los hábitos:**
```
GET https://[tu-proyecto].somee.com/api/v1/habits
```

**Ejemplo - Crear un hábito:**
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

## 📱 Configurar App Móvil

### Paso 1: Encontrar tu URL de Somee
Sigue los pasos en `COMO_ENCONTRAR_URL_SOMEE.md`

### Paso 2: Actualizar HabitApiClient.java

Abre el archivo:
```
PiHabitusplus/app/src/main/java/com/tuempresa/proyecto_01_11_25/api/HabitApiClient.java
```

Cambia la línea 27:
```java
// ANTES:
private static final String BASE_URL = "https://[tu-proyecto].somee.com/api/v1/";

// DESPUÉS (reemplaza [tu-proyecto] con tu URL real):
private static final String BASE_URL = "https://apihabitus.somee.com/api/v1/";
```

**Ejemplo si tu proyecto se llama "apihabitus":**
```java
private static final String BASE_URL = "https://apihabitus.somee.com/api/v1/";
```

### Paso 3: Verificar Permisos de Internet

El `AndroidManifest.xml` ya tiene el permiso de Internet:
```xml
<uses-permission android:name="android.permission.INTERNET"/>
```

✅ Ya está configurado, no necesitas hacer nada más.

## 🔍 Verificar que Funciona

### 1. Probar en el Navegador
Abre en tu navegador:
```
https://[tu-proyecto].somee.com/api/v1/habits
```

Deberías ver un JSON (aunque esté vacío inicialmente):
```json
{
  "success": true,
  "message": "Hábitos obtenidos correctamente",
  "habits": [],
  "count": 0
}
```

### 2. Probar en Postman
Usa la colección de Postman o prueba manualmente los endpoints.

### 3. Probar desde la App
Una vez actualizada la URL en `HabitApiClient.java`, ejecuta la app y prueba crear/obtener hábitos.

## ⚠️ Problemas Comunes

### Error: "Unable to resolve host"
- **Causa:** URL incorrecta o sin conexión a internet
- **Solución:** Verifica la URL y que el dispositivo tenga internet

### Error: "Connection refused"
- **Causa:** La API no está desplegada o la URL es incorrecta
- **Solución:** Verifica en Somee que el sitio esté activo

### Error: "SSL Handshake failed"
- **Causa:** Problema con certificado SSL
- **Solución:** Somee usa HTTPS válido, verifica que uses `https://` no `http://`

### Error: "CORS policy"
- **Causa:** CORS no configurado (pero ya está configurado)
- **Solución:** Ya está configurado en `Program.cs`, no debería pasar

## 📝 Checklist Final

- [ ] Encontré mi URL de Somee
- [ ] Probé la URL en el navegador
- [ ] Probé en Postman
- [ ] Actualicé `HabitApiClient.java` con la URL correcta
- [ ] Probé crear un hábito desde la app móvil
- [ ] Verifiqué que los datos se guardan en la base de datos

## 🎯 Próximos Pasos

1. **Encuentra tu URL** en Somee
2. **Actualiza** `HabitApiClient.java` con la URL real
3. **Prueba** en Postman primero
4. **Prueba** desde la app móvil
5. **Verifica** que los datos se sincronizan correctamente

## 📞 Endpoints Disponibles

- `GET /api/v1/habits` - Obtener todos los hábitos
- `GET /api/v1/habits/{id}` - Obtener un hábito
- `POST /api/v1/habits` - Crear un hábito
- `PUT /api/v1/habits/{id}` - Actualizar un hábito
- `DELETE /api/v1/habits/{id}` - Eliminar un hábito
- `POST /api/v1/habits/sync` - Sincronizar múltiples hábitos

¡Todo está listo! Solo necesitas encontrar tu URL de Somee y actualizarla en la app móvil.

