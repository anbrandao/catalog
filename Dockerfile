FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY catalog-api/catalog-api.csproj catalog-api/
COPY contracts/Contracts.csproj contracts/

RUN dotnet restore catalog-api/catalog-api.csproj

COPY catalog-api/ catalog-api/
COPY contracts/ contracts/

WORKDIR /src/catalog-api
RUN dotnet build catalog-api.csproj -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/catalog-api
RUN dotnet publish catalog-api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "catalog-api.dll"]