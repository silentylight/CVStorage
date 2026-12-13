namespace BusinessLayer.Services;

public record ApplicationResult(int Id, int ResumeId, int VacancyId, string Type, string Status, DateTime CreatedAt, DateTime? FinishedAt);
