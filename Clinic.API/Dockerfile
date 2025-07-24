# Clinic.API Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Clinic.API/Clinic.API.csproj", "Clinic.API/"]
COPY ["Clinic.Core/Clinic.Core.csproj", "Clinic.Core/"]
COPY ["Clinic.Data/Clinic.Data.csproj", "Clinic.Data/"]
RUN dotnet restore "Clinic.API/Clinic.API.csproj"
COPY . .
WORKDIR "/src/Clinic.API"
RUN dotnet build "Clinic.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Clinic.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Clinic.API.dll"]
