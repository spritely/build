FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble-amd64@sha256:18f02aea0d72255a99c7477c33cd4455edc1aa2bc610ac60278fe56d0880d9ca AS build
WORKDIR /app
COPY . .
RUN dotnet build TestProject

FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble-amd64@sha256:30c4b55c34a648083774dd3bd81459eebbf55e667e60b7e690035d5369f2f559
WORKDIR /app
COPY --from=build /app/TestProject/bin/Debug/net10.0 .
CMD ["dotnet", "TestProject.dll"]
