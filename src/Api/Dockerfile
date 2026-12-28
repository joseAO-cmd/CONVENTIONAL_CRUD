ARG SDK_VERSION=11.0.101
ARG RUNTIME_VERSION=11.0.1
FROM mcr.microsoft.com/dotnet/sdk:${SDK_VERSION} AS build
ARG RUNTIME_FRAMEWORK=net11.0
WORKDIR /source
COPY . .
RUN dotnet publish src/Api/Api.csproj -c Release -o /out -p:RuntimeFramework=${RUNTIME_FRAMEWORK}
FROM mcr.microsoft.com/dotnet/aspnet:${RUNTIME_VERSION}
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_URLS=http://+:4000
EXPOSE 4000
ENTRYPOINT ["dotnet", "Api.dll"]
