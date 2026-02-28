FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore

RUN dotnet tool install --global dotnet-ef

# agregar tools al PATH
ENV PATH="$PATH:/root/.dotnet/tools"

CMD ["dotnet", "ef", "database", "update","--project", "src/HexaRestApi.Infrastructure","--startup-project", "src/HexaRestApi.API"]