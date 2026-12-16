#!/bin/bash
# task-csharp entrypoint — runs migrations then starts the Functions host

set -e

echo "=== task-csharp entrypoint ==="
echo "APP_ENV: ${APP_ENV:-local}"
echo "DB_PATH: ${DB_PATH:-/app/data/task_cruds.sqlite}"

# Ensure data directory exists
mkdir -p /app/data /app/logs

# Run migrations using the console launcher
echo "Running migrations..."
./bin/console run-migrations

# Start the Azure Functions host
echo "Starting Functions host..."
exec /app/bin/api