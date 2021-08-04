package at.binaryibk.schnitzel.filter

import at.binaryibk.schnitzel.service.InvalidAccessTokenException
import at.binaryibk.schnitzel.util.JWTTokenUtil
import org.springframework.http.HttpHeaders
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken
import org.springframework.security.core.Authentication
import org.springframework.security.core.context.SecurityContextHolder
import org.springframework.stereotype.Component
import org.springframework.web.filter.OncePerRequestFilter
import org.springframework.web.server.ResponseStatusException
import java.io.IOException
import javax.servlet.FilterChain
import javax.servlet.ServletException
import javax.servlet.http.HttpServletRequest
import javax.servlet.http.HttpServletResponse

/**
 * For any incoming request, this Filter class gets executed.
 * It checks if the request has a valid JWT token.
 * If it has a valid JWT Token, then it sets the authentication in context to
 * specify that the current user is authenticated.
 * Source: https://dzone.com/articles/spring-boot-security-json-web-tokenjwt-hello-world
 *
 * @author Christopher Kelter
 */
@Component
class JWTRequestFilter(private val tokenUtil: JWTTokenUtil) : OncePerRequestFilter() {
    @Throws(ServletException::class, IOException::class)
    override fun doFilterInternal(
        request: HttpServletRequest,
        response: HttpServletResponse,
        filterChain: FilterChain
    ) {
        logger.debug("Request to ${request.requestURI}")
        val token = getToken(request.getHeader(HttpHeaders.AUTHORIZATION))

        token?.let {
            tokenUtil.parseToken(it)?.let { jwt ->
                val authentication: Authentication =
                    UsernamePasswordAuthenticationToken(jwt.username, null, jwt.roles)
                SecurityContextHolder.getContext().authentication = authentication
            } ?: return response.sendError(InvalidAccessTokenException())
        } ?: logger.debug("no auth token present")

        filterChain.doFilter(request, response)
    }

    private fun getToken(header: String?): String? {
        if (header == null) return null
        val bearer = "Bearer "
        if (!header.startsWith(bearer)) return null
        return header.substring(bearer.length)
    }
}

private fun HttpServletResponse.sendError(exception: ResponseStatusException) {
    sendError(exception.status.value(), exception.reason)
}
