# AGENTS.md

## Repo

- `ViajeHonesto/`: solución ABP 9.3.7 sobre .NET 9 (DDD, EF Core + SQL Server).
- `ViajeHonesto/angular/`: SPA Angular 20 (ABP + Lepton-X).
- `docs/`: alcance académico. `docs/Condiciones de aprobación del práctico final 2025.md` es el alcance mínimo exigido y modifica al `docs/TP Final v0.1.md` (spec original más amplia). `docs/checklist.md` lleva el estado.
- `design/`: modelo de dominio en Mermaid (fuentes `.mmd` y SVG exportados; ver `design/README.md`).
- Ramas: `main`, `stg`, `prod`. La entrega final se hace por PR a `prod`.
- Guías por área: `ViajeHonesto/AGENTS.md` (backend) y `ViajeHonesto/angular/AGENTS.md` (frontend).

## Primer arranque

- Requisitos: .NET 9+, Node 18/20, Yarn y ABP Studio CLI (`dotnet tool install -g Volo.Abp.Studio.Cli`).
- En `ViajeHonesto/`: `abp install-libs` y ejecutar `src/ViajeHonesto.DbMigrator` (crea/actualiza la DB y siembra datos + clientes OpenIddict).
- Para probar el front, primero levantar el host en `https://localhost:44383`; después `yarn start` en `ViajeHonesto/angular/` (`http://localhost:4200`).

## Comandos backend (desde `ViajeHonesto/`)

- `dotnet build ViajeHonesto.sln`
- `dotnet test ViajeHonesto.sln` — incluye los integration tests que llaman a la API real de GeoDB. Sin red: `--filter "Category!=IntegrationTest"`.
- Un test: `dotnet test test/ViajeHonesto.Application.Tests/ViajeHonesto.Application.Tests.csproj --filter "FullyQualifiedName~NombreDelTest"`
- Host: `dotnet run --project src/ViajeHonesto.HttpApi.Host` (Swagger en `/swagger`)
- Migración: desde `src/ViajeHonesto.EntityFrameworkCore`, `dotnet ef migrations add <Nombre>`; después ejecutar `DbMigrator` (también siembra datos). El factory de diseño lee `../ViajeHonesto.DbMigrator/appsettings.json` según el directorio actual.

## Comandos front (desde `ViajeHonesto/angular/`)

- `yarn start` (dev server), `yarn watch` (build de desarrollo), `yarn build` (producción por defecto), `yarn lint` (hoy falla por los archivos generados de `src/app/proxy/**`).
- `yarn test` usa Karma + Chrome en modo watch; hoy no hay archivos `.spec.ts` en `src/`.

## Git

- El agente no hace commits ni push: propone los mensajes y espera autorización (o que el usuario lo haga a mano).
- Issues: título breve en español; descripción con `# Objetivo` (1–2 párrafos) y, si aplica, `# Lista de tareas` con viñetas.
- Ramas: `main` (desarrollo principal, base de las ramas), `stg` (staging, pruebas previas a producción) y `prod` (estable, entrega).
- Flujo: issue → rama `<tipo>/<n>-<slug>` desde `main` (`feature/`, `fix/`, `docs/`) → PR a `stg`, con `Closes #<n>` en la descripción. La entrega final es un PR a `prod`.
- Commits: conventional commits en inglés (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`), en una línea. Sin cuerpo salvo que sea realmente necesario.
- PRs: título breve en español; descripción con 2–3 viñetas y `Closes #<n>.`; merge commit borrando la rama.
- Mientras la rama está abierta, mergear `stg` en ella para no quedar atrás.
- Cuando `stg` pasa las pruebas, sincronizarlo a `main` (fast-forward si es posible) para que `main` no quede atrás y siga sirviendo de base.
- Nunca commits sueltos a `main`, `stg` ni `prod`: entran por PR (o por el merge de `stg` a `main`).

## Reglas transversales

- `ViajeHonesto/Directory.Build.props` fija `RestoreLockedMode=true`: al agregar o cambiar paquetes hay que actualizar `packages.lock.json` (`dotnet restore --force-evaluate`) o el build falla.
- Todo método de backend nuevo debe tener prueba unitaria y/o de integración (condición de la cátedra).
- No editar a mano `ViajeHonesto/angular/src/app/proxy/**`: es generado desde los contratos backend. Ver la guía del front.
- Es un repo público: lo versionado ya está expuesto. La API key de RapidAPI/GeoDB está hardcodeada en `ViajeHonestoApplicationModule` y en `test/ViajeHonesto.Application.Tests/appsettings.Test.json`, y las passphrases de OpenIddict/StringEncryption en `appsettings.json`. No agregar secretos nuevos: usar user-secrets o variables de entorno.
- Código (nombres, identificadores) en inglés; comentarios, documentación y UI en español. Igual, seguir el estilo del archivo que se modifica.
