package at.binaryibk.schnitzel.config

import at.binaryibk.schnitzel.filter.JWTRequestFilter
import at.binaryibk.schnitzel.model.UserRole
import org.springframework.beans.factory.annotation.Autowired
import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import org.springframework.security.authentication.AuthenticationManager
import org.springframework.security.config.Customizer
import org.springframework.security.config.annotation.authentication.builders.AuthenticationManagerBuilder
import org.springframework.security.config.annotation.web.builders.HttpSecurity
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity
import org.springframework.security.config.annotation.web.configuration.WebSecurityConfigurerAdapter
import org.springframework.security.config.http.SessionCreationPolicy
import org.springframework.security.core.userdetails.User
import org.springframework.security.core.userdetails.UserDetailsService
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder
import org.springframework.security.crypto.password.PasswordEncoder
import org.springframework.security.provisioning.InMemoryUserDetailsManager
import org.springframework.security.web.authentication.UsernamePasswordAuthenticationFilter
import javax.servlet.http.HttpServletResponse
import javax.sql.DataSource


@Configuration
@EnableWebSecurity
class WebSecurityConfig(val dataSource: DataSource, val jwtFilter: JWTRequestFilter) : WebSecurityConfigurerAdapter() {
    @Throws(Exception::class)
    override fun configure(http: HttpSecurity) {
        http.run {
            csrf().disable()

            sessionManagement().sessionCreationPolicy(SessionCreationPolicy.STATELESS)
            addFilterBefore(jwtFilter, UsernamePasswordAuthenticationFilter::class.java)

            authorizeRequests()
                .antMatchers("/api/**").fullyAuthenticated()
                .anyRequest().permitAll()

            formLogin(Customizer.withDefaults())

            exceptionHandling().authenticationEntryPoint { _, response, authException ->
                response.sendError(HttpServletResponse.SC_UNAUTHORIZED, authException.message)
            }
        }
    }

    @Autowired
    fun configureGlobal(auth: AuthenticationManagerBuilder) { //Configure roles and passwords via datasource
        //Configure roles and passwords via datasource
        auth.jdbcAuthentication().dataSource(dataSource)
            .usersByUsernameQuery("select username, encoded_password, enabled from user where username=?")
            .authoritiesByUsernameQuery("select user_username, roles from user_roles where user_username=?")
            .passwordEncoder(passwordEncoder())
    }

    @Bean
    fun passwordEncoder(): PasswordEncoder = BCryptPasswordEncoder()

    @Bean
    override fun authenticationManagerBean(): AuthenticationManager = super.authenticationManagerBean()

}