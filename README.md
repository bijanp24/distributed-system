# Distributed System

Containerized microservices stack. Five services orchestrated with docker-compose:

| Service      | Tech                       | Role                                   |
|--------------|----------------------------|----------------------------------------|
| `gateway`    | NGINX                      | Single ingress, routes `/api/*`        |
| `web`        | Angular (placeholder HTML) | Frontend UI                            |
| `core-api`   | C# / .NET 8                | Domain logic, only talker to Postgres  |
| `ai-service` | Node + TS + Genkit         | LLM orchestration                      |
| `db`         | PostgreSQL 16              | Data layer                             |

## Routing (via gateway on `localhost:8080`)

- `/`            → `web`
- `/api/ai/*`    → `ai-service`
- `/api/*`       → `core-api`

## Quick start

```bash
cp .env.example .env       # fill in GEMINI_API_KEY when ready
docker compose up --build
```

Then visit:
- http://localhost:8080/                — UI probe page
- http://localhost:8080/api/health      — core-api
- http://localhost:8080/api/db-health   — core-api → Postgres
- http://localhost:8080/api/ai/health   — ai-service

## Project layout

```
gateway/       NGINX config + Dockerfile
web/           Static placeholder; replace with Angular (ng new web)
core-api/      Minimal .NET 8 web API with /health and /db-health
ai-service/    Express + TS server, Genkit stub at POST /generate
db/init/       Postgres bootstrap SQL
```

## Next steps

1. Replace `web/index.html` with a real Angular app (`ng new web --routing`).
2. Add EF Core (or Dapper) + migrations to `core-api`.
3. Wire Genkit + Gemini provider into `ai-service`.
4. Decide auth model: JWT at gateway vs. per-service.
5. Decide AI ↔ Core comms: pull (AI calls Core for RAG) or push (Core sends context).
6. Add CI (build + test each service) before deploying anywhere.
