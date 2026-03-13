# Etapa 1: Compilación
# Utiliza la imagen del SDK de .NET 9 para compilar la aplicación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

# Copia el archivo del proyecto y restaura las dependencias primero
# Esto aprovecha el almacenamiento en caché de capas de Docker
COPY *.csproj .
RUN dotnet restore

# Copia el resto del código fuente y compila la aplicación
COPY . .
RUN dotnet publish myapp.csproj -c Release -o /app/publish

# Etapa 2: Ejecución
# Utiliza la imagen de runtime de ASP.NET 9, que es más ligera
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copia la salida de la compilación desde la etapa de "build"
COPY --from=build /app/publish .

# Expone el puerto 8080. Cloud Run enviará las solicitudes a este puerto.
EXPOSE 8080

# Define el punto de entrada para ejecutar la aplicación
# Reemplaza 'myapp' con el nombre real de tu ensamblado si es diferente
ENTRYPOINT ["dotnet", "myapp.dll"]
