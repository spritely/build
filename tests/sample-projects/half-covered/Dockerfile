FROM mcr.microsoft.com/dotnet/sdk:10.0.404-noble-amd64@sha256:ff4cfb62e462e1799984ddf29592e9ace7594fe66e1608367d358827653a5c54 AS build
WORKDIR /app
COPY . .
RUN dotnet build TestProject

FROM mcr.microsoft.com/dotnet/runtime:10.0.15-noble-amd64@sha256:723ca7619b70b00578c3e4b9b6772bd0797a4419e40b9c47fe2ba06809e95345
WORKDIR /app
COPY --from=build /app/TestProject/bin/Debug/net10.0 .
CMD ["dotnet", "TestProject.dll"]
