#!/bin/bash

set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROJECT_DIR"

echo "======================================"
echo "  SimpleApi — ASP.NET Core REST API"
echo "======================================"

# Parse flags
BUILD_ONLY=false
ENV="Development"

for arg in "$@"; do
  case $arg in
    --prod)    ENV="Production" ;;
    --build)   BUILD_ONLY=true ;;
    --help|-h)
      echo ""
      echo "Usage: ./run.sh [options]"
      echo ""
      echo "Options:"
      echo "  --prod     Run in Production environment"
      echo "  --build    Build only, do not run"
      echo "  --help     Show this help message"
      echo ""
      exit 0
      ;;
  esac
done

echo ""
echo "► Building project..."
dotnet build --configuration Release -v q

if [ "$BUILD_ONLY" = true ]; then
  echo "✔ Build complete."
  exit 0
fi

echo "✔ Build succeeded."

# ── Free the port if already in use ──────────────────────────────────────────
# Use grep with || true so set -e doesn't exit on no match
PORT=$(grep -oP '"applicationUrl":\s*"[^"]*:\K[0-9]+' Properties/launchSettings.json 2>/dev/null | head -1 || true)
PORT=${PORT:-5047}

EXISTING_PID=$(lsof -ti:"$PORT" 2>/dev/null || true)
if [ -n "$EXISTING_PID" ]; then
  echo ""
  echo "⚠  Port $PORT is in use (PID $EXISTING_PID). Stopping it..."
  kill -9 "$EXISTING_PID" 2>/dev/null || true
  sleep 1
  echo "✔ Port $PORT is now free."
fi

echo ""
echo "► Starting API in [${ENV}] mode on port ${PORT}..."
echo "  Press Ctrl+C to stop."
echo ""

ASPNETCORE_ENVIRONMENT=$ENV dotnet run --no-build --configuration Release
