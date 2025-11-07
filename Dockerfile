# Dockerfile para desarrollo con hot reload
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS development
WORKDIR /src

# Instalar dotnet-ef para migraciones (opcional)
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

# Copiar archivo de proyecto y restaurar dependencias
COPY MyApi/*.csproj ./MyApi/
RUN dotnet restore ./MyApi/MyApi.csproj

# Exponer el puerto
EXPOSE 8080

# Configurar variables de entorno para desarrollo
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:8080

# Comando por defecto (se sobrescribe en docker-compose)
CMD ["dotnet", "watch", "--project", "/src/MyApi/MyApi.csproj", "run"]

# ---------- Etapa de producción (comentada para desarrollo) ----------
# FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS production
# WORKDIR /app
# COPY --from=development /src/MyApi/bin/Release/net8.0/publish/ .
# EXPOSE 80
# ENTRYPOINT ["dotnet", "MyApi.dll"]
