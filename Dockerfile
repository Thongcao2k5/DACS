FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY MotoShop.sln ./
COPY src/MotoShop/MotoShop.csproj src/MotoShop/
COPY src/MotoShop.Business/MotoShop.Business.csproj src/MotoShop.Business/
COPY src/MotoShop.Data/MotoShop.Data.csproj src/MotoShop.Data/
RUN dotnet restore MotoShop.sln

# Copy remaining source and publish
COPY src/ src/
RUN dotnet publish src/MotoShop/MotoShop.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

# Ensure upload directories exist inside container
RUN mkdir -p wwwroot/uploads/avatars wwwroot/uploads/products wwwroot/uploads/blogs wwwroot/uploads/services wwwroot/uploads/deposits Logs

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "MotoShop.dll"]
