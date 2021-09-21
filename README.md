# Schnitzel


Built with spring boot and angular. 

## To run in prod:
 - build with `gradle buildFullStack`. This creates a `app.jar`in the `build` folder.
 - start mysql server with database user and password defined in [application-prod.yml](backend/src/main/resources/application-prod.yml)
 - run the application with `java -jar -Dspring.profiles.active=prod app.jar`
 
## To run in dev mode:
 - start mariadb server with database `schnitzel` user `root` and password `dbpass`.
 - start backend with `gradle bootRun --args='--spring.profiles.active=dev'`
 - start frontend with `npm run start`
 
 
 ### quick docker mysql server
 `docker run --name mariadb-schnitzel -e MYSQL_ROOT_PASSWORD=dbpass -e MYSQL_DATABASE=schnitzel -p 3306:3306 -d mariadb`

 ### quick docker mail test server
 `docker run -p 8025:8025 -p 1025:1025 mailhog/mailhog`
 
show mails at [http://localhost:8025](http://localhost:8025)