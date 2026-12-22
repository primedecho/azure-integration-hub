FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/Integration.Domain/Integration.Domain.csproj src/Integration.Domain/
COPY src/Integration.Application/Integration.Application.csproj src/Integration.Application/
COPY src/Integration.Connectors/Integration.Connectors.csproj src/Integration.Connectors/
COPY src/Integration.Infrastructure/Integration.Infrastructure.csproj src/Integration.Infrastructure/
COPY src/Integration.Worker/Integration.Worker.csproj src/Integration.Worker/
RUN dotnet restore src/Integration.Worker/Integration.Worker.csproj
COPY src/ src/
RUN dotnet publish src/Integration.Worker/Integration.Worker.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Integration.Worker.dll"]
