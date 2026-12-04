namespace Recept.Models;

/// <summary>
/// En receptkategori, till exempel "Middag" eller "Efterrätt".
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int? MaxPerWeek { get; set; }
}
