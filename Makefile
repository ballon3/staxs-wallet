SHELL := /bin/bash

API_DIR := apps/api
WEB_DIR := apps/web
DOCKER_IMAGE := staxs-wallet-api

.PHONY: install-dev run-api run-web docker-build docker-test clean

install-dev:
	dotnet restore $(API_DIR)
	npm install --prefix $(WEB_DIR)

run-api:
	dotnet run --project $(API_DIR)/Staxs.Wallet.Api/Staxs.Wallet.Api.csproj

run-web:
	cd $(WEB_DIR) && npm run dev

docker-build:
	docker build -f Dockerfile.railway -t $(DOCKER_IMAGE) .

docker-test: docker-build
	@echo "Starting temporary container..."
	@cid=$$(docker run -d -p 8080:8080 $(DOCKER_IMAGE)); \
	trap "docker rm -f $$cid >/dev/null" EXIT; \
	echo "Waiting for container health..."; \
	sleep 5; \
	curl -f http://localhost:8080/health && echo "\nHealth check succeeded";

clean:
	dotnet clean $(API_DIR)
	rm -rf $(WEB_DIR)/node_modules $(WEB_DIR)/dist
