namespace Food.Domain.Entities;

public class FoodItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Kcal { get; set; }
    public decimal Proteins { get; set; }
    public decimal Carbs { get; set; }
    public decimal Fats { get; set; }
    public List<string> Tags { get; set; } = new();
}
