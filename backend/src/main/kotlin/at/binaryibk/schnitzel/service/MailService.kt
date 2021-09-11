package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.config.FrontendConfig
import at.binaryibk.schnitzel.config.MailConfig
import at.binaryibk.schnitzel.model.User
import logger
import org.springframework.mail.javamail.JavaMailSender
import org.springframework.mail.javamail.MimeMessageHelper
import org.springframework.stereotype.Service
import javax.mail.MessagingException
import javax.mail.internet.InternetAddress

@Service
class MailService(
    private val mailSender: JavaMailSender,
    private val frontendConfig: FrontendConfig,
    private val mailConfig: MailConfig
) {
    fun sendResetMail(user: User) {
        val resetlink = frontendConfig.resetUrl + user.resetToken
        sendMail(
            to = user.email,
            subject = "Erstsemestrigentutorium - Passwort Zurücksetzen",
            content = """
                Um ihr Passwort zurückzusetzen öffnen Sie <a href="$resetlink">$resetlink</a>
                """.trimIndent()
        )
    }

    fun sendMail(to: String, subject: String, content: String) {
        val message = mailSender.createMimeMessage()
        val messageHelper = MimeMessageHelper(message, false, "utf-8")


        message.setContent(content, "text/html; charset=UTF-8")

        messageHelper.setSubject(subject)
        messageHelper.setTo(to)
        messageHelper.setFrom(InternetAddress(mailConfig.fromMail, mailConfig.fromName))

        try {
            mailSender.send(message)
            logger.info("email sent to $to ($subject)")
        } catch (e: MessagingException) {
            logger.error("sending email to $to failed ($subject)")
        }
    }
}

