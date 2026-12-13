namespace DatabaseExceptions;

public class ApplicationAlreadyExistsException(Exception? innerException = null)
    : Exception("An application or offer already exists for this resume and vacancy.", innerException);
