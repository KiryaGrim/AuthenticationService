FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AuthenticationService/AuthenticationService.Presentation/AuthenticationService.Presentation.csproj", "AuthenticationService/AuthenticationService.Presentation/"]

RUN dotnet restore "AuthenticationService/AuthenticationService.Presentation/AuthenticationService.Presentation.csproj"

COPY . .

WORKDIR "/src/AuthenticationService/AuthenticationService.Presentation"
RUN dotnet publish "AuthenticationService.Presentation.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuthenticationService.Presentation.dll"]