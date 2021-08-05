package at.binaryibk.schnitzel.config

import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import springfox.documentation.builders.PathSelectors
import springfox.documentation.builders.RequestHandlerSelectors
import springfox.documentation.service.ApiKey
import springfox.documentation.service.AuthorizationScope
import springfox.documentation.service.SecurityReference
import springfox.documentation.service.SecurityScheme
import springfox.documentation.spi.DocumentationType
import springfox.documentation.spi.service.contexts.SecurityContext
import springfox.documentation.spring.web.plugins.Docket


@Configuration
class SwaggerConfig {

    @Bean
    fun api(): Docket = Docket(DocumentationType.SWAGGER_2)
        .securityContexts(listOf(securityContext()))
        .securitySchemes(listOf(apiKey()))
        .select()
        .apis(RequestHandlerSelectors.basePackage("at.binaryibk.schnitzel.controller"))
        .paths(PathSelectors.any())
        .build()

    private fun apiKey(): SecurityScheme =
        ApiKey("JWT", "Authorization", "header")

    private fun securityContext(): SecurityContext =
        SecurityContext.builder().securityReferences(defaultAuth()).build()

    private fun defaultAuth(): List<SecurityReference> {
        val authorizationScope = AuthorizationScope("global", "accessEverything")
        return listOf(SecurityReference("JWT", arrayOf(authorizationScope)))
    }
}
