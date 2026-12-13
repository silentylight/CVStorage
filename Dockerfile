FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY *.slnx .
COPY ["BusinessLayer/BusinessLayer.csproj", "BusinessLayer/"]
COPY ["DataAccessLayer/DataAccessLayer.csproj", "DataAccessLayer/"]
COPY ["PresentationLayer/PresentationLayer.csproj", "PresentationLayer/"]
RUN dotnet restore ApplicationAndCvStorage.slnx

COPY . .
RUN dotnet publish "./PresentationLayer/PresentationLayer.csproj" -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
EXPOSE 5036
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "PresentationLayer.dll"]