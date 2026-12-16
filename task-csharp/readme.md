# task-csharp

> To-do list CRUD en **DDD** con **SQLite**, monorepo. **PHP es el maestro** y se replica en Go, Rust, Node.js, Java, Python y ahora C# (.NET 10).
> Ficha: [task-cruds-index](C:\projects\temper\ai\obsidian\projects\task-cruds\task-cruds-index.md)

## Arquitectura

- **API**: Azure Functions isolated worker (.NET 10) — GraphQL (`POST /graphql`) + login REST (`POST /api/v1/log-in`)
- **BD**: SQLite (Microsoft.Data.Sqlite)
- **GraphQL**: GraphQL.NET (schema-first, mismos `.graphql` que PHP)
- **Auth**: bcrypt (BCrypt.Net-Next, cost 12), JWT tokens
- **DDD**: Módulos `Users`, `Tasks`, `GraphQl`, `Shared`, `Mailer`, `Devops`, `Open`
- **Tests**: xUnit (54 casos, mismos Mothers que PHP)

## Puertos

| Servicio | Puerto |
|----------|--------|
| API (Functions) | 9900 |
| Mailpit (SMTP/UI) | 9925 / 1025 |

## Arranque local

```bash
# Requiere .NET 10 SDK
make start

# O con Docker
make up
```

## Comandos principales

```bash
make help          # Ver todos los comandos
make up            # Levantar contenedores
make down          # Bajar contenedores
make build         # Build imagen Docker
make test          # Tests en contenedor
make migrate       # Ejecutar migraciones
make console c="help"  # Comandos de consola
make logs          # Ver logs
make health        # Health check
make ssh-be        # Shell en contenedor
```

## Endpoints

```
POST   /graphql           # GraphQL endpoint
POST   /api/v1/log-in     # Login REST
GET    /health            # Health check
GET    /api/v1            # Documentación
GET    /api/v1/changelog  # Changelog
```

## Ejemplos GraphQL

### Crear usuario
```bash
curl -X POST http://localhost:9900/graphql \
  -H "Content-Type: application/json" \
  -d '{"query": "mutation { createUser(userName: \"john\", userEmail: \"john@example.com\", password: \"secret123\") { userUuid userName } }"}'
```

### Login
```bash
curl -X POST http://localhost:9900/graphql \
  -H "Content-Type: application/json" \
  -d '{"query": "mutation { logInUser(userName: \"john\", password: \"secret123\") { apiToken } }"}'
```

### Crear tarea (autenticado)
```bash
curl -X POST http://localhost:9900/graphql \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <token>" \
  -d '{"query": "mutation { createTask(taskTitle: \"My task\") { taskUuid taskTitle } }"}'
```

## Usuario demo

```
user_name: tasker
password: Demo.1234
uuid: 6e142a62-5af7-4d43-b786-cec6ac17be62
```

## Replicación desde PHP

Este back replica 1:1 el código de `task-php`:
- Mismos nombres de clases y métodos
- Mismos DTOs y excepciones
- Mismas migraciones `.sql`
- Mismos tests (54 casos)
- Mismos archivos `.graphql`

Ver `task-cruds-howto-skill.md` para el checklist de replicación.