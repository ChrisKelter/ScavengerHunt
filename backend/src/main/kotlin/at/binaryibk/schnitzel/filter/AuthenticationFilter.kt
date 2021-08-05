package at.binaryibk.schnitzel.filter

import at.binaryibk.schnitzel.service.AuthService
import com.fasterxml.jackson.core.JsonParseException
import com.fasterxml.jackson.databind.ObjectMapper
import org.springframework.http.HttpStatus
import org.springframework.security.authentication.AuthenticationManager
import org.springframework.security.authentication.BadCredentialsException
import org.springframework.security.authentication.DisabledException
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken
import org.springframework.security.core.Authentication
import org.springframework.security.core.AuthenticationException
import org.springframework.security.web.authentication.UsernamePasswordAuthenticationFilter
import java.io.IOException
import javax.servlet.FilterChain
import javax.servlet.ServletException
import javax.servlet.http.HttpServletRequest
import javax.servlet.http.HttpServletResponse

class AuthenticationFilter(private val authService: AuthService, authenticationManager: AuthenticationManager) :
    UsernamePasswordAuthenticationFilter(authenticationManager) {
    init {
        this.setFilterProcessesUrl("/auth/login")
    }

    @Throws(AuthenticationException::class)
    override fun attemptAuthentication(
        req: HttpServletRequest,
        res: HttpServletResponse
    ): Authentication? {
        try {
            val request = ObjectMapper().readValue(req.inputStream, AuthRequest::class.java)
            val token = UsernamePasswordAuthenticationToken(request.username, request.password)
            return authenticationManager.authenticate(token)
        } catch (e: JsonParseException) {
            res.sendError(HttpStatus.UNAUTHORIZED.value(), "username and password required")
        } catch (e: DisabledException) {
            res.sendError(HttpStatus.UNAUTHORIZED.value(), "user is disabled")
        } catch (e: BadCredentialsException) {
            res.sendError(HttpStatus.UNAUTHORIZED.value(), "username or password incorrect")
        }
        return null
    }

    @Throws(IOException::class, ServletException::class)
    override fun successfulAuthentication(
        req: HttpServletRequest?, res: HttpServletResponse, chain: FilterChain?,
        auth: Authentication
    ) {
        val username = auth.name
        val response = authService.generateTokens(username)
        val responseString = ObjectMapper().writeValueAsString(response)
        res.writer.write(responseString)
        res.contentType = "application/json"
    }

    private class AuthRequest() {
        lateinit var username: String
        lateinit var password: String
    }
}
