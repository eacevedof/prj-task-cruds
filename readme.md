# prj-task-cruds

To-do list CRUD en DDD con SQLite: la misma API GraphQL en varios lenguajes (**PHP es el maestro**, el resto son
réplicas 1:1) y dos fronts que pueden usar cualquiera de ellos.

## 1 - fronts

| # | Proyecto | URL |
|---|---|---|
| 1 | task-js (SPA sin build) | [http://localhost:9200](http://localhost:9200) |
| 2 | task-webassembly (la misma SPA en Go → wasm) | [http://localhost:9400](http://localhost:9400) |

Usuario de prueba: `tasker` / `Demo.1234`.

## 2 - backs

| # | Proyecto | API (health) | Documentación | Changelog | Mailpit |
|---|---|---|---|---|---|
| 3 | task-php (maestro) | [:9100/health](http://localhost:9100/health) | [:9100/api/v1](http://localhost:9100/api/v1) | [:9100/api/v1/changelog](http://localhost:9100/api/v1/changelog) | [:9125](http://localhost:9125) |
| 4 | task-go | [:9300/health](http://localhost:9300/health) | [:9300/api/v1](http://localhost:9300/api/v1) | [:9300/api/v1/changelog](http://localhost:9300/api/v1/changelog) | [:9325](http://localhost:9325) |
| 5 | task-rust | [:9500/health](http://localhost:9500/health) | [:9500/api/v1](http://localhost:9500/api/v1) | [:9500/api/v1/changelog](http://localhost:9500/api/v1/changelog) | [:9525](http://localhost:9525) |
| 6 | task-nodejs | [:9600/health](http://localhost:9600/health) | [:9600/api/v1](http://localhost:9600/api/v1) | [:9600/api/v1/changelog](http://localhost:9600/api/v1/changelog) | [:9625](http://localhost:9625) |
| 7 | task-java | [:9700/health](http://localhost:9700/health) | [:9700/api/v1](http://localhost:9700/api/v1) | [:9700/api/v1/changelog](http://localhost:9700/api/v1/changelog) | [:9725](http://localhost:9725) |
| 8 | task-python | [:9800/health](http://localhost:9800/health) | [:9800/api/v1](http://localhost:9800/api/v1) | [:9800/api/v1/changelog](http://localhost:9800/api/v1/changelog) | [:9825](http://localhost:9825) |
| 9 | task-csharp | [:9900/health](http://localhost:9900/health) | [:9900/api/v1](http://localhost:9900/api/v1) | [:9900/api/v1/changelog](http://localhost:9900/api/v1/changelog) | [:9925](http://localhost:9925) |

En todos los backs, además (solo `POST`, no se abren en el navegador):

9. `POST http://localhost:<puerto>/graphql`: la API (users y tasks), con `Authorization: Bearer <api_token>`.
10. `POST http://localhost:<puerto>/api/v1/log-in`: login con `user_name` + `password`; devuelve el `api_token`.

## 3 - probar task-python en local

Requisitos: Docker (con Compose) y `make` (en Windows, Git Bash o WSL). Nada de Python en el host: todo va en contenedores.

1. `git clone git@github.com:eacevedof/prj-task-cruds.git` (o `https://github.com/eacevedof/prj-task-cruds.git`) y `cd prj-task-cruds`.
2. API Python: `cd task-python && make start` → <http://localhost:9800/health> (Mailpit en :9825). En Linux con docker bajo sudo: `make start DOCKER="sudo docker"`.
3. Front: `cd ../task-js && make start` → <http://localhost:9200>; arriba a la derecha, elige el logo de **Python**. Usuario de prueba: `tasker` / `Demo.1234`.
4. Tests de la API: `cd task-python && make test` (54 casos) · vulnerabilidades de dependencias: `make audit`.
5. Todo de una vez desde la raíz: `make up` (los 7 backs y los 2 fronts), `make up b="python csharp" f="js"` (solo esos), `make up-python`, `make up-csharp`, `make health`, `make ps`, `make down`. `make help` lista los targets.
6. Parar: `make down` en la raíz o en cada carpeta.


## 4 - arranque

Cada proyecto se levanta desde su carpeta con `make start` la primera vez y `make up` después (`make help` lista
el resto). Los fronts leen las URLs de los backs de su `docker/.env` (`API_BASE_URL_<BACK>`).
