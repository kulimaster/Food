namespace Food.Domain.Entities;

public class DailyLogEntry
{
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }
    
    public virtual FoodItem Item { get; set; }

    public DateTime LogDate { get; set; } = DateTime.Today;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
