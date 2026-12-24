#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/EngineeringLibrary.WorkerServices/EngineeringLibrary.WorkerServices.csproj", "src/EngineeringLibrary.WorkerServices/"]
COPY ["src/EngineeringLibrary.Core/EngineeringLibrary.Core.csproj", "src/EngineeringLibrary.Core/"]
COPY ["src/EngineeringLibrary.Common/EngineeringLibrary.Common.csproj", "src/EngineeringLibrary.Common/"]
RUN dotnet restore "src/EngineeringLibrary.WorkerServices/EngineeringLibrary.WorkerServices.csproj"
COPY . .
WORKDIR "/src/src/EngineeringLibrary.WorkerServices"
RUN dotnet build "EngineeringLibrary.WorkerServices.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EngineeringLibrary.WorkerServices.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["src/EngineeringLibrary.WorkerServices/entrypoint.sh", "src/entrypoint.sh"]
COPY ["src/EngineeringLibrary.WorkerServices/wait-for-it.sh", "src/wait-for-it.sh"]
CMD ["/bin/bash", "src/entrypoint.sh"]
