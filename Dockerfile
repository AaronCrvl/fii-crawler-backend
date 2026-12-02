FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY fiiCrawlerCore/fiiCrawlerCore.csproj fiiCrawlerCore/
COPY fiiCrawlerInfrastructure/fiiCrawlerInfrastructure.csproj fiiCrawlerInfrastructure/
COPY fiiCrawlerApi/fiiCrawlerApi.csproj fiiCrawlerApi/
RUN dotnet restore fiiCrawlerApi/fiiCrawlerApi.csproj
COPY fiiCrawlerCore/ fiiCrawlerCore/
COPY fiiCrawlerInfrastructure/ fiiCrawlerInfrastructure/
COPY fiiCrawlerApi/ fiiCrawlerApi/
RUN dotnet publish fiiCrawlerApi/fiiCrawlerApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build --chown=$APP_UID /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "fiiCrawlerApi.dll"]
