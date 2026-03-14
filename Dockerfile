FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MandarPortfolio.API/ MandarPortfolio.API/
RUN dotnet publish MandarPortfolio.API/MandarPortfolio.API.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MandarPortfolio.API.dll"]