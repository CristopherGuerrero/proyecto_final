# MyGramSolution (.NET 8, C#)

Solución con **separación de capas** y **arquitectura distribuida**:
- **ApiService** (ASP.NET Core Web API + SQLite + EF Core): expone `/api/*` y sirve el frontend (wwwroot).
  - Capas: Controllers (`PostsController`, `AnalysisController`), Data (`AppDbContext`), Models (`Post`).
- **AnalyticsService** (ASP.NET Core Web API): endpoint `POST /analyze` con la lógica de análisis.

El frontend (HTML/CSS/JS) está en `ApiService/wwwroot` y consume `/api/posts` y `/api/analysis`.

## Requisitos
- .NET 8 SDK (o superior)
- Acceso a internet para Chart.js (CDN).

## Cómo ejecutar
En dos terminales:

### 1) AnalyticsService
```bash
dotnet run --project src/services/AnalyticsService/AnalyticsService.csproj --urls http://localhost:5101
```

### 2) ApiService (sirve también la web)
```bash
# Variable opcional para apuntar el microservicio
# Windows PowerShell:
$env:ANALYTICS_URL="http://localhost:5101/analyze"
# macOS/Linux:
export ANALYTICS_URL="http://localhost:5101/analyze"

dotnet run --project src/services/ApiService/ApiService.csproj --urls http://localhost:5100
```

Abre tu navegador en **http://localhost:5100** y usa la app.

- Base de datos SQLite: `src/services/ApiService/Data/mygram.db` (se crea automáticamente).
- Swagger disponible en desarrollo: `/swagger` en ambos servicios.

## Estructura
```
MyGramSolution.sln
src/
  services/
    ApiService/
      ApiService.csproj
      Program.cs
      Controllers/
        PostsController.cs
        AnalysisController.cs
      Data/
        AppDbContext.cs
      Models/
        Post.cs
      wwwroot/
        index.html
        styles.css
        script.js
        assets/profile.png
    AnalyticsService/
      AnalyticsService.csproj
      Program.cs
      Services/
        AnalysisService.cs
      Models/
        Post.cs
```

## Notas
- El frontend sube imágenes como **Data URL (Base64)** y se almacenan en SQLite.
- `AnalysisController` obtiene todos los posts y delega el análisis a `AnalyticsService` mediante `HttpClient` usando `ANALYTICS_URL`.
- `AppDbContext.Database.EnsureCreated()` crea la tabla al iniciar (no se requieren migraciones para probar).

¡Listo para compilar, correr y desplegar!
