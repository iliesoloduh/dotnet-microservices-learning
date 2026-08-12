# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ProjectTracker.Api/ProjectTracker.Api.csproj", "ProjectTracker.Api/"]
COPY ["ProjectTracker.Application/ProjectTracker.Application.csproj", "ProjectTracker.Application/"]
COPY ["ProjectTracker.Domain/ProjectTracker.Domain.csproj", "ProjectTracker.Domain/"]
COPY ["ProjectTracker.Infrastructure/ProjectTracker.Infrastructure.csproj", "ProjectTracker.Infrastructure/"]

RUN dotnet restore "ProjectTracker.Api/ProjectTracker.Api.csproj"

COPY . .

WORKDIR "/src/ProjectTracker.Api"
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "ProjectTracker.Api.dll"]