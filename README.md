# Nuxt Keycloak

This project can run with Docker Compose or .NET Aspire.

## Run with Aspire

```powershell
dotnet run --project .\NuxtKeycloak.AppHost\NuxtKeycloak.AppHost.csproj
```

Aspire starts:

- Postgres on the internal Aspire network
- Keycloak at `http://localhost:8080`
- Nuxt dev server at `http://localhost:3000`

The Nuxt resource runs `npm run dev`, so browser refresh and hot module replacement work as you edit files in `nuxt-app`. The Aspire dashboard opens from the AppHost launch profile.

If the Nuxt resource exits, verify `npm run dev` works from `nuxt-app`; Aspire uses the same local Node.js/npm installation for the Vite app.

## Run with Docker Compose

```powershell
docker compose up --build
```
