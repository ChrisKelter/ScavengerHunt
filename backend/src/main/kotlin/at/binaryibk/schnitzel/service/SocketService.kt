package at.binaryibk.schnitzel.service

import org.springframework.messaging.simp.SimpMessagingTemplate
import org.springframework.stereotype.Service

@Service
class SocketService(private val template: SimpMessagingTemplate) {
    fun sendUpdate(teamId: String) = template.convertAndSend("/topic/game/$teamId", "update")
}