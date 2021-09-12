package at.binaryibk.schnitzel.config

import org.springframework.context.annotation.Bean
import org.springframework.context.annotation.Configuration
import org.springframework.mail.javamail.JavaMailSender
import org.springframework.mail.javamail.JavaMailSenderImpl
import org.springframework.stereotype.Component
import java.util.*

@Component
class EmailConfig{
    @Bean
    fun javaMailSender(mailConfig: MailConfig): JavaMailSender =
        JavaMailSenderImpl().apply {
            host = mailConfig.host
            port = mailConfig.port
            username = mailConfig.username
            password = mailConfig.password
            javaMailProperties = Properties().apply {
                set("mail.transport.protocol", "smtp")
                set("mail.smtp.auth", mailConfig.password.isNotEmpty())
                set("mail.smtp.starttls.enable", "true")
            }
        }
}

