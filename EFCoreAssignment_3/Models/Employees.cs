namespace EFCoreAssignment_3.Models;
internal class Employees
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; }  = string.Empty;
    public Departments departments { get; set; }
    public int DeptId { get; set; }
}
