namespace MedScheduler.Domain.Entities;

public class Patient : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; }
}
