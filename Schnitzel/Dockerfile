FROM mcr.microsoft.com/dotnet/aspnet:6.0

EXPOSE 80
EXPOSE 443

COPY app/publish app/
WORKDIR /app
ENTRYPOINT ["dotnet", "Schnitzel.dll"]
#ENTRYPOINT ["/bin/bash"]
