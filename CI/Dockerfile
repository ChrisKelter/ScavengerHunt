### docker image with dotnet and nodejs to run tests in ci
### build: docker build -t docker.uibk.ac.at:443/csav4726/dscp .
### push : docker push docker.uibk.ac.at:443/csav4726/dscp

# microsoft dotnet as base image
FROM mcr.microsoft.com/dotnet/sdk:6.0-alpine

# install node and openssl
RUN apk add --update nodejs npm openssl

# install chromium and selenium driver
RUN apk add --update chromium chromium-chromedriver

# install https test certificate
RUN dotnet dev-certs https

