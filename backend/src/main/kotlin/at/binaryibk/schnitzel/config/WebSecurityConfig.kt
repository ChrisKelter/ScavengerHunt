package at.binaryibk.schnitzel.config

import at.binaryibk.schnitzel.filter.AuthenticationFilter
import at.binaryibk.schnitzel.filter.AuthorizationFilter
import at.binaryibk.schnitzel.model.UserRole
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import org.springframework.security.authentication.AuthenticationManager
import org.springframework.security.config.annotation.authentication.builders.AuthenticationManagerBuilder
import org.springframework.security.config.annotation.web.builders.HttpSecurity
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity
import org.springframework.security.config.annotation.web.configuration.WebSecurityConfigurerAdapter
import org.springframework.security.config.http.SessionCreationPolicy
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder
import org.springframework.security.crypto.password.PasswordEncoder
import javax.servlet.http.HttpServletResponse


@Configuration
@EnableWebSecurity
class WebSecurityConfig(
    private val userService: UserService,
    private val authService: AuthService,
) : WebSecurityConfigurerAdapter() {
    override fun configure(http: HttpSecurity) {
        http.run {
            csrf().disable()
            headers().frameOptions().disable()

            sessionManagement().sessionCreationPolicy(SessionCreationPolicy.STATELESS)

            authorizeRequests()
                .antMatchers("/api/public/**").permitAll()
                .antMatchers("/api/admin/**").hasAuthority(UserRole.ADMIN.name)
                .antMatchers("/api/**").hasAnyAuthority(UserRole.USER.name, UserRole.ADMIN.name)
                .anyRequest().permitAll()
            addFilter(AuthenticationFilter(authService, authenticationManager()))
            addFilter(AuthorizationFilter(authService, authenticationManager()))
            exceptionHandling().authenticationEntryPoint { _, response, authException ->
                response.sendError(HttpServletResponse.SC_UNAUTHORIZED, authException.message)
            }
        }
    }

    override fun configure(auth: AuthenticationManagerBuilder) {
        auth.userDetailsService(userService)
    }

    @Bean
    override fun authenticationManagerBean(): AuthenticationManager = super.authenticationManagerBean()
}

@Configuration
class Encoder {
    @Bean
    fun passwordEncoder(): PasswordEncoder = BCryptPasswordEncoder()
}
