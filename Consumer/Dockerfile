FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Consumer.csproj", "./"]
RUN dotnet restore "Consumer.csproj"
COPY . .
RUN dotnet build "Consumer.csproj" -c Release -o /app/build
RUN dotnet publish "Consumer.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Consumer.dll"]