#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/EngineeringLibrary.Migrations/EngineeringLibrary.Migrations.csproj", "src/EngineeringLibrary.Migrations/"]
RUN dotnet restore "src/EngineeringLibrary.Migrations/EngineeringLibrary.Migrations.csproj"
COPY . .
WORKDIR "/src/src/EngineeringLibrary.Migrations"
RUN dotnet build "EngineeringLibrary.Migrations.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EngineeringLibrary.Migrations.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EngineeringLibrary.Migrations.dll"]
