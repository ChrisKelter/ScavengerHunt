namespace Schnitzel.Manager.Exception;

public class UserNotFoundException : System.Exception
{
    public UserNotFoundException(string message) : base(message)
    {
    }
}

public class EmailNotConfirmedException : System.Exception
{
    public EmailNotConfirmedException(string message) : base(message)
    {
    }
}

public class AuthenticationFailedException : System.Exception
{
    public AuthenticationFailedException(string message) : base(message)
    {
    }
}

public class InvalidTokenException : AuthenticationFailedException
{
    public InvalidTokenException(string message = "") : base("Invalid Token! " + message)
    {
    }
}