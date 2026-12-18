# AGENTS.md — Backend ViajeHonesto

Aplica a `ViajeHonesto/` salvo `angular/` (ver `angular/AGENTS.md`).

Es la plantilla ABP por capas estándar (Domain, Domain.Shared, Application.Contracts, Application, EntityFrameworkCore, HttpApi, HttpApi.Client, HttpApi.Host, DbMigrator; tests en `test/`). Documentación de referencia: [ABP 9.3](https://abp.io/docs/9.3/get-started).

## DDD

- La lógica e invariantes van en el dominio: raíces de agregado con setters privados y métodos que validan, y value objects que validan en el constructor. Los AppServices orquestan repositorios y mapean DTOs; no son el lugar de las reglas de negocio.
- Las colecciones internas de un agregado se cargan con `WithDetailsAsync`; no se modifican desde afuera del agregado.

## Convenciones ABP

- Servicio nuevo: interfaz en `Application.Contracts` + clase en `Application` (heredar `ApplicationService`, `CrudAppService` o `AbstractKeyCrudAppService`). Los métodos que debe consumir el front van en la interfaz: el proxy Angular se genera desde ahí. No crear controller manual: `ConventionalControllers` lo expone en `/api/app/...`.
- Mapeos en `ViajeHonestoApplicationAutoMapperProfile`.
- Repositorios ABP (`IRepository<T>`) + `WithDetailsAsync` para colecciones; usar `AsyncExecuter`/LINQ async, no `.Result`.
- Cambios de modelo: configurar en `ViajeHonestoDbContext.OnModelCreating` + migración nueva; no editar migraciones existentes.
- Localización: agregar las claves en `Domain.Shared/Localization/ViajeHonesto/` (`en.json`, `es.json` y `en-GB.json`, los tres existen). El front las usa con `::Clave`.
- Errores de negocio: `BusinessException`/`UserFriendlyException` (códigos en `ViajeHonestoDomainErrorCodes` cuando haga falta).

## GeoDB y pruebas

- `ViajeHonestoApplicationModule` registra el `HttpClient` tipado con BaseAddress `https://wft-geo-db.p.rapidapi.com/v1/geo/` y headers `X-RapidAPI-*` (la key está en el código). No duplicar clientes ni hardcodear otra key.
- `GeoDbApiClient` serializa las llamadas con un rate limit global de 1200 ms; no paralelizar ni bajar ese límite sin motivo. El manejo de errores no es uniforme (`HttpRequestException` vs `UserFriendlyException`): revisar los tests antes de cambiarlo.
- Tests: xUnit + Shouldly + NSubstitute; los de Application/EF usan SQLite in-memory (`ViajeHonestoEntityFrameworkCoreTestModule`), no requieren SQL Server.
- Pruebas con `[Trait("Category","IntegrationTest")]` llaman a la API real de GeoDB (red + rate limit + colección `NoParallelization`); evitar ejecutarlas repetidamente y no usarlas como única verificación.
- Tests unitarios de GeoDB mockean `IGeoDbApiClient` (no pegan a la red).

## Auth y datos

- Los clientes OpenIddict (`ViajeHonesto_App` para Angular en `http://localhost:4200`, `ViajeHonesto_Swagger`) se siembran desde `src/ViajeHonesto.DbMigrator/appsettings.json`; si cambian URLs/redirects, editar ahí y reejecutar `DbMigrator`.
- Fuera de Development se exige `openiddict.pfx` y `AuthServer:CertificatePassPhrase`; en dev se usa el certificado de desarrollo.
- Connection string por defecto: `(LocalDb)\MSSQLLocalDB`, base `ViajeHonesto`.
- Para migrar: desde `src/ViajeHonesto.EntityFrameworkCore`, `dotnet ef migrations add <Nombre>` (el factory lee `../ViajeHonesto.DbMigrator/appsettings.json` según el cwd); después ejecutar `DbMigrator`, que además siembra datos (`dotnet ef database update` no siembra).
