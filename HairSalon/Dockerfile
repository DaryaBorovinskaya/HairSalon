FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["HairSalon.csproj", "."]
RUN dotnet restore "HairSalon.csproj"
COPY . .
RUN dotnet build "HairSalon.csproj" -c Release -o /app/build
RUN dotnet publish "HairSalon.csproj" -c Release -o /app/publish
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 7164
ENTRYPOINT ["dotnet", "HairSalon.dll"]
