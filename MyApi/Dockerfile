# Etapa base de desarrollo
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS development
WORKDIR /src

# Instalar dotnet-ef (opcional)
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

# Copiar todo el código fuente (no solo el .csproj)
COPY . .

# Restaurar dependencias
RUN dotnet restore MyApi/MyApi.csproj

# Exponer el puerto usado por la app
EXPOSE 8080

# Configurar entorno de desarrollo y puerto de escucha
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:8080

# Comando por defecto: dotnet watch
CMD ["dotnet", "watch", "--project", "MyApi/MyApi.csproj", "run"]

# ---------- Etapa de producción (comentada para desarrollo) ----------
# FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS production
# WORKDIR /app
# COPY --from=development /src/MyApi/bin/Release/net8.0/publish/ .
# EXPOSE 80
# ENTRYPOINT ["dotnet", "MyApi.dll"]
