#!/bin/bash
# task-csharp makefile — lowercase per project convention
# Reglas: PHP es el maestro; este back replica 1:1

DOCKER ?= docker
COMPOSE_FILE := docker/docker-compose.yml
PROJECT := task-csharp
PORT := 9900

# .PHONY targets (directorios que coinciden con target names)
.PHONY: help env start up down restart rebuild ps logs config ssh-be health dev dev-watch migrate migrate-local console console-local test test-local test-unit test-graphql format format-check analyze clean clean-docker e2e parity-graphql

help: ## Show this help message
	@echo "usage: make [target]"
	@echo
	@echo "targets:"
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | awk 'BEGIN {FS = ":.*?## "}; {printf "\033[36m%-20s\033[0m %s\n", $$1, $$2}'

env: ## crea .env y docker/.env desde sus .example (no pisa los existentes)
	@test -f .env || cp .env.example .env
	@test -f docker/.env || cp docker/.env.example docker/.env

# ──────────────────────────────────────────────
# Docker / ciclo de vida
# ──────────────────────────────────────────────

start: env up ## primer arranque: env + contenedores (migraciones van en el entrypoint)

up: ## levanta los contenedores (+ migraciones en entrypoint)
	$(DOCKER) compose -f $(COMPOSE_FILE) up -d --build

down: ## para y elimina los contenedores
	$(DOCKER) compose -f $(COMPOSE_FILE) down

restart: ## reinicia los contenedores (vuelve a pasar por migraciones en entrypoint)
	$(DOCKER) compose -f $(COMPOSE_FILE) restart app

rebuild: ## reconstruye las imagenes y relanza
	$(DOCKER) compose -f $(COMPOSE_FILE) down
	$(DOCKER) compose -f $(COMPOSE_FILE) up -d --build --remove-orphans

ps: ## contenedores del stack
	$(DOCKER) ps --filter name=cont-$(PROJECT)-

logs: ## logs de los contenedores (follow)
	$(DOCKER) compose -f $(COMPOSE_FILE) logs -f

config: ## compose resuelto
	$(DOCKER) compose -f $(COMPOSE_FILE) config

ssh-be: ## shell en el contenedor (backend), como www-data en /app (muestra help de la consola)
	$(DOCKER) exec -it -u www-data -w /app cont-$(PROJECT)-app sh -c "bin/console help; exec sh"

health: ## health-check del endpoint
	curl -sf http://localhost:$(PORT)/health | jq .

# ──────────────────────────────────────────────
# Desarrollo local (sin Docker)
# ──────────────────────────────────────────────

dev: ## Run locally with dotnet (requires .NET 10 SDK)
	dotnet run --project TaskCSharp.csproj

dev-watch: ## Run with hot reload
	dotnet watch --project TaskCSharp.csproj

# ──────────────────────────────────────────────
# Base de datos / migraciones
# ──────────────────────────────────────────────

migrate: ## Run migrations (in container)
	$(DOCKER) exec -u www-data -w /app cont-$(PROJECT)-app bin/console run-migrations

migrate-local: ## Run migrations locally
	bin/console run-migrations

# ──────────────────────────────────────────────
# Consola / comandos
# ──────────────────────────────────────────────

console: ## Run console command (usage: make console c="help")
	$(DOCKER) exec -u www-data -w /app cont-$(PROJECT)-app bin/console $(c)

console-local: ## Run console command locally
	bin/console $(c)

# ──────────────────────────────────────────────
# Tests
# ──────────────────────────────────────────────

test: ## Run all tests (Docker test stage)
	$(DOCKER) build --target test -f docker/app/Dockerfile -t $(PROJECT):test .

test-local: ## Run all tests locally
	dotnet test TaskCSharp.sln

test-unit: ## Run unit tests only (filter by trait)
	$(DOCKER) build --target test --build-arg TEST_FILTER="Category=Unit" -f docker/app/Dockerfile -t $(PROJECT):test .

test-graphql: ## Run GraphQL tests only
	$(DOCKER) build --target test --build-arg TEST_FILTER="FullyQualifiedName~GraphQl" -f docker/app/Dockerfile -t $(PROJECT):test .

# ──────────────────────────────────────────────
# Calidad / lint
# ──────────────────────────────────────────────

format: ## Format code (dotnet format)
	dotnet format TaskCSharp.sln

format-check: ## Check formatting (CI)
	dotnet format TaskCSharp.sln --verify-no-changes

analyze: ## Run analyzers (dotnet build with analyzers)
	dotnet build TaskCSharp.sln --configuration Release /p:RunAnalyzers=true

# ──────────────────────────────────────────────
# Limpieza
# ──────────────────────────────────────────────

clean: ## Clean build artifacts
	dotnet clean TaskCSharp.sln
	rm -rf src/**/bin src/**/obj tests/**/bin tests/**/obj bin/Debug bin/Release bin/obj obj

clean-docker: ## Clean Docker (containers, volumes, images)
	$(DOCKER) compose -f $(COMPOSE_FILE) down -v --rmi all

# ──────────────────────────────────────────────
# E2E (fuera del repo, contra contenedor corriendo)
# ──────────────────────────────────────────────

e2e: ## Run e2e tests (requires task-js running against this back)
	@echo "Run from task-js: node e2e.mjs --api-host=host.docker.internal:$(PORT)"

# ──────────────────────────────────────────────
# Paridad con PHP (scripts en claude-tmp)
# ──────────────────────────────────────────────

parity-graphql: ## GraphQL error parity check vs PHP
	@echo "Requires PHP running on :9100 and this on :$(PORT)"
	@echo "Run: python C:\\projects\\claude-tmp\\task-cruds-graphql-flow\\parity_graphql_errors.py --php-port=9100 --replica-port=$(PORT)"