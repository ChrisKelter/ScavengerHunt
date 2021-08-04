plugins {
  id("com.github.node-gradle.node") version "3.0.1"
  base
}

/*
node {
  /* gradle-node-plugin configuration
     https://github.com/srs/gradle-node-plugin/blob/master/docs/node.md
     Task name pattern:
     ./gradlew npm_<command> Executes an NPM command.
  */
  // Version of node to use.
  version = "14.17.4"

  // Version of npm to use.
  npmVersion = "7.20.3"

  // If true, it will download node using above parameters.
  // If false, it will try to use globally installed node.
  download = true
}


task<NpxTask>("buildProd") {
  dependsOn("npmInstall")
  command = "ng"
  setArgs(mutableListOf("build", "--prod"))
  inputs.files("package.json", "package-lock.json", "angular.json", "tsconfig.json", "tsconfig.app.json")
  inputs.dir("src")
  inputs.dir(fileTree("node_modules").exclude(".cache"))
  outputs.dir("www")
}
*/