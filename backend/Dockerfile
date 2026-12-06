FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/InvoiceGenerator.Api/InvoiceGenerator.Api.csproj src/InvoiceGenerator.Api/
RUN dotnet restore src/InvoiceGenerator.Api/InvoiceGenerator.Api.csproj

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/InvoiceGenerator.Api/InvoiceGenerator.Api.csproj \
    --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir /keys && chown "$APP_UID" /keys
COPY --from=build /app ./

USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "InvoiceGenerator.Api.dll"]
