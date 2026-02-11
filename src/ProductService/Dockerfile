FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ProductService.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app
FROM base
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ProductService.dll"]
