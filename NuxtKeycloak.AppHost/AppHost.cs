var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddContainer("postgres", "postgres", "18")
    .WithEnvironment("POSTGRES_DB", "keycloak")
    .WithEnvironment("POSTGRES_USER", "keycloak")
    .WithEnvironment("POSTGRES_PASSWORD", "change-me-db-password")
    .WithVolume("keycloak-postgres-data", "/var/lib/postgresql")
    .WithEndpoint(targetPort: 5432, name: "tcp");

var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.6.1")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", "change-me-admin-password")
    .WithEnvironment("KC_DB", "postgres")
    .WithEnvironment("KC_DB_URL_HOST", "postgres")
    .WithEnvironment("KC_DB_URL_PORT", "5432")
    .WithEnvironment("KC_DB_URL_DATABASE", "keycloak")
    .WithEnvironment("KC_DB_USERNAME", "keycloak")
    .WithEnvironment("KC_DB_PASSWORD", "change-me-db-password")
    .WithEnvironment("KC_HTTP_ENABLED", "true")
    .WithEnvironment("KC_HOSTNAME_STRICT", "false")
    .WithEnvironment("KC_SPI_THEME_CACHE_THEMES", "false")
    .WithEnvironment("KC_SPI_THEME_CACHE_TEMPLATES", "false")
    .WithBindMount("../keycloak-themes/company-login", "/opt/keycloak/themes/company-login", isReadOnly: true)
    .WithBindMount("../keycloak-import", "/opt/keycloak/data/import", isReadOnly: true)
    .WithHttpEndpoint(port: 8080, targetPort: 8080, name: "http")
    .WaitFor(postgres);

builder.AddViteApp("nuxt", "../nuxt-app")
    // .WithEnvironment("NITRO_HOST", "0.0.0.0")
    // .WithEnvironment("NITRO_PORT", "3000")
    .WithEnvironment("PORT", "3000")
    .WithEnvironment("NUXT_SESSION_PASSWORD", "password-with-at-least-32-characters")
    .WithEnvironment("NUXT_OAUTH_KEYCLOAK_CLIENT_ID", "nuxt-client")
    .WithEnvironment("NUXT_OAUTH_KEYCLOAK_CLIENT_SECRET", "nuxt-client-secret")
    .WithEnvironment("NUXT_OAUTH_KEYCLOAK_SERVER_URL", "http://localhost:8080")
    .WithEnvironment("NUXT_OAUTH_KEYCLOAK_SERVER_URL_INTERNAL", "http://localhost:8080")
    .WithEnvironment("NUXT_OAUTH_KEYCLOAK_REALM", "myrealm")
    .WithEndpoint("http", endpoint =>
    {
        endpoint.Port = 3000;
        endpoint.TargetPort = 3000;
        endpoint.IsProxied = false;
    })
    .WaitFor(keycloak);

builder.Build().Run();
