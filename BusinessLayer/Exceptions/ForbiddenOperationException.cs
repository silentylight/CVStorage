namespace BusinessLayer.Exceptions;

public class ForbiddenOperationException(string message) : Exception(message);
