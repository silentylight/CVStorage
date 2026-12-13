namespace DatabaseExceptions;

public class EmailAlreadyExistsException : Exception
{
    public EmailAlreadyExistsException(Exception? innerException = null)
        : base("This email is already registered.", innerException) 
    {
        
    }
}