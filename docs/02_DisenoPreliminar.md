# Diseño Preliminar

## Arquitectura (Distribuida)
- **ApiService (.NET 8, ASP.NET Core + EF Core + SQLite)**: persiste y expone `/api/posts` y `/api/analysis`, además sirve el frontend estático.
- **AnalyticsService (.NET 8, Minimal API)**: expone `POST /analyze` con la lógica de análisis.

## Diagrama de clases (Mermaid)
```mermaid
classDiagram
class ContentItem {
  int Id
  DateTime Date
}
class Post {
  string Image
  string Caption
  int Likes
  string Location
  +Post()
  +Post(image, caption, date, location, likes)
}
ContentItem <|-- Post

class IPostRepository {
  +Task<List<Post>> GetAllAsync()
  +Task<Post> AddAsync(Post p)
}
class PostRepository {
  -AppDbContext _db
  +Task<List<Post>> GetAllAsync()
  +Task<Post> AddAsync(Post p)
}
IPostRepository <|.. PostRepository
PostRepository --> AppDbContext

class IAnalyzer {
  +object Analyze(List<Post> posts)
  +object Analyze(List<Post> posts, int topN)
  +object Analyze(IEnumerable<Post> posts)
}
class AnalysisService {
  +object Analyze(List<Post> posts)
  +object Analyze(List<Post> posts, int topN)
  +object Analyze(IEnumerable<Post> posts)
}
IAnalyzer <|.. AnalysisService
```

## Entidades
- `Post : ContentItem`

## Capas
- **API**: Controllers → Interfaces → Repositories → Data (EF) → SQLite
- **Analytics**: Interfaces → Services
