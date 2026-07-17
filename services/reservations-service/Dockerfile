FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["src/ReservationsService.Api/ReservationsService.Api.csproj", "src/ReservationsService.Api/"]

RUN dotnet restore "src/ReservationsService.Api/ReservationsService.Api.csproj"

COPY . .

WORKDIR "/src/src/ReservationsService.Api"

RUN dotnet publish "ReservationsService.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 4003

ENTRYPOINT ["dotnet", "ReservationsService.Api.dll"]