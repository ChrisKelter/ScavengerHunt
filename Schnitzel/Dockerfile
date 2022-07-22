FROM mcr.microsoft.com/dotnet/aspnet:6.0
#WORKDIR /app
EXPOSE 80
EXPOSE 443

#FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
#WORKDIR /src
#COPY ["ArithmeticService/ArithmeticService.csproj", "ArithmeticService/"]
#RUN dotnet restore "ArithmeticService/ArithmeticService.csproj"
COPY . .
#WORKDIR "/src/ArithmeticService"
#RUN dotnet build "ArithmeticService.csproj" -c Release -o /app/build

#FROM build AS publish
#RUN dotnet publish "ArithmeticService.csproj" -c Release -o /app/publish

#FROM base AS final
COPY app/publish app/
WORKDIR /app
#COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ArithmeticService.dll"]
