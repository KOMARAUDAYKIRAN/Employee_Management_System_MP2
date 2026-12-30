[Open the browser demo](https://komaraudaykiran.github.io/Employee_Management_System_MP2/) · Fictional data only. GitHub Pages runs a local JavaScript adapter, with no server authentication or cross-device sync. Use a test password. To run the API follow the Docker instructions below.

# Roster — Employee Management System

Full-stack deployment branch for Employee Management System MP2. The original coursework is preserved on main.

## Run the .NET application

With Docker installed, run these commands in this branch.

```sh
docker build -t directory .
docker run --rm -p 127.0.0.1:8080:8080 -v directory-data:/data directory
```

Open http://localhost:8080 or http://localhost:8080/swagger for API documentation. The volume stores the SQLite directory and generated JWT signing key. Set EMS_SQLSERVER to a private connection string for a fresh SQL Server database instead. Never point this version at an existing production database. The workspace columns and salary storage changed. An existing database would need a separate migration.

## How it works

Each guest opens an isolated directory seeded with fictional staff. Admin can add, edit and remove records. Viewer is read-only. Switching starts a separate demo. Guest sessions expire in eight hours and another demo start clears old sample rows after nine hours. Registration creates a separate workspace whose owner can manage its records. It never grants access to another workspace.

Search by name or email, filter by department or status, and sort by last name, salary or join date. Select a name to inspect the complete record. Delete requires confirmation in the details dialog. The dashboard counts all records and shows the five latest additions.

## Verification

GitHub Actions builds the ASP.NET Core container, checks the HTTP API, restarts the container to verify persistence, and exercises the interface in Chrome at desktop and mobile widths. Run tests/smoke.py only against an isolated test instance. Tests create sample accounts.

Use fictional data. This portfolio build is intended for evaluation. It does not include organization membership, password recovery, audit trails or managed backups.
