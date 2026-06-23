# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY LogisticsPlatform.sln ./
COPY src/Logistics.Domain/Logistics.Domain.csproj src/Logistics.Domain/
COPY src/Logistics.Application/Logistics.Application.csproj src/Logistics.Application/
COPY src/Logistics.Infrastructure/Logistics.Infrastructure.csproj src/Logistics.Infrastructure/
COPY src/Logistics.API/Logistics.API.csproj src/Logistics.API/

RUN dotnet restore src/Logistics.API/Logistics.API.csproj

COPY src/ ./src/
RUN dotnet publish src/Logistics.API/Logistics.API.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Logistics.API.dll"]
