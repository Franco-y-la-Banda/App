# Modelo de dominio

Diagrama de clases del TP en [Mermaid](https://mermaid.js.org/). La explicación y el diagrama publicado están en la wiki: [Modelo de Dominio ‐ TP Final](https://github.com/Franco-y-la-Banda/App/wiki/Modelo-de-Dominio-%E2%80%90-TP-Final).

## Archivos

| Archivo | Contenido |
| --- | --- |
| `modelo-de-dominio-agregados.mmd` | Vista de agregados y dependencias. |
| `modelo-de-dominio-usuarios.mmd` | `User`, Identity (ABP), `Watchlist`, `Review`, `Experience`. |
| `modelo-de-dominio-destinos.mmd` | `Destination` y `Notification`. |
| `modelo-de-dominio-monitoreo.mmd` | `SearchLog`, `ApiCallLog`, `Audit` (ABP) y servicios de consulta. |
| `*.png` | Export de cada vista (fondo blanco). |

## Render

Requiere Node 18+.

```powershell
Get-ChildItem design/modelo-de-dominio-*.mmd | ForEach-Object {
  npx -y @mermaid-js/mermaid-cli -i $_.FullName -o ($_.FullName -replace '\.mmd$', '.png') -b white --size 3000
}
```
