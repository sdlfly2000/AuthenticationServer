# sudo docker image build -t authservice:last ../

FROM registry.activator.com/dotnet/aspnet:11.0
WORKDIR /app
COPY [".","."]
ENTRYPOINT ["dotnet","AuthService.dll","--urls","http://*:4200"]