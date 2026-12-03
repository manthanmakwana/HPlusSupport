# Stage 1: Build and Publish using the full .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies first (optimizes Docker layer caching)
COPY ["HPlusSport.API.csproj", "./"]
RUN dotnet restore "HPlusSport.API.csproj"

# Copy the rest of the source code and publish in Release mode
COPY . .
RUN dotnet publish "HPlusSport.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Create the lean production runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# .NET 8+ containers listen on port 8080 by default (non-root user)
EXPOSE 8080

# Copy only the compiled output from the build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "HPlusSport.API.dll"]