namespace DataAccessLayer.Entities;

public class Resume
{
    public int Id { get; set; }
    public string Position { get; set; } = null!;
    public string Description { get; set; } = null!;
    
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public ICollection<Application> Applications { get; set; } = [];
}