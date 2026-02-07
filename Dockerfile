FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln ./
COPY SocialDBViewer.Domain/SocialDBViewer.Domain.csproj ./SocialDBViewer.Domain/
COPY SocialDBViewer.Application/SocialDBViewer.Application.csproj ./SocialDBViewer.Application/
COPY SocialDBViewer.Infrastructure/SocialDBViewer.Infrastructure.csproj ./SocialDBViewer.Infrastructure/
COPY SocialDBViewer.Presentation/SocialDBViewer.Presentation.csproj ./SocialDBViewer.Presentation/

RUN dotnet restore

COPY . .

WORKDIR /src/SocialDBViewer.Presentation
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y postgresql-client && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

RUN groupadd -r appuser && useradd -r -g appuser appuser \
    && chown -R appuser:appuser /app
USER appuser

ENTRYPOINT ["dotnet", "SocialDBViewer.Presentation.dll"]
