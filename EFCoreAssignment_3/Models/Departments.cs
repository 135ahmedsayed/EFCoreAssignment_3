namespace EFCoreAssignment_3.Models;
public class Departments
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public virtual ICollection<Employees> employees { get; set; }
}
