FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Removed the space from the filename to match your project
COPY ["TodoAPITest.csproj", "./"]
RUN dotnet restore "TodoAPITest.csproj"

COPY . .
RUN dotnet build "TodoAPITest.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TodoAPITest.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# DLL name must also match the project name exactly
ENTRYPOINT ["dotnet", "TodoAPITest.dll"]