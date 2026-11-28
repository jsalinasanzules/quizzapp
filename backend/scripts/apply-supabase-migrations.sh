#!/usr/bin/env bash
set -euo pipefail

printf "Supabase database password: "
IFS= read -r -s SUPABASE_DB_PASSWORD
printf "\n"

if [[ -z "${SUPABASE_DB_PASSWORD}" ]]; then
  echo "No password provided. Nothing was changed." >&2
  exit 1
fi

export ConnectionStrings__DefaultConnection="Host=aws-0-us-east-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.gvaqeosjyucphcvbclfv;Password=${SUPABASE_DB_PASSWORD};SSL Mode=Require;Trust Server Certificate=true"
unset SUPABASE_DB_PASSWORD

dotnet ef database update \
  --project backend/src/FslQuiz.Api \
  --startup-project backend/src/FslQuiz.Api
