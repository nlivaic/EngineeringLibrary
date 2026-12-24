#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/EngineeringLibrary.Api/EngineeringLibrary.Api.csproj", "src/EngineeringLibrary.Api/"]
COPY ["src/EngineeringLibrary.Data/EngineeringLibrary.Data.csproj", "src/EngineeringLibrary.Data/"]
COPY ["src/EngineeringLibrary.Common/EngineeringLibrary.Common.csproj", "src/EngineeringLibrary.Common/"]
COPY ["src/EngineeringLibrary.Core/EngineeringLibrary.Core.csproj", "src/EngineeringLibrary.Core/"]
RUN dotnet restore "src/EngineeringLibrary.Api/EngineeringLibrary.Api.csproj"
COPY . .
WORKDIR "/src/src/EngineeringLibrary.Api"
RUN dotnet build "EngineeringLibrary.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EngineeringLibrary.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EngineeringLibrary.Api.dll"]