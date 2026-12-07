FROM node:24-alpine AS web-build
WORKDIR /web
COPY src/service-advice-web/package*.json ./
RUN npm ci
COPY src/service-advice-web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /source
COPY . .
RUN dotnet restore src/ServiceAdvice.Api/ServiceAdvice.Api.csproj
RUN dotnet publish src/ServiceAdvice.Api/ServiceAdvice.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=api-build /app/publish ./
COPY --from=web-build /web/dist ./wwwroot
RUN mkdir -p /app/data
ENV ASPNETCORE_URLS=http://+:8080
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/service-advice.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "ServiceAdvice.Api.dll"]
