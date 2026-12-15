# Condiciones de aprobación del práctico final 2025

Se indica en este documento el subconjunto de funcionalidades y las características particulares que deberá tener el trabajo práctico final para la aprobación de la materia. Estas condiciones modifican el documento de requerimientos, por lo que se deberán considerar ambos para realizar el desarrollo.

## Funcionalidades de Backend

Las siguientes operaciones del sistema deberán ser desarrolladas a nivel backend

### 1. Gestión de usuarios

- 1.1. Registrar un nuevo usuario.
- 1.2. Iniciar sesión con usuario y contraseña.
- 1.3. Actualizar datos de perfil (nombre, email, foto, preferencias).
- 1.4. Cambiar contraseña.
- 1.5. Eliminar la propia cuenta.
- 1.6. Consultar perfil público de otros usuarios.

### 3. Destinos turísticos (GeoDB Cities API)

- 3.1. Buscar ciudades por nombre.
- 3.2. Buscar ciudades filtrando por país, región o población mínima.
- 3.3. Obtener información detallada de una ciudad.
- 3.5. Guardar destinos en la base interna de la app.

### 4. Experiencias de viaje

- 4.1. Crear una nueva experiencia en un destino.
- 4.2. Editar una experiencia propia.
- 4.3. Eliminar una experiencia propia.
- 4.4. Consultar experiencias de otros usuarios en un destino.
- 4.5. Filtrar experiencias por valoración (positiva / negativa / neutral).
- 4.6. Buscar experiencias por palabras clave (ej. “gastronomía”, “seguridad”).

### 5. Calificaciones y reseñas

- 5.1. Calificar un destino (1 a 5 estrellas).
- 5.2. Agregar comentario junto con la calificación.
- 5.3. Editar o eliminar calificación propia.
- 5.4. Consultar promedio de calificaciones de un destino.
- 5.5. Listar comentarios de un destino.

### 6. Favoritos y viajes planeados

- 6.1. Agregar destino a lista de favoritos.
- 6.2. Eliminar destino de favoritos.
- 6.3. Consultar lista personal de favoritos.

### 7. Notificaciones

- 7.2. Notificar sobre cambios relevantes en destinos (ej. eventos).
- 7.4. Marcar notificaciones como leídas/no leídas.

### 8. Administración y monitoreo (solo Admin)

- 8.1. Consultar métricas de uso de la API externa.

Todos los métodos de backend deberán tener pruebas unitarias y/o de integración.

## Funcionalidades de Frontend

Las siguientes operaciones del sistema deberán ser desarrolladas a nivel frontend

### 1. Gestión de usuarios

- 1.1. Registrar un nuevo usuario.
- 1.2. Iniciar sesión con usuario y contraseña.
- 1.3. Actualizar datos de perfil (nombre, email, foto, preferencias).
- 1.4. Cambiar contraseña.
- 1.5. Eliminar la propia cuenta.
- 1.6. Consultar perfil público de otros usuarios.

### 3. Destinos turísticos (GeoDB Cities API)

- 3.1. Buscar ciudades por nombre.
- 3.2. Buscar ciudades filtrando por país, región o población mínima.
- 3.3. Obtener información detallada de una ciudad.
- 3.4. Listar ciudades/destinos populares.
- 3.5. Guardar destinos en la base interna de la app.

### 5. Calificaciones y reseñas

- 5.1. Calificar un destino (1 a 5 estrellas).
- 5.2. Agregar comentario junto con la calificación.
- 5.3. Editar o eliminar calificación propia.
- 5.4. Consultar promedio de calificaciones de un destino.
- 5.5. Listar comentarios de un destino.

## Condiciones para regularizar la materia

Para regularizar la materia se deberán tener entregados y aprobados los trabajos prácticos (TP1-TP8) antes de que finalice la semana de recuperación de la materia (2025-11-28).

## Condiciones para promocionar la materia

Para aprobar la materia se debe implementar la totalidad de los métodos descriptos en este documento tanto de frontend como de backend.

Para realizar la presentación se debe
- Realizar un pull request a la rama prod del repositorio de Github del grupo
- Solicitar la preaprobación del cuerpo docente que habilita a definir una fecha para la defensa.
- Realizar la defensa grupal del TP y aprobarla antes del 2026-02-09.

## Condiciones para aprobar la materia habiendo regularizado

Para aprobar la materia habiendo previamente regularizado la misma, el grupo debe anotar en una mesa final de la materia y defender el trabajo con las mismas condiciones que las indicadas en la promoción.
