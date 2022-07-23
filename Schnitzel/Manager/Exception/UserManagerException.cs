namespace Schnitzel.Manager.Exception;

public class UserManagerException
{
    public class CreateUserFailed: System.Exception 
    {
        public CreateUserFailed(string message): base(message) 
        {
            
        }
    }
    
    public class AddRoleToUserFailed: System.Exception
    {
        public AddRoleToUserFailed(string message) : base(message)
        {
            
        }
    }
}