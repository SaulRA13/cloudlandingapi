# Utiliza una imagen base de .NET SDK para la compilación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia los archivos del proyecto y restaura las dependencias
COPY *.csproj ./
RUN dotnet restore

# Copia el resto de los archivos y compila la aplicación
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# Utiliza una imagen base de ASP.NET Core para la ejecución
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copia la aplicación compilada desde la etapa de compilación
COPY --from=build /app/publish .

# Expone el puerto 8080
EXPOSE 8080

# Define el punto de entrada de la aplicación
ENTRYPOINT ["dotnet", "myapp.dll"]