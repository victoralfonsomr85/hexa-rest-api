#!/bin/sh

echo "Levantando base de datos..."
docker compose up -d db

echo "Esperando a que la DB esté lista..."
sleep 10

echo "Ejecutando migraciones..."
docker compose run --rm migrations

sleep 10

echo "Ejecutando registro de andmin..."
docker compose run --rm seeder

echo "Levantando API..."
docker compose up -d api

echo "Deploy terminado."