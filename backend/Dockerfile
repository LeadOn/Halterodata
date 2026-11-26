# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, from the project files only, so that the layer is cached while dependencies do not change.
COPY global.json Directory.Build.props stylecop.json ./
COPY Halterodata-POC.Domain/Halterodata-POC.Domain.csproj Halterodata-POC.Domain/
COPY Halterodata-POC.Common/Halterodata-POC.Common.csproj Halterodata-POC.Common/
COPY Halterodata-POC.Application/Halterodata-POC.Application.csproj Halterodata-POC.Application/
COPY Halterodata-POC.Persistence/Halterodata-POC.Persistence.csproj Halterodata-POC.Persistence/
COPY Halterodata-POC.External/Halterodata-POC.External.csproj Halterodata-POC.External/
COPY Halterodata-POC.Presentation/Halterodata-POC.Presentation.csproj Halterodata-POC.Presentation/
RUN dotnet restore Halterodata-POC.Presentation/Halterodata-POC.Presentation.csproj

COPY . .
RUN dotnet publish Halterodata-POC.Presentation/Halterodata-POC.Presentation.csproj \
    --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# The ASP.NET image listens on 8080 and provides a non-root user.
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "Halterodata-POC.Presentation.dll"]
