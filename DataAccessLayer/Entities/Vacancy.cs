namespace DataAccessLayer.Entities;

public class Vacancy
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    
    public int OwnerId { get; set; }
    public User Owner { get; set; }

    public ICollection<Application> Applications { get; set; } = new List<Application>();
}