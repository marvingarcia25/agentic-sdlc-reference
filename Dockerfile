# Multi-stage build for the GetQuote isolated-worker Azure Function.
# Build stage compiles and publishes the app; the run stage uses the
# lightweight Azure Functions .NET 8 isolated worker base image.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/GetQuote/GetQuote.csproj src/GetQuote/
RUN dotnet restore src/GetQuote/GetQuote.csproj

COPY src/GetQuote/ src/GetQuote/
RUN dotnet publish src/GetQuote/GetQuote.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated8.0 AS run

# AzureWebJobsScriptRoot/FUNCTIONS_WORKER_RUNTIME are required by the
# Functions host to locate and load the isolated worker payload.
ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true \
    FUNCTIONS_WORKER_RUNTIME=dotnet-isolated

# Functions HTTP extension listens on 8080 inside the container; matches
# the port exposed by k8s/service.yaml.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

WORKDIR /home/site/wwwroot
COPY --from=build /app/publish .
