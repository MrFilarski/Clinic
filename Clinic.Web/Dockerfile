# Clinic.Web Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Clinic.Web/Clinic.Web.csproj", "Clinic.Web/"]
COPY ["Clinic.Core/Clinic.Core.csproj", "Clinic.Core/"]
RUN dotnet restore "Clinic.Web/Clinic.Web.csproj"
COPY . .
WORKDIR "/src/Clinic.Web"
RUN dotnet build "Clinic.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Clinic.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Clinic.Web.dll"]
