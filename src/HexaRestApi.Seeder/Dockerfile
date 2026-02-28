FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore

RUN dotnet publish src/HexaRestApi.Seeder/HexaRestApi.Seeder.csproj \
    -c Release \
    -o /app/out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .

ENTRYPOINT ["dotnet", "HexaRestApi.Seeder.dll"]