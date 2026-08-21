## Estrutura inicial da solução

A base está organizada em projetos separados para manter as responsabilidades isoladas
durante os próximos incrementos:

- `Api`: host ASP.NET Core da API.
- `Client`: host da interface Blazor WebAssembly.
- `Application`: contratos e casos de uso do catálogo.
- `Infrastructure`: persistência do catálogo com Entity Framework Core.
- `Tests/Api.Tests`: testes da API.
- `Tests/Infrastructure.Tests`: testes da infraestrutura.

## Persistência

O catálogo é persistido com Entity Framework Core e provedor SQLite. O `DbContext`
(`TrainingCatalogDbContext`) e a implementação de `ITrainingStore` (`EfCoreTrainingStore`)
ficam em `Infrastructure`. A connection string `TrainingCatalog` está em `Api/appsettings.json`.

A migration inicial (`Infrastructure/Migrations`) foi gerada, mas **ainda não foi aplicada**.
Para aplicá-la quando for o momento:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

Para gerar novas migrations:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0-rc.2.25502.107
dotnet ef migrations add <Nome> --project src/Infrastructure --startup-project src/Api --output-dir Migrations
```

## Validação

Com o .NET 10 SDK instalado, execute na raiz do repositório:

```bash
dotnet restore src/TrainingCatalog.slnx
dotnet build src/TrainingCatalog.slnx --no-restore
dotnet test src/TrainingCatalog.slnx --no-build
```
