# ----- build stage -----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY HPCAA.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/out /p:UseAppHost=false
# ----- runtime stage -----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
# Render-এর ডিফল্ট পোর্ট 10000; 0.0.0.0-এ bind করাই
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
# (ঐচ্ছিক, ছোট crash dumps এড়াতে)
ENV DOTNET_EnableDiagnostics=0
COPY --from=build /app/out .
CMD ["dotnet", "HPCAA.dll"]
