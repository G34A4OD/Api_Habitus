# API Habitus+

API REST para la gestión de hábitos con sincronización móvil.

## 📋 Estructura del Proyecto

```
Api_Habitus/
├── Controllers/
│   └── HabitController.cs          # Endpoints CRUD de hábitos
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs  # Manejo global de excepciones
├── Modelos/
│   ├── Data/
│   │   ├── ApiContext.cs           # DbContext de Entity Framework
│   │   ├── Habit.cs                # Modelo de datos Habit
│   │   └── Score.cs                # Modelo de datos Score
│   └── DTO/
│       ├── HabitDto.cs             # DTO para transferencia de datos
│       └── HabitsResponseDto.cs    # DTO para respuestas de lista
├── Program.cs                      # Configuración principal
├── appsettings.json                # Configuración (connection string, JWT)
└── Api_Habitus.http                # Archivo de pruebas HTTP
```

## 🚀 Configuración Inicial

### 1. Base de Datos

1. Crear la base de datos en SQL Server:
```sql
CREATE DATABASE HabitusDB;
```

2. Actualizar la cadena de conexión en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "conn": "Data Source=TU_SERVIDOR;Initial Catalog=HabitusDB;Integrated Security=True;TrustServerCertificate=True"
  }
}
```

### 2. Migraciones de Entity Framework

Ejecutar en la terminal desde la carpeta del proyecto:

```bash
# Crear migración inicial
dotnet ef migrations add InitialCreate

# Aplicar migraciones a la base de datos
dotnet ef database update
```

### 3. Ejecutar la API

```bash
dotnet run
```

La API estará disponible en:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`
- Swagger UI: `https://localhost:7000` (en desarrollo)

## 📡 Endpoints Disponibles

### GET `/api/v1/habits`
Obtiene todos los hábitos.

**Respuesta:**
```json
{
  "success": true,
  "message": "Hábitos obtenidos correctamente",
  "habits": [
    {
      "id": 1,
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
  ],
  "count": 1
}
```

### GET `/api/v1/habits/{id}`
Obtiene un hábito por su ID.

### POST `/api/v1/habits`
Crea un nuevo hábito.

**Body:**
```json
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

### PUT `/api/v1/habits/{id}`
Actualiza un hábito existente.

### DELETE `/api/v1/habits/{id}`
Elimina un hábito.

### POST `/api/v1/habits/sync`
Sincroniza múltiples hábitos (útil para sincronización batch desde la app móvil).

**Body:**
```json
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

## 🔗 Integración con App Móvil

### Configurar URL en la App Android

En `HabitApiClient.java`, actualizar la URL base:

```java
// Para emulador Android
private static final String BASE_URL = "http://10.0.2.2:5000/api/v1/";

// Para dispositivo físico (usar IP de tu PC)
private static final String BASE_URL = "http://192.168.1.100:5000/api/v1/";
```

### Tipos de Hábitos Soportados

- `EXERCISE` - Ejercicio (acelerómetro)
- `WALK` - Caminar (GPS)
- `READ` - Leer (cámara + ML Kit)
- `DEMO` - Manual (tocar para completar)
- `READ_BOOK` - Leer X páginas al día
- `VITAMINS` - Tomar vitaminas
- `MEDITATE` - Meditar
- `JOURNALING` - Journaling
- `GYM` - Ir al gym
- `WATER` - Beber agua
- `COLD_SHOWER` - Ducha fría
- `ENGLISH` - Practicar inglés
- `CODING` - Practicar coding

## 🛠️ Tecnologías Utilizadas

- **.NET 8.0** - Framework
- **Entity Framework Core** - ORM
- **SQL Server** - Base de datos
- **Swagger/OpenAPI** - Documentación
- **JWT Bearer** - Autenticación (preparado para futuro)
- **CORS** - Configurado para permitir llamadas desde la app móvil

## 📝 Notas

- La API está configurada para aceptar llamadas desde cualquier origen (CORS `*`). En producción, especificar los orígenes permitidos.
- JWT está configurado pero no es obligatorio actualmente. Se puede activar cuando se implemente autenticación.
- Los índices en la base de datos están configurados para mejorar el rendimiento de las consultas.

## 🔒 Seguridad

- En producción, cambiar la clave JWT en `appsettings.json`.
- Configurar CORS para permitir solo orígenes específicos.
- Implementar autenticación JWT cuando sea necesario.

