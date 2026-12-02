# orderflow-dotnet

An order fulfilment service in C# (.NET 8, ASP.NET Core, SQLite): products and stock, customers with loyalty tiers,
orders with a status workflow, discounts, shipping and sales reports.

| Folder | Job |
| --- | --- |
| `src/OrderFlow.Domain` | Entities and rules, no dependencies |
| `src/OrderFlow.Application` | Services, pricing rules, validation, repository interfaces |
| `src/OrderFlow.Infrastructure` | SQLite repositories |
| `src/OrderFlow.Api` | Controllers and the API key check |
| `tests/OrderFlow.Tests` | xunit tests |

```bash
dotnet build OrderFlow.sln
dotnet test OrderFlow.sln
ApiKey=local-only dotnet run --project src/OrderFlow.Api
```
