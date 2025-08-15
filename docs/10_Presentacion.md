# Presentación (POO aplicada)
- **Encapsulamiento**: entidades y repositorios ocultan detalles internos.
- **Herencia**: `Post` hereda de `ContentItem`.
- **Abstracción**: interfaces `IPostRepository`/`IAnalyzer` desacoplan el código.
- **Polimorfismo**: `AnalysisService` cumple `IAnalyzer` y ofrece sobrecargas de `Analyze`.
- **Separación de capas**: Controllers → Interfaces → Repositorios → Data.
- **Arquitectura distribuida**: servicios API y Analytics comunicándose por HTTP.
