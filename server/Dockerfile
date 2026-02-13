FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Avtobus1.sln", "./"]
COPY ["src/Avtobus1.Web/Avtobus1.Web.csproj", "src/Avtobus1.Web/"]
COPY ["src/Avtobus1.Application/Avtobus1.Application.csproj", "src/Avtobus1.Application/"]
COPY ["src/Avtobus1.Infrastructure/Avtobus1.Infrastructure.csproj", "src/Avtobus1.Infrastructure/"]
COPY ["src/Avtobus1.Domain/Avtobus1.Domain.csproj", "src/Avtobus1.Domain/"]
RUN dotnet restore "src/Avtobus1.Web/Avtobus1.Web.csproj"
COPY . .
RUN dotnet publish "src/Avtobus1.Web/Avtobus1.Web.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Avtobus1.Web.dll"]
