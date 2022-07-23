# microsoft dotnet as base image
FROM mcr.microsoft.com/dotnet/sdk:6.0-alpine

# install node and openssl
RUN apk add --update nodejs npm openssl openssh-client

# install chromium and selenium driver
RUN apk add --update chromium chromium-chromedriver

# install https test certificate
RUN dotnet dev-certs https

