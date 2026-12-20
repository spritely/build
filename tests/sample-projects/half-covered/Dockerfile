FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble-amd64@sha256:cfc63bfc6fbaab90db58e073df75f84b89b19fae78dcd685e4f4ab60a2de1e17 AS build
WORKDIR /app
COPY . .
RUN dotnet build TestProject

FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble-amd64@sha256:d2e9d801f90a8a4c487c19100eada169e983260bf5afc2076ab9616c54422a3e
WORKDIR /app
COPY --from=build /app/TestProject/bin/Debug/net10.0 .
CMD ["dotnet", "TestProject.dll"]
