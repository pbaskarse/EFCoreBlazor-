FROM microsoft.com AS build
WORKDIR /src
COPY ["EFCoreBlazor.csproj", "./"]
RUN dotnet restore "EFCoreBlazor.csproj"
COPY . .
RUN dotnet publish "EFCoreBlazor.csproj" -c Release -o /app/publish /p:UseAppHost=false
FROM microsoft.com AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "EFCoreBlazor.dll"]
