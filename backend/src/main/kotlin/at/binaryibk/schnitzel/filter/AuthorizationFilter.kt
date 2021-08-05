package at.binaryibk.schnitzel.filter

import at.binaryibk.schnitzel.service.AuthService
import org.springframework.http.HttpHeaders
import org.springframework.security.authentication.AuthenticationManager
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken
import org.springframework.security.core.context.SecurityContextHolder
import org.springframework.security.web.authentication.www.BasicAuthenticationFilter
import org.springframework.stereotype.Component
import java.io.IOException
import javax.servlet.FilterChain
import javax.servlet.ServletException
import javax.servlet.http.HttpServletRequest
import javax.servlet.http.HttpServletResponse

@Component
class AuthorizationFilter(private val authService: AuthService, authManager: AuthenticationManager) :
    BasicAuthenticationFilter(authManager) {

    @Throws(IOException::class, ServletException::class)
    override fun doFilterInternal(request: HttpServletRequest, response: HttpServletResponse, chain: FilterChain) {
        val header = request.getHeader(HttpHeaders.AUTHORIZATION)
        if (header != null) {
            val authentication = authenticate(header)
            SecurityContextHolder.getContext().authentication = authentication
        }
        chain.doFilter(request, response)
    }

    private fun authenticate(header: String): UsernamePasswordAuthenticationToken? {
        val bearer = "Bearer "
        if (!header.startsWith(bearer)) return null
        val token = header.substring(bearer.length)
        val accessToken = authService.validateAccessToken(token) ?: return null
        return UsernamePasswordAuthenticationToken(accessToken.username, null, accessToken.roles)
    }
}
