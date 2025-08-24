namespace EFCoreAssignment_3.Models;
internal class Departments
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public ICollection<Employees> employees { get; set; }
}
