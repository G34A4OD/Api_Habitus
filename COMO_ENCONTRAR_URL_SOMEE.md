# 🔍 Cómo Encontrar tu URL de Somee

## Pasos para encontrar tu URL:

### 1. Iniciar Sesión en Somee
- Ve a [https://somee.com](https://somee.com)
- Inicia sesión con tu cuenta

### 2. Ir a "My Sites" o "Mis Sitios"
- En el panel de control, busca la sección "My Sites" o "Mis Sitios"
- O busca "Sites" en el menú

### 3. Buscar tu Proyecto
- Busca el proyecto "Api_Habitus" o el nombre que le diste al subirlo
- Haz clic en el proyecto

### 4. Ver la URL
- La URL aparecerá en la información del sitio
- Generalmente tiene el formato: `https://[nombre-proyecto].somee.com`

## 📝 Ejemplo de URLs comunes:

- `https://apihabitus.somee.com`
- `https://habitusapi.somee.com`
- `https://api-habitus.somee.com`

## ⚠️ Importante:

1. **Usa HTTPS**: Somee siempre usa HTTPS, nunca HTTP
2. **No incluyas el puerto**: No necesitas especificar puerto (80 o 443)
3. **Ruta completa**: La ruta completa para la API es: `https://[tu-proyecto].somee.com/api/v1`

## 🧪 Probar la URL:

Una vez que tengas tu URL, prueba en el navegador:
```
https://[tu-proyecto].somee.com/api/v1/habits
```

Si funciona, deberías ver un JSON con la lista de hábitos (aunque esté vacía inicialmente).

## 📱 Para la App Móvil:

Una vez que tengas la URL, actualiza en `HabitApiClient.java`:
```java
private static final String BASE_URL = "https://[tu-proyecto].somee.com/api/v1/";
```

## 🔧 Para Postman:

1. Importa el archivo `Postman_Collection.json`
2. Edita la variable `baseUrl` y pon: `https://[tu-proyecto].somee.com/api/v1`
3. Ya puedes probar todos los endpoints

