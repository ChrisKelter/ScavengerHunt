#!/bin/bash
# 1) Pull latest version
docker pull docker.uibk.ac.at:443/csav4726/schnitzel:latest
# 2) Stop container
if [ ! "$(docker ps -q -f name=schnitzel)" ]; then
    docker stop schnitzel
fi
# 3) remove container
if [ "$(docker ps -aq -f status=exited -f name=schnitzel)" ]; then
  # cleanup
  docker rm schnitzel
fi
# 4) Start new container
docker run -d -p 8080:80 --name schnitzel --restart=always --env ASPNETCORE_ENVIRONMENT=Development docker.uibk.ac.at:443/csav4726/schnitzel:latest
# 5) Remove all dangling (unused) images
docker image prune --force
