FROM SDK_IMAGE AS build
WORKDIR /src
COPY ["RmqApp.csproj", "./"]
RUN dotnet restore "RmqApp.csproj"
COPY . .
RUN dotnet publish "RmqApp.csproj" -c Release -o /app/publish

FROM ASPNET_IMAGE AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "RmqApp.dll"]
