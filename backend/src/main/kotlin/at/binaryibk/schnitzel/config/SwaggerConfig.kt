
package at.binaryibk.schnitzel.config
import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer
import springfox.documentation.builders.PathSelectors
import springfox.documentation.builders.RequestHandlerSelectors
import springfox.documentation.spi.DocumentationType
import springfox.documentation.spring.web.plugins.Docket

@Configuration
class SwaggerConfig : WebMvcConfigurer {

    @Bean
    fun api(): Docket = Docket(DocumentationType.SWAGGER_2)
        .select()
//        .apis(RequestHandlerSelectors.basePackage("at.binaryibk.schnitzel.controller"))
        .apis(RequestHandlerSelectors.any())
        .paths(PathSelectors.any())
        .build()
}
