namespace BusinessLayer.Services;

// Only these fields leave the business layer; user credentials and navigation properties stay private.
public record VacancyResult(int Id, string Title, string Description, int OwnerId);
