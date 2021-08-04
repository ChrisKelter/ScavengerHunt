package at.binaryibk.schnitzel.config

import org.springframework.context.annotation.Configuration
import org.springframework.core.io.ClassPathResource
import org.springframework.core.io.Resource
import org.springframework.web.servlet.config.annotation.EnableWebMvc
import org.springframework.web.servlet.config.annotation.ResourceHandlerRegistry
import org.springframework.web.servlet.config.annotation.ViewResolverRegistry
import org.springframework.web.servlet.config.annotation.WebMvcConfigurer
import org.springframework.web.servlet.resource.PathResourceResolver
import org.springframework.web.servlet.view.InternalResourceViewResolver


@Configuration
@EnableWebMvc
class WebMvcConfig : WebMvcConfigurer {
    override fun addResourceHandlers(registry: ResourceHandlerRegistry) {
        val cacheSeconds = 60 * 15
        registry
            .addResourceHandler("/**/*", "/")
            .addResourceLocations("classpath:/frontend/")
            .setCachePeriod(cacheSeconds)
            .resourceChain(true)
            .addResolver(SpaResolver)

        super.addResourceHandlers(registry)
    }

    object SpaResolver : PathResourceResolver() {
        override fun getResource(resourcePath: String, location: Resource): Resource {
            println("trying to get resource: path:$resourcePath location: ${location.description}")
            val requestedResource = location.createRelative(resourcePath)
            return when {
                requestedResource.exists() && requestedResource.isReadable -> requestedResource
                else -> ClassPathResource("/frontend/index.html")
            }
        }
    }

    // needed for swagger ui
    // https://github.com/springdoc/springdoc-openapi/issues/236#issuecomment-605653423
    override fun configureViewResolvers(registry: ViewResolverRegistry) {
        registry.viewResolver(InternalResourceViewResolver())
        super.configureViewResolvers(registry)
    }
}

