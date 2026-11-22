# ---------- Stage 1: build the API with the .NET SDK ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the whole solution (WEBAPI, BLL, DAL, Domain) into the image
COPY . .

# Restore packages and publish the API project in Release mode
RUN dotnet publish WEBAPI/Hotel.csproj -c Release -o /app/publish

# ---------- Stage 2: small runtime image that only runs the API ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Inside the container the API listens on port 8080
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Hotel.dll"]
