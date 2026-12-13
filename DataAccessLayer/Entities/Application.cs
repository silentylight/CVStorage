namespace DataAccessLayer.Entities;

public class Application
{
    public int Id { get; set; }
    
    public int VacancyId { get; set; }
    public Vacancy FromVacancy { get; set; } = null!;
    
    public int ResumeId { get; set; }
    public Resume FromResume { get; set; } = null!;

    public string Type { get; set; } = null!;
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public DateTime? FinishedAt { get; set; }

}
    
