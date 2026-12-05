# Build context must be the solution root (it needs FileManagementBusiness and FileManagementData):
#   from solution root:        docker build -f FileManagementAPI/Dockerfile -t filemanagementapi:v1 .
#   from FileManagementAPI/:   docker build -f Dockerfile -t filemanagementapi:v1 ..

# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files first for Docker layer caching
COPY *.sln global.json ./
COPY FileManagementAPI/*.csproj FileManagementAPI/
COPY FileManagementBusiness/*.csproj FileManagementBusiness/
COPY FileManagementData/*.csproj FileManagementData/

# Restore dependencies
RUN dotnet restore FileManagementAPI/FileManagementAPI.csproj

# Copy the remaining source code and publish
COPY . .
WORKDIR /src/FileManagementAPI
RUN dotnet publish FileManagementAPI.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copy published output from build stage
COPY --from=build /app/publish .

# Configure port (8080 is the .NET 9 default; change to 8081 only if your AKS Service targets 8081)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Run as non-root user (built into official .NET 9 images) for AKS security compliance
USER $APP_UID

ENTRYPOINT ["dotnet", "FileManagementAPI.dll"]