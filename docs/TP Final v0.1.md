# Desarrollo de Software
**2025**
## Trabajo Práctico
**Versión 0.1**

### **Tema:** Plataforma de Búsqueda y Seguimiento de Destinos Turísticos
**Framework:** ABP.IO (arquitectura modular, soporte DDD).
**Backend:** ASP.NET Core + Entity Framework Core + SQL Server.
**Frontend:** Angular (generado desde ABP).
**Patrón:** DDD (Domain-Driven Design).
**API de datos geográficos externa:** GeoDB Cities o similar.
**API de eventos externa:** TicketMaster o similar.

## Descripción del Proyecto

Se debe desarrollar una aplicación web modular, basada en la plataforma ABP.IO, que permita a los usuarios buscar ciudades y destinos turísticos a través de una API externa, y mantener listas personalizadas de lugares de interés. La solución debe implementar una arquitectura multicapa orientada a DDD, utilizando las herramientas propias del framework ABP.IO (aplicación modular, Unit of Work, Repositorios, Application Services, Interfaces generadas).

## Objetivos del Trabajo

- Implementar una aplicación orientada a servicios, modular y segura, que permita la búsqueda, gestión y notificación de destinos turísticos.
- Aplicar los principios de DDD y arquitectura en capas usando ABP.IO.
- Desarrollar interfaces web dinámicas con Angular, integradas con el backend.
- Asegurar la aplicación mediante autenticación, autorización y buenas prácticas.
- Implementar pruebas unitarias en la capa de dominio y aplicación.
- Lograr persistencia escalable usando Entity Framework Core sobre SQL Server.

## Flujo General del Sistema

### 1. Autenticación y Autorización:

- Ingreso mediante usuario y contraseña.
- Roles: Administrador y Usuario común.
- Admin gestiona usuarios, accede a métricas.

### 2. Búsqueda de Destinos:

- Buscar ciudades y puntos turísticos por nombre o país utilizando la API de datos geográficos
- Visualizar detalles: nombre, país, población, coordenadas, foto.

### 3. Gestión de Favoritos (Lista de Seguimiento):

- Los usuarios podrán agregar destinos turísticos a su lista.
- Podrán recibir notificaciones (en pantalla y por correo) ante cambios en información importante del destino (por ejemplo, eventos destacados, actualización de datos, etc.).

### 4. Notificaciones:

- Área en pantalla principal para mostrar novedades recientes
- Opción de recibir notificaciones por email (configurable por usuario).

### 5. Panel del Administrador:

- Métricas de uso:
  - Cantidad de búsquedas realizadas.
  - Ciudades más consultadas.
  - Tiempos promedio de respuesta de la API externa.
- Acceso al log del sistema (para diagnóstico de errores).

## Requerimientos Funcionales

### 1. Gestión de Usuarios

- Registro de usuarios:
  - El sistema debe permitir que el administrador cree nuevos usuarios indicando:
    - Nombre de usuario (único).
    - Nombre completo.
    - Correo electrónico (validación requerida).
    - Rol asignado (Administrador o Usuario).
    - Foto de perfil opcional (subida al sistema).
  - Los usuarios no pueden auto-registrarse, solo el administrador los da de alta.
- Edición y eliminación:
  - El administrador podrá modificar datos del usuario (excepto el nombre de usuario) y eliminarlo si es necesario.
  - El usuario común podrá modificar solo sus datos (nombre completo, foto, preferencias de notificación).
- Preferencias de notificación:
  - Cada usuario podrá elegir:
    - Recibir notificaciones en pantalla, por email, o ambas.
    - Configurar si desea recibir notificaciones inmediatas o un resumen semanal.
- Roles y permisos:
  - Administrador: Gestión completa del sistema, incluyendo monitoreo y gestión de usuarios.
  - Usuario común: Puede buscar destinos, gestionar su lista y recibir notificaciones.

### 2. Autenticación y Autorización

- Ingreso al sistema:
  - Autenticación mediante usuario y contraseña.
  - Integración con ABP.IO Identity Management.
- Autorización:
  - Se debe aplicar control de acceso basado en roles (RBAC).
  - Las funcionalidades administrativas deben estar protegidas.

### 3. Búsqueda de Destinos Turísticos

- Consulta por API de datos geográficos externa:
  - El usuario podrá buscar destinos turísticos ingresando:
    - Nombre parcial o completo del destino.
    - País o región opcional.
  - El sistema debe realizar la consulta a la API externa y mostrar resultados con:
    - Nombre del destino.
    - País.
    - Población.
    - Coordenadas (latitud/longitud).
    - Imagen representativa (si la API lo provee o desde repositorio interno).
- Persistencia opcional en la base de datos:
  - Si el usuario decide guardar un destino, el sistema almacenará:
    - Nombre, país, población, coordenadas, foto y última fecha de actualización.
  - Los datos se guardan en la base interna para uso posterior, evitando depender solo de la API.

### 4. Gestión de Lista de Seguimiento

- Agregar destino a la lista:
  - El usuario podrá seleccionar un destino y añadirlo a su lista de seguimiento.
- Eliminar destino:
  - Podrá eliminar cualquier destino previamente agregado.
- Ver lista personal:
  - Mostrar todos los destinos agregados con información básica y fecha de última actualización.
- Notificación de cambios relevantes:
  - El sistema verificará periódicamente (ej: una vez por día):
    - Actualizaciones en datos relevantes del destino (p.ej., población, nombre, región).
    - Eventos importantes ( según API de eventos).
  - Si hay cambios, se notificará al usuario según su preferencia (pantalla/email).

### 5. Notificaciones

- Área en pantalla principal:
  - Mostrar notificaciones no leídas de la última semana en un panel dedicado.
  - Permitir marcar notificaciones como “leídas”.
- Notificación por email:
  - Si el usuario habilita esta opción, enviará un correo con:
    - Título del destino.
    - Cambio detectado (ej.: “Hay un recital en Paris”).
    - Fecha y hora de la actualización.
- Historial de notificaciones:
  - Mantener histórico por usuario (mínimo de 30 días).
- Configuración por usuario:
  - Activar/desactivar notificación por email.
  - Elegir frecuencia: inmediata o resumen semanal.

### 6. Calificación y Comentarios de Destinos

- Calificación:
  - Cada usuario podrá puntuar un destino de 1 a 5 estrellas.
- Comentarios privados:
  - Opción para escribir comentarios asociados a la calificación.
- Gestión:
  - El usuario podrá editar o eliminar sus calificaciones y comentarios.
- Privacidad:
  - Las calificaciones y comentarios solo son visibles para el usuario que los creó.

### 7. Panel de Administración y Monitoreo

- Dashboard del Administrador:
  - Estadísticas de uso:
    - Total de búsquedas realizadas.
    - Destinos más consultados.
    - Cantidad de destinos guardados por los usuarios.
  - Métricas de API externa:
    - Cantidad de llamadas.
    - Tiempos promedio de respuesta.
    - Cantidad de errores.
- Gestión de Logs:
  - Bitácora con:
    - Fallos de comunicación con la API externa.
    - Errores internos de la aplicación.
- Exportación de métricas:
  - Posibilidad de exportar estadísticas en formato CSV o PDF.

### 8. Auditoría

- Registro de actividad del usuario:
  - Alta/baja de destinos en listas.
  - Calificaciones y comentarios.
- Auditoría de acciones críticas:
  - Alta y eliminación de usuarios.
  - Cambios en roles.

### 9. Seguridad

- Protección de datos sensibles:
  - Hash de contraseñas (Identity Management).
- Validación de entrada:
  - Evitar inyección SQL y XSS.
- Protección CSRF:
  - Habilitada en Angular y ABP por defecto.
- Logs de acceso:
  - Registrar intentos fallidos de inicio de sesión.

## Requerimientos No Funcionales

- Arquitectura: Basada en ABP.IO y principios DDD.
- Seguridad: Autenticación y autorización usando Identity Server (ABP).
- Persistencia: Base de datos SQL Server con EF Core.
- Pruebas: Unitarias en capa de dominio y servicios de aplicación.
- Escalabilidad: Preparado para agregar nuevos proveedores de API y nuevos métodos de notificación.

## Entregables

- Código fuente completo (ABP solution con backend y frontend Angular).
- Diagrama de clases y arquitectura (UML).
- Script de creación de la base de datos.
- Manual de usuario.
- Documento técnico explicando la arquitectura y diseño DDD.
- Pruebas unitarias (mínimo capa de dominio y aplicación).
- Logs de auditoría y monitoreo.

## Evaluación

- Correcta aplicación de ABP.IO y DDD.
- Calidad del código (patrones, buenas prácticas).
- Implementación funcional completa.
- Correcto uso de Angular en la interfaz.
- Implementación de pruebas unitarias.
- Seguridad y manejo de excepciones.
