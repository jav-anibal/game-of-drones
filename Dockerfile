FROM node:22 AS web
WORKDIR /web
COPY src/GameOfDrones.Web/package*.json ./
RUN npm ci
COPY src/GameOfDrones.Web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY . .
RUN dotnet publish src/GameOfDrones.Api -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /out .
COPY --from=web /web/dist/game-of-drones-web/browser ./wwwroot
ENV PORT=8080
ENTRYPOINT ["dotnet", "GameOfDrones.Api.dll"]