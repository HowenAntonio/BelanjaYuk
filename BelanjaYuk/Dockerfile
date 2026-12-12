FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["BelanjaYuk.csproj", "./"]
RUN dotnet restore "BelanjaYuk.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "BelanjaYuk.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BelanjaYuk.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "BelanjaYuk.dll"]