namespace CodeFirst.DTOs;

public class ComponentWithQuantityDto
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int Amount { get; set; }
}