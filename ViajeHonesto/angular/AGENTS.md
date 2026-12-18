# AGENTS.md — Frontend Angular (ViajeHonesto)

Aplica a `ViajeHonesto/angular/`. El backend está en el directorio padre.

## Stack y comandos

- Angular 20 con componentes standalone (sin NgModules), ABP 9.3.7, Lepton-X, Bootstrap 5 / ng-bootstrap, SCSS y Yarn. Referencia: [best practices de Angular 20](https://v20.angular.dev/assets/context/best-practices.md).
- Desde esta carpeta:
  - `yarn start` → `http://localhost:4200`
  - `yarn watch` → build de desarrollo con watch
  - `yarn build` → **build de producción** (`angular.json` usa `defaultConfiguration: production`); `yarn build:prod` es equivalente
  - `yarn lint` → hoy falla por los archivos generados de `src/app/proxy/**` (regla `prefer-inject`); no se corrige a mano
  - `yarn test` → Karma + Chrome en modo watch. Hoy no hay archivos `.spec.ts` en `src/`.
- Requiere el host backend en `https://localhost:44383` (ver `src/environments/environment.ts`); login, API y generación de proxy dependen de él.
- En producción el build usa `environment.prod.ts`, que carga configuración remota desde `/getEnvConfig`; el archivo editable en runtime es `dynamic-env.json` (hoy vacío).

## ABP y proxy

- No editar a mano `src/app/proxy/**`: se regenera desde los Application Services del backend y se sobrescribe. `generate-proxy.json` es el lockfile; no borrarlo.
- Tras cambiar contratos/DTOs del backend, con el host levantado correr `abp generate-proxy -t ng` desde esta carpeta y revisar el diff. El comando viene del ABP Studio CLI (`Volo.Abp.Studio.Cli`), cuya versión no sigue la de ABP.
- Los servicios generados usan `RestService` y `apiName = 'Default'`; la URL sale de `environment.apis.default`.
- El manejo de errores HTTP de ABP es global; para casos puntuales, ver [Error Handling](https://abp.io/docs/9.3/framework/ui/angular/http-error-handling).
- Rutas: registrar en `app.routes.ts` y el menú en `route.provider.ts` (`RoutesService`). Los guards de ABP son `authGuard` y `permissionGuard`.

## Convenciones del proyecto

- Componentes standalone con `templateUrl`/`styleUrls` e inyección con `inject()`; usar control flow `@if`/`@for`, no `*ngIf`/`*ngFor` en código nuevo.
- Prefijo de selectores `app` (ESLint). Prettier: `singleQuote`, `printWidth: 100`, `arrowParens: avoid`.
- Para usar `| abpLocalization` hay que importar `CoreModule` en el componente.
- Estilos con clases utilitarias de Bootstrap + SCSS del componente; no agregar frameworks CSS nuevos.

## Localización

- Textos visibles con `'::Clave' | abpLocalization`; las claves viven en `../src/ViajeHonesto.Domain.Shared/Localization/ViajeHonesto/{en,es,en-GB}.json` y hay que agregarlas en los tres. No hardcodear textos nuevos.
