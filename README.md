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
| `Dockerfile`, `deploy` | The image the server runs, and how the server runs it ("Running it as the server does" below) |

## Running it on your machine

You need the .NET 10 SDK and Docker. A value in angle brackets in the commands below, such as
`<your password>`, is yours to fill in: type it without the brackets.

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

## The admin panel

The panel has one account, the administrator's. The site makes it at the first start of a
database that has no administrator, from two settings. On your machine they go into User
Secrets: your own address, and a password of at least 10 characters.

```
dotnet user-secrets set "Admin:SeedEmail" "<your email>" --project src/Web/DenidimWeb.Web
dotnet user-secrets set "Admin:SeedPassword" "<a password>" --project src/Web/DenidimWeb.Web
```

Then start the site and sign in at http://localhost:5100/administration/sign-in. Without them it
starts with no administrator and says so in the log; on a server it does not start at all. They
are read only by a start that finds no administrator, so once the account is made, changing them
changes nothing.

A forgotten password is reset through a link sent by email, so on your machine it needs a Brevo
key, as in "Trying the forms" below. Without one the page answers as usual and nothing is sent.

The dashboard shows the count of visits. A browser signed in to the panel is never counted, and
the panel marks a browser that opens it as one of ours, which stays out after signing out too.
To watch the count rise on your machine, visit the site from a private window or another
browser, or press "Count this browser" on the dashboard and sign out.

## Build and tests

```
dotnet build src/DenidimWeb.sln -c Release
dotnet test src/DenidimWeb.sln -c Release
```

A Release build treats a warning as an error. The tests run on Sqlite in memory, so they need
neither Docker nor the database from the steps above.

## Running it as the server does

The `Dockerfile` builds the image the server runs: Release, no developer settings, no user
secrets. `deploy/docker-compose.yml` runs it as the server does, with a database of its own
beside it, and `deploy/.env.example` names every setting it needs. To try both on your machine:

1. Build the image under the name the compose file asks for:

   ```
   docker build -t ghcr.io/denidim/denidim-web:live .
   ```

2. Make the network that the server's Caddy shares with every site. The compose file expects it
   to be there:

   ```
   docker network create caddy
   ```

3. Copy `deploy/.env.example` to a file outside the repository and fill it in for your machine:
   `ALLOWED_HOSTS=localhost`; Cloudflare's public test keys for Turnstile,
   `1x00000000000000000000AA` and `1x0000000000000000000000000000000AA`, which always pass; any
   text as the Brevo key, so that nothing is sent and an enquiry is marked "Email not sent"; and
   an invented administrator at `example.com`.

4. Start the site and its database under a project name of their own, so that their containers
   and volumes stay apart from the database of `docker-compose.dev.yml`:

   ```
   docker compose -p denidim-web-trial --env-file <the file> -f deploy/docker-compose.yml up -d
   ```

   The site starts on an empty database: it applies the migrations, EF adds the rows it starts
   with, and the administrator is made.

5. The site opens no port of its own: on the server only Caddy reaches it. Put a Caddy in front
   of it, on the same network:

   ```
   docker run --rm -d --name caddy-trial --network caddy -p 8081:80 caddy:2-alpine caddy reverse-proxy --from :80 --to denidim-web:8080
   ```

   Then open http://localhost:8081. This Caddy does not compress what it sends; the server's
   does.

When you are done, remove all of it, the database's volume included:

```
docker rm -f caddy-trial
docker compose -p denidim-web-trial --env-file <the file> -f deploy/docker-compose.yml down -v
docker network rm caddy
```

## Deploying

A push to `main` runs `.github/workflows/deploy.yml`: the Release build, the tests, then the
image, stored in GitHub's registry under two tags, `live` and the commit's id. The same run
starts on the 16th of each month, so that the image takes up .NET's monthly patch, and by hand
from the Actions tab. The tests need no database: they run on Sqlite in memory.

## Trying the forms

The two forms, `/free-homepage-design` and `/contact`, work on a laptop as they do on the live
site, with two differences in Development: the "are you a person" check is off while the
Turnstile keys are not set, and nothing is emailed while `Brevo:ApiKey` is not set. A form
that is sent is saved in the database either way.

To see what was saved, open the database from "Running it on your machine":

```
docker exec -it denidimweb-db psql -U denidimweb -d denidimweb
```

then, inside it:

```
SELECT "Id", "Kind", "CreatedOn", "NoticeSentOn" FROM "Enquiries";
```

To try a real email, put a Brevo API key (not the SMTP key) and a mark for the subjects into
User Secrets, run the site and send each form with an address of your own:

```
dotnet user-secrets set "Brevo:ApiKey" "<the key>" --project src/Web/DenidimWeb.Web
dotnet user-secrets set "Email:SubjectPrefix" "[Laptop]" --project src/Web/DenidimWeb.Web
```

The notice goes to the business's address with its Reply set to the sender, and the sender
gets a short note that it arrived. Then remove the key, since while it is there every form
sent on the laptop sends real email, and delete what you sent: an enquiry holds a person's
details.

```
dotnet user-secrets remove "Brevo:ApiKey" --project src/Web/DenidimWeb.Web
```

```
DELETE FROM "Enquiries";
```

The tests never send email: they put a fake sender in place of Brevo.

## Changing the database

After a change to a model, add a migration and let the site apply it on its next start:

```
dotnet tool restore
dotnet ef migrations add <Name> --project src/Data/DenidimWeb.Data --startup-project src/Data/DenidimWeb.Data
```

## The pictures of an example site

Each example site on `/work` has two pictures of the first screen of its home page, one on a
computer and one on a phone. Each picture is three WebP files in
`src/Web/DenidimWeb.Web/wwwroot/img/work/`, named by the example's slug:

| File | Size |
|---|---|
| `{slug}-desktop.webp` | 1440 by 900 |
| `{slug}-desktop-small.webp` | 720 by 450 |
| `{slug}-desktop-card.webp` | 480 by 300 |
| `{slug}-phone.webp` | 780 by 1688: a 390 by 844 screen at twice its size |
| `{slug}-phone-small.webp` | 390 by 844 |
| `{slug}-phone-card.webp` | 195 by 422 |

The example's own page shows the large and the small files; a card shows the small and the
card's files, which is what a card draws on a phone. The example's row names only the large
file of each picture. The others and the sizes are found by a rule (`WorkPictures`). A test
fails when a seeded example names a picture that is not there, or one without the other two
files beside it.

A site is pictured with the system asking for less motion, so nothing is caught half-way, and
with any cookie notice shut.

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
| `Admin:SeedEmail`, `Admin:SeedPassword` | The administrator's account, made at the first start of a database that has none ("The admin panel" above). Required outside Development |
| `AllowedHosts` | The names the site answers to. `*` in `appsettings.json`, so any name on a developer's machine; on the server the site's own name only, because the link in the email for a forgotten password is built from the name a request came with |
