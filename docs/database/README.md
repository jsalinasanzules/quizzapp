# Supabase PostgreSQL Setup

The backend connects to Supabase PostgreSQL through Npgsql and EF Core. Database credentials are never stored in tracked configuration files.

## Project connection details

The current project configuration uses the Supabase **Session Pooler**:

- Host: `aws-0-us-east-2.pooler.supabase.com`
- Port: `5432`
- Database: `postgres`
- Username: `postgres.gvaqeosjyucphcvbclfv`
- SSL mode: `Require`

These values are based on the connection details supplied for this project. If Supabase shows different values under **Connect → Session Pooler**, use the dashboard values.

## Apply migrations (recommended)

From the repository root, run:

```sh
bash backend/scripts/apply-supabase-migrations.sh
```

The script securely prompts for the database password (input is hidden), builds the connection string in memory, and runs the EF Core migration. The password is not written to a file or printed to the terminal.

If the .NET EF tool is not installed:

```sh
dotnet tool install --global dotnet-ef
```

Open a new terminal after installing the global tool if the `dotnet ef` command is not found.

## Manual connection

If you prefer to run EF Core manually, set the environment variable in your current terminal session. Replace only `YOUR_DATABASE_PASSWORD`:

```sh
export ConnectionStrings__DefaultConnection='Host=aws-0-us-east-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.gvaqeosjyucphcvbclfv;Password=YOUR_DATABASE_PASSWORD;SSL Mode=Require;Trust Server Certificate=true'
```

Then run:

```sh
dotnet ef database update \
  --project backend/src/FslQuiz.Api \
  --startup-project backend/src/FslQuiz.Api
```

The ADO.NET key-value connection-string format accepts an `@` character in the password. Keep the value inside single quotes in the shell command. Do not use the PostgreSQL URI format here.

## Supabase API/Auth settings

The API project configuration contains:

- `Supabase:Url`: the project API URL (`https://<project-ref>.supabase.co`), not a PostgreSQL connection string.
- `Supabase:JwtIssuer`: the Supabase Auth issuer (`https://<project-ref>.supabase.co/auth/v1`).
- `Supabase:JwtAudience`: `authenticated`.

These settings are prepared for the upcoming authentication task. They are not used by EF Core to connect to PostgreSQL. The backend does not need a Supabase publishable key or service-role key for its Npgsql database connection.

## Apply in the Supabase SQL Editor instead

1. Open the Supabase project.
2. Open **SQL Editor**.
3. Create a new query.
4. Paste [initial-schema.sql](initial-schema.sql).
5. Run the script.

The generated script creates the EF migration history table, initial tables, foreign keys, and indexes. Do not run both the SQL script and EF migration against an already initialized database unless you have checked the migration history first.

## Security

- Never commit a real database password, API secret, or service-role key.
- The password previously committed to `appsettings.json` must be rotated in Supabase. Removing it from the current file does not remove it from earlier Git commits.
- Keep credentials in a shell environment variable or a secure local secret store.
