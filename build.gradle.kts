defaultTasks("build")

tasks.wrapper {
    description = "Regenerates the Gradle Wrapper files"
    gradleVersion = "7.1.1"
    distributionUrl = "https://services.gradle.org/distributions/gradle-${gradleVersion}-all.zip"
}

plugins {
    id("com.github.ben-manes.versions") version "0.39.0"
}


//
//task<Copy>("packageStatics") {
//    dependsOn(":frontend:buildProd")
//    delete("backend/src/main/resources/static")
//    from("frontend/www/")
//    into("backend/src/main/resources/static")
//}
//
//task<Copy>("moveToBuildDir") {
//    from("backend/build/libs/backend-0.0.1-SNAPSHOT.jar")
//    into("$buildDir/")
//    val jarName = "libapp.jar"
//    rename { jarName }
//    println("full stack built and packed into $buildDir/$jarName")
//}
//
//val buildFullStack = task("buildFullStack") {
//    group = "build"
//    dependsOn("packageStatics")
//    dependsOn(":backend:bootJar").mustRunAfter("packageStatics")
//    dependsOn("moveToBuildDir").mustRunAfter(":backend:bootJar")
//}

//apply(from = "deployment.gradle")