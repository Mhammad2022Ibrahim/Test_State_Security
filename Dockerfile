FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
COPY StateSecurityProjects/*.csproj ./StateSecurityProjects/
RUN dotnet restore ./StateSecurityProjects/StateSecurityProjects.csproj
COPY . .
RUN dotnet publish ./StateSecurityProjects/StateSecurityProjects.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "StateSecurityProjects.dll"]
