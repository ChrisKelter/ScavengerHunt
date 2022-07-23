#!/bin/bash
# 1) Pull latest version
docker pull docker.uibk.ac.at:443/csav4726/schnitzel:latest
# 2) Stop container
docker stop schnitzel
# 3) remove container
docker rm schnitzel
# 4) Start new container
docker run -d -p 8080:80 --name schnitzel --restart=always --env ASPNETCORE_ENVIRONMENT=Development docker.uibk.ac.at:443/csav4726/schnitzel:latest
# 5) Remove all dangling (unused) images
docker image prune --force
