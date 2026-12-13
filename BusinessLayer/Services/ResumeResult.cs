namespace BusinessLayer.Services;

// Only these fields leave the business layer; user credentials and navigation properties stay private.
public record ResumeResult(int Id, string Position, string Description, int OwnerId);
