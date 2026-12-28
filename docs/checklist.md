# Backend

- [ ] **1\. Gestión de usuarios**
  - [x] ~~1.1. Registrar un nuevo usuario.~~
  - [x] ~~1.2. Iniciar sesión con usuario y contraseña.~~
  - [x] ~~1.3. Actualizar datos de perfil (nombre, email, foto, preferencias).~~
  - [x] ~~1.4. Cambiar contraseña.~~
  - [ ] 1.5. Eliminar la propia cuenta.
  - [ ] 1.6. Consultar perfil público de otros usuarios.
    - ABP cubre 1.1 (alta por Admin), 1.2 y 1.4; el auto-registro público quedó desactivado; 1.3 suma foto y preferencias propias; 1.5 y 1.6 no los da ABP por completo.
- [ ] **3\. Destinos turísticos (GeoDB Cities API)**
  - [x] ~~3.1. Buscar ciudades por nombre.~~
  - [x] ~~3.2. Buscar ciudades filtrando por país, región o población mínima.~~
  - [x] ~~3.3. Obtener información detallada de una ciudad.~~
  - [ ] 3.5. Guardar destinos en la base interna de la app.
    - Base parcial; falta flujo real de guardado, deduplicación y autorización.
- [ ] **4\. Experiencias de viaje**
  - [ ] 4.1. Crear una nueva experiencia en un destino.
  - [ ] 4.2. Editar una experiencia propia.
  - [ ] 4.3. Eliminar una experiencia propia.
  - [ ] 4.4. Consultar experiencias de otros usuarios en un destino.
  - [ ] 4.5. Filtrar experiencias por valoración (positiva / negativa / neutral).
  - [ ] 4.6. Buscar experiencias por palabras clave (ej. “gastronomía”, “seguridad”).
- [ ] **5\. Calificaciones y reseñas**
  - [ ] 5.1. Calificar un destino (1 a 5 estrellas).
    - Base existente; corregir la validación 1–5 (hoy acepta 0).
  - [ ] 5.2. Agregar comentario junto con la calificación.
  - [x] ~~5.3. Editar o eliminar calificación propia.~~
    - Revisar endpoints heredados y duplicados.
  - [ ] 5.4. Consultar promedio de calificaciones de un destino.
  - [ ] 5.5. Listar comentarios de un destino.
- [ ] **6\. Favoritos y viajes planeados**
  - [ ] 6.1. Agregar destino a lista de favoritos.
  - [ ] 6.2. Eliminar destino de favoritos.
  - [ ] 6.3. Consultar lista personal de favoritos.
- [ ] **7\. Notificaciones**
  - [ ] 7.2. Notificar sobre cambios relevantes en destinos (ej. eventos).
  - [ ] 7.4. Marcar notificaciones como leídas/no leídas.
- [ ] **8\. Administración y monitoreo (solo Admin)**
  - [ ] 8.1. Consultar métricas de uso de la API externa.

Todos los métodos de backend deberán tener pruebas unitarias y/o de integración.

---

# Frontend

- [ ] **1\. Gestión de usuarios**
  - [x] ~~1.1. Registrar un nuevo usuario.~~
  - [x] ~~1.2. Iniciar sesión con usuario y contraseña.~~
  - [x] ~~1.3. Actualizar datos de perfil (nombre, email, foto, preferencias).~~
  - [x] ~~1.4. Cambiar contraseña.~~
  - [ ] 1.5. Eliminar la propia cuenta.
  - [ ] 1.6. Consultar perfil público de otros usuarios.
- [ ] **3\. Destinos turísticos (GeoDB Cities API)**
  - [x] ~~3.1. Buscar ciudades por nombre.~~
  - [x] ~~3.2. Buscar ciudades filtrando por país, región o población mínima.~~
  - [x] ~~3.3. Obtener información detallada de una ciudad.~~
  - [ ] 3.4. Listar ciudades/destinos populares.
  - [ ] 3.5. Guardar destinos en la base interna de la app.
- [ ] **5\. Calificaciones y reseñas**
  - [ ] 5.1. Calificar un destino (1 a 5 estrellas).
  - [ ] 5.2. Agregar comentario junto con la calificación.
  - [ ] 5.3. Editar o eliminar calificación propia.
  - [ ] 5.4. Consultar promedio de calificaciones de un destino.
  - [ ] 5.5. Listar comentarios de un destino.

---

# Misc

- [x] ~~Actualizar la Wiki.~~
  - [x] ~~Reemplazar el modelo de Astah por Mermaid (`design/`).~~
  - [x] ~~Pegar el diagrama y la descripción de las clases en "Modelo de Dominio ‐ TP Final".~~
