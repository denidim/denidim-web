# Denidim Web

The website of Denidim Web Services.

An ASP.NET Core MVC application on .NET 10 with a PostgreSQL database, built in layers: data
models, a data layer on Entity Framework Core, services, view models and the web project, with
tests beside them.

## What is in the box

| Path | What it holds |
|---|---|
| `src/DenidimWeb.Common` | Constants shared by every project |
| `src/Data/DenidimWeb.Data.Common` | Base models and the repository interfaces |
| `src/Data/DenidimWeb.Data.Models` | The models: the pages kept in the database (services, kinds of business, places, example sites), add-ons, levels of support, reviews, questions, enquiries, accounts |
| `src/Data/DenidimWeb.Data` | The database context, the migrations, the repositories, the seeding |
| `src/Services/DenidimWeb.Services.Data` | The services the controllers call |
| `src/Services/DenidimWeb.Services.Messaging` | Sending email |
| `src/Web/DenidimWeb.Web.ViewModels` | What the pages show and what the forms take |
| `src/Web/DenidimWeb.Web` | Controllers, view components, views, styles, scripts and the start-up |
| `src/Tests` | Service tests and full-stack tests |

## Running it on your machine

You need the .NET 10 SDK and Docker.

1. **The database.** Copy `.env.example` to `.env`, choose a password in it, then start
   PostgreSQL:

   ```
   docker compose -f docker-compose.dev.yml up -d
   ```

2. **The connection string.** It is kept out of the repository, in .NET User Secrets. Use the
   password from step 1:

   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=denidimweb;Username=denidimweb;Password=<your password>" --project src/Web/DenidimWeb.Web
   ```

3. **The site.** It applies the migrations when it starts, and EF then adds the rows the site
   starts with. `dotnet ef database update` does both as well:

   ```
   dotnet run --project src/Web/DenidimWeb.Web
   ```

   Then open http://localhost:5100.

When you are done, `docker compose -f docker-compose.dev.yml stop` stops the database. Its data
stays for the next time.

## Build and tests

```
dotnet build src/DenidimWeb.sln -c Release
dotnet test src/DenidimWeb.sln -c Release
```

A Release build treats a warning as an error. The tests run on Sqlite in memory, so they need
neither Docker nor the database from the steps above.

## Changing the database

After a change to a model, add a migration and let the site apply it on its next start:

```
dotnet tool restore
dotnet ef migrations add <Name> --project src/Data/DenidimWeb.Data --startup-project src/Data/DenidimWeb.Data
```

## Settings

Nothing secret is in a tracked file. On a developer's machine the settings below go into User
Secrets; on a server they are environment variables, with `__` in place of `:`.

| Setting | What it is for |
|---|---|
| `ConnectionStrings:DefaultConnection` | The PostgreSQL database |
| `Brevo:ApiKey` | Sending email. Not set in Development: nothing is sent |
| `Email:SubjectPrefix` | A mark in front of every email subject, for a copy that is not the live site |
| `Turnstile:SiteKey`, `Turnstile:SecretKey` | The "are you a person" check on the forms. Not set in Development: the check is off |
| `DataProtection:KeysPath` | A folder that outlives the container, for the keys that sign cookies and forms |
