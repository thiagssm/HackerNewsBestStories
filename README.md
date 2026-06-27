# Hacker News Best Stories API

Aplicacao ASP.NET Core em camadas para retornar as primeiras `n` best stories do Hacker News, ordenadas por score em ordem decrescente.

## Estrutura

- `src/HackerNewsBestStories.Api`: controllers, Swagger, DI e configuracao HTTP.
- `src/HackerNewsBestStories.Application`: DTOs e regra de ranking das stories.
- `src/HackerNewsBestStories.Core`: modelos compartilhados do dominio da integracao.
- `src/HackerNewsBestStories.Infrastructure`: cliente HTTP, cache em memoria e opcoes da API externa.

## Endpoints

```http
GET /api/best-stories?n=10
GET /api/health
```

## Execucao

```bash
dotnet run --project src/HackerNewsBestStories.Api
```

Depois que a aplicacao subir, abra o Swagger para testar os endpoints:

```text
http://localhost:5040/swagger
```

Se o terminal mostrar outra porta, use a URL indicada no log e adicione `/swagger` no final.

## Build

```bash
dotnet restore
dotnet build
```

## Configuracoes

As opcoes ficam em `src/HackerNewsBestStories.Api/appsettings.json`:

```json
{
  "HackerNews": {
    "BaseUrl": "https://hacker-news.firebaseio.com/v0/",
    "DefaultStoryCount": 10,
    "MaxStoryCount": 200,
    "BestStoryIdsCacheSeconds": 60,
    "StoryCacheSeconds": 300,
    "MaxConcurrentStoryRequests": 12,
    "TimeoutSeconds": 10
  }
}
```
