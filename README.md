# 💸 Money Transfer Application

A production-ready, fully containerized Money Transfer web application.  
Spin up the entire stack with a **single Docker command** — no local .NET SDK or Node.js required.

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React 18 + Vite + Nginx |
| API | ASP.NET Core 8 Web API |
| Business Logic | MediatR 12 (CQRS), Clean Architecture |
| ORM | Entity Framework Core 8 (Code-First) |
| Database | Microsoft SQL Server 2022 |
| Containerization | Docker + Docker Compose |

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| **Docker Desktop** | 24+ | Required — runs everything |
| **Git** | any | For cloning |

> .NET SDK and Node.js are **not required** on your machine. Everything runs in Docker.

---

## 🚀 Quick Start

```bash
# 1. Clone
git clone https://github.com/your-org/money-transfer-app.git
cd money-transfer-app

# 2. Copy and configure environment variables
cp .env.example .env
# Edit .env if you want a custom SA password (default works fine for local dev)

# 3. Start everything
docker compose up --build
```

| Service | URL |
|---|---|
| **Frontend** | http://localhost:3000 |
| **API / Swagger** | http://localhost:5000/swagger |
| **SQL Server** | localhost:1433 (user: `sa`, password: from `.env`) |

> **First run** takes ~3–5 minutes — Docker pulls images, builds containers, SQL Server initializes, then migrations run automatically.

---

## What Happens on Startup

```
1. sqlserver  →  Pulls mssql/server:2022, starts SQL Server
                  Health check polls every 10s (up to 15 retries, 30s head start)
                                  ↓  healthy
2. api        →  Builds .NET 8 app, starts
                  Program.cs calls MigrateAsync() with 10-attempt retry loop
                  Creates Accounts + Transactions tables with all constraints
                  Seeds 3 initial mock accounts (skipped if data already exists)
                                  ↓  healthy
3. frontend   →  Builds React app, serves via Nginx on port 3000
                  Nginx proxies /api/* to the api container (no CORS issues)
```

---

## Seeded Mock Accounts

| Name | Balance |
|---|---|
| Alice Johnson | $5,000.00 |
| Bob Williams | $2,500.00 |
| Carol Martinez | $1,000.00 |

---

## API Reference

### `GET /api/accounts`
Returns all accounts with current balances.

### `GET /api/transactions`
Returns full audit log (newest first).

### `POST /api/transfers`

**Request:**
```json
{
  "senderAccountId":   "00000000-0000-0000-0000-000000000001",
  "receiverAccountId": "00000000-0000-0000-0000-000000000002",
  "amount": 250.00
}
```

**Success `200 OK`:**
```json
{
  "transactionId": "a1b2c3d4-...",
  "message": "Transfer completed successfully."
}
```

**Insufficient funds `422 Unprocessable Entity`:**
```json
{
  "status": 422,
  "error": "Account '...' has insufficient funds. Available: $50.00, Requested: $250.00",
  "traceId": "..."
}
```

---

## Architecture

```
MoneyTransfer/
├── src/
│   ├── MoneyTransfer.Domain/          ← Entities, exceptions, interfaces (zero deps)
│   ├── MoneyTransfer.Application/     ← MediatR commands/queries (depends on Domain)
│   ├── MoneyTransfer.Infrastructure/  ← EF Core, repositories, migrations (depends on Domain)
│   └── MoneyTransfer.WebAPI/          ← Controllers, middleware, Program.cs
├── frontend/                          ← React + Vite SPA
├── docker-compose.yml
├── .env.example
└── README.md
```

**Dependency Rule:** Domain ← Application ← Infrastructure / WebAPI  
Domain has **zero** external NuGet dependencies.

---

## Local Development (Without Docker)

```bash
# Terminal 1: Start only SQL Server
docker compose up sqlserver

# Terminal 2: Run the API with hot reload
cd src/MoneyTransfer.WebAPI
dotnet run

# Terminal 3: Run the React frontend with hot reload
cd frontend
npm install
npm run dev    # http://localhost:3000 — proxied to API at localhost:5000
```

### Adding EF Core Migrations

```bash
dotnet ef migrations add <MigrationName> \
  --project src/MoneyTransfer.Infrastructure \
  --startup-project src/MoneyTransfer.WebAPI \
  --output-dir Persistence/Migrations
```

> ⚠️ Never run `dotnet ef database update` manually — migrations apply automatically on container startup.

---

## Stopping / Resetting

```bash
# Stop containers (data persisted in Docker volume)
docker compose down

# Stop AND delete all data (full reset)
docker compose down -v
```

---

## Troubleshooting

| Symptom | Likely Cause | Fix |
|---|---|---|
| API fails with "Login failed" | Wrong password in `.env` | Check `SQL_SA_PASSWORD` meets complexity rules |
| Migration times out | SQL Server still starting | Wait 30s and retry; check `start_period` in compose |
| Frontend shows blank page | API not healthy yet | Check `docker compose logs api` |
| Port 1433 / 5000 already in use | Another process | Stop the conflicting process or change ports in compose |
