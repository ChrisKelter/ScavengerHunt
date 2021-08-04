import org.apache.commons.logging.Log
import org.apache.commons.logging.LogFactory

val Any.logger: Log get() = LogFactory.getLog(javaClass)