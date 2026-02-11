# Microservices Order Processing System

Event-driven order flow with API Gateway, Order Service, and Product Service. Designed for independent scaling, resilience, and database-per-service.

## Architecture

```
API Gateway (YARP) → /orders/* → OrderService
                 → /products/* → ProductService
```

- **ApiGateway**: YARP reverse proxy, routes to backend services
- **OrderService**: Order creation, status; own DB (SQLite demo)
- **ProductService**: Product catalog, inventory; own DB (SQLite demo)

## Run

```bash
# With Docker
docker-compose up -d

# Or locally (each service on different port)
cd src/OrderService && dotnet run     # 5001
cd src/ProductService && dotnet run   # 5002
cd src/ApiGateway && dotnet run       # 5000 (gateway)
```

## Tech Stack

- .NET 8, ASP.NET Core
- YARP (API Gateway)
- Polly (resilience)
- SQLite per service (SQL Server/Postgres ready)
- Docker, docker-compose

## Future: RabbitMQ, Payment Service, Saga

See `docs/BACKEND_PORTFOLIO_PROJECTS.md` in portfolio for full design.
