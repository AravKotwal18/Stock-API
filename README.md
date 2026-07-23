# StockAPI 📈

A RESTful Stock Market API built with ASP.NET Core 10 and Entity Framework Core.

## Features
- 📈 **Stocks** — Full CRUD with company linking
- 🏢 **Companies** — Manage company profiles
- 💼 **Portfolios** — Create and manage stock portfolios
- 💹 **Trades** — Track buy/sell transactions
- 📊 **PriceHistory** — Historical price data per stock
- 🌐 **CORS** — Enabled for frontend integration

## Tech Stack
| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core 10 |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Architecture | Repository Pattern |

## Endpoints
### Stocks
- `GET /api/stock` — Get all stocks
- `GET /api/stock/{id}` — Get stock by ID
- `POST /api/stock` — Add stock
- `PUT /api/stock/{id}` — Update stock
- `DELETE /api/stock/{id}` — Delete stock

### Portfolios
- `GET /api/portfolio` — Get all portfolios
- `GET /api/portfolio/{id}` — Get portfolio by ID
- `POST /api/portfolio` — Create portfolio
- `PUT /api/portfolio/{id}` — Update portfolio
- `DELETE /api/portfolio/{id}` — Delete portfolio

## Setup
1. Clone the repo
2. Update connection string in `appsettings.json`
3. Run `dotnet ef database update`
4. Run `dotnet run`
