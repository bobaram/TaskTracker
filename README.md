# TaskTracker

A full-stack task tracker built with .NET 8 and Vue 3 / Quasar.

---

## Requirements

- .NET 8 SDK
- SQL Server running locally (any edition)
- Node.js 18+ and npm
- Quasar CLI — `npm install -g @quasar/cli`

---

## Getting the backend running

First, create the database:

```bash
sqlcmd -S localhost -E -Q "CREATE DATABASE TaskTrackerDb"
```

The connection string in `TaskTracker.Api/appsettings.json` is set up for Windows auth on localhost. If you're on SQL Express or using SQL auth, update it:

```
# SQL Express
Server=localhost\SQLEXPRESS;Database=TaskTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;

# SQL auth
Server=localhost;Database=TaskTrackerDb;User Id=sa;Password=yourpassword;TrustServerCertificate=True;
```

Then start the API:

```bash
cd TaskTracker
dotnet run --project TaskTracker.Api
```

Migrations run automatically on startup. Swagger will be at `https://localhost:{port}/swagger`.

---

## Getting the frontend running

```bash
cd task-tracker-ui
npm install
quasar dev
```

Runs on `http://localhost:9000`. Start the backend first so the API proxy works.

---

## What you can do

- View all tasks
- Add a new task
- Edit a task
- Change task status directly from the card — click the status badge
- Delete a task

---

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get a task |
| POST | `/api/tasks` | Create a task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

Task status values: `Todo`, `InProgress`, `Done`

---

## Assumptions

- No auth — out of scope for this exercise
- `description` and `dueDate` are optional
- Status is stored as a string in the DB
- Hard deletes only
- Status table not used — statuses are fixed at the domain level so an enum made more sense

---

## Time spent

roughly 5.5 hours total
