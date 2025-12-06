FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Producer.csproj", "./"]
RUN dotnet restore "Producer.csproj"
COPY . .
RUN dotnet build "Producer.csproj" -c Release -o /app/build
RUN dotnet publish "Producer.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Producer.dll"]