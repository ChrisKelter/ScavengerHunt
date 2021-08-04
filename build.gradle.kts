defaultTasks("build")

tasks.wrapper {
    description = "Regenerates the Gradle Wrapper files"
    gradleVersion = "7.1.1"
    distributionUrl = "https://services.gradle.org/distributions/gradle-${gradleVersion}-all.zip"
}

plugins {
    id("com.github.ben-manes.versions") version "0.39.0"
}

val packageStatics by tasks.registering(Copy::class) {
    dependsOn(":frontend:buildProd")
    delete("backend/src/main/resources/static")
    from("frontend/dist/")
    into("backend/src/main/resources/static")
}

val moveToBuildDir by tasks.registering(Copy::class){
    val inputJar = "backend/build/libs/backend-0.0.1-SNAPSHOT.jar"
    val outputJar = "app.jar"

    inputs.files(inputJar)
    outputs.file("$buildDir/$outputJar")

    from(inputJar)
    into("$buildDir/")
    rename { outputJar }

    doLast {
        println("full stack built and packed into $buildDir/$outputJar")
    }
}

val buildFullStack = task("buildFullStack") {
    group = "build"
    dependsOn(packageStatics)
    dependsOn(":backend:bootJar").mustRunAfter(packageStatics)
    dependsOn(moveToBuildDir).mustRunAfter(":backend:bootJar")
}

// apply(from = "deployment.gradle")
