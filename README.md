# Watchdog

Watchdog is a full-stack application composed of:

- Backend: ASP.NET (.NET) API
- Frontend: React (Vite)
- Database: PostgreSQL
- Admin UI: pgAdmin
- Containerization: Docker & Docker Compose

The project uses environment variables (.env files) for configuration.
These files are NOT committed to the repository and must be created locally.

## REQUIREMENTS

To run this project, you need:

- Docker 24+

Optional (running without Docker):
- .NET SDK
- Node.js 18+
- npm 9+


## ENVIRONMENT VARIABLES SETUP

### BACKEND (.NET API)

- Create a .env file at:
    - watchdog-api/Watchdog.Api/.env

Example content:

```json
AllowedOrigins=http://localhost:5173,http://127.0.0.1:5173
ConnectionString=Host=localhost;Port=5432;Username=admin;Password=admin;Database=watchdog_db
```


### FRONTEND (React)

- Create a .env file at:
    - watchdog-app/.env

Example content:

```json
VITE_BACKEND_URL=http://localhost:8080
```


## RUNNING THE APPLICATION (RECOMMENDED)

* From the root folder, run:

```bash
docker compose up --build
```


## RUNNING WITHOUT DOCKER (OPTIONAL)

### BACKEND

```bash
cd watchdog-api/Watchdog.Api
dotnet restore
dotnet run
```

### FRONTEND

```bash
cd watchdog-app
npm install
npm run dev
```

Make sure the .env files are well adjusted and you also will need to run PostgreSQL container apart.
