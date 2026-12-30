FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY EMS.API/EMS.API.csproj .
RUN dotnet restore
COPY EMS.API/ .
RUN dotnet publish -c Release -o /out --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
COPY frontend/ wwwroot/
ENV EMS_DATA=/data
EXPOSE 8080
CMD ["sh","-c","exec dotnet EMS.API.dll --urls http://0.0.0.0:${PORT:-8080}"]
