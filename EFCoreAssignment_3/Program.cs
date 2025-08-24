using System.Text.Json;
using EFCoreAssignment_3.Context;
using EFCoreAssignment_3.Models.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAssignment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Adding Related
            using var context = new CompanyDbContext();
            #region First_Way
            //var Dept1 = new Departments { Location = "Alex", Name = "Pubg1" };
            //var Dept2 = new Departments { Location = "Sohag", Name = "Pubg2" };
            //var Dept3 = new Departments { Location = "Shoubra", Name = "Pubg3" };
            //var Emp1 = new List<Employees>
            //{
            //    new () {Name = "Ahmed Sayed" , Email ="AhmedSayed@123" ,Address ="Alex" , departments =Dept1 },
            //    new () {Name = "Amera Mahmoud" , Email ="Amera@123" ,Address ="Sohag" , departments =Dept2 },
            //    new () {Name = "Maha Sabry" , Email ="Maha@023" ,Address ="Shoubra" , departments =Dept3 },
            //};
            //context.Employees.AddRange(Emp1);
            //context.SaveChanges();
            #endregion
            #region Second_Way && Remove && Insert
            //var Dept1 = new Departments { Location = "Alex", Name = "Pubg1" };
            //var Dept2 = new Departments { Location = "Sohag", Name = "Pubg2" };
            //var Dept3 = new Departments { Location = "Shoubra", Name = "Pubg3" };
            //var Emp1 = new List<Employees>
            //{
            //    new () {Name = "Mahamed Samir" , Email ="MOO@123" ,Address ="Alex" , DeptId = 1 },
            //    new () {Name = "Rahma Amr" , Email ="Rahoma@123" ,Address ="Alex" , DeptId = 1},
            //    new () {Name = "Salma" , Email ="Saloma@023" ,Address ="Alex"  , DeptId =1 },
            //};
            //Dept1.employees = Emp1;
            //context.Employees.AddRange(Emp1);
            //Remove it
            //var d = context.Departments.Where(id => id.Id == 4);
            //context.Departments.RemoveRange(d);
            //context.SaveChanges();
            //Insert at Dept1(id = 1)
            //var Emp1 = new List<Employees>
            //{
            //    new () {Name = "Mahamed Samir" , Email ="MOO@123" ,Address ="Alex" , DeptId = 1 },
            //    new () {Name = "Rahma Amr" , Email ="Rahoma@123" ,Address ="Alex" , DeptId = 1},
            //    new () {Name = "Salma" , Email ="Saloma@023" ,Address ="Alex"  , DeptId =1 },
            //};
            //context.Employees.AddRange(Emp1);
            //context.SaveChanges();
            #endregion

            #endregion

            #region Data Seeding
            //var data = File.ReadAllText(@"C:\Users\A7med_$ayed\OneDrive - Benha University (Faculty Of Computers & Information Technolgy)\Desktop\Entity-Framwork-Core\Sec3\EFCoreAssignment_3\EFCoreAssignment_3\Models\DataSeeding\test.json");
            //var airlines = JsonSerializer.Deserialize<List<Airline>>(data);
            //foreach (var airline in airlines)
            //{
            //    Console.WriteLine($"Airline: {airline.Name}");
            //    Console.WriteLine($"Address: {airline.Address}");
            //    Console.WriteLine($"Contact: {airline.Contact_person}");
            //}
            #endregion

            #region Apply Migrations
            //if(context.Database.GetPendingMigrations().Any())
            //    context.Database.Migrate();
            #endregion
            #region Join(Explicit Loading = 2 Request)
            //var e = context.Employees.First(f => f.Id == 1);
            //var d = context.Departments.First();
            ////referance
            //context.Entry(e).Reference(x => x.departments).Load();
            ////collection
            //context.Entry(d).Collection(x => x.employees).Load();
            //Console.WriteLine($"Employee Name: {e.Name}, Department: {e.departments.Name}");
            #endregion
            #region Join(Eager Loading = 1 Request)
            //var e = context.Employees
            //        .Include(x => x.departments)
            //        .FirstOrDefault(f => f.Id == 1);
            //Console.WriteLine($"Employee Name: {e.Name}, Department: {e.departments.Name}");
            #endregion
            #region Join(Lazy Loading)
            //var e = context.Employees.First(f => f.Id == 1);
            //Console.WriteLine(e.Id+ " " + e.Name + " " + e.departments.Name);
            #endregion
            #region Projection
            //var e = context.Employees.Select(e => new
            //{
            //    e.Id,
            //    e.Name,
            //    e.Email,
            //    e.Address,
            //    DepartmentName = e.departments.Name,
            //    DepartmentLocation = e.departments.Location,
            //});
            //foreach (var item in e)
            //{
            //    Console.WriteLine($"Id: {item.Id}, Name: {item.Name}, Email: {item.Email}, Address: {item.Address}, Department Name: {item.DepartmentName}, Department Location: {item.DepartmentLocation}");
            //}
            #endregion
            #region Filter Find(PK)
            var e = context.Employees.Find(2);
            if (e != null)
            {
                Console.WriteLine($"Id: {e.Id}, Name: {e.Name}, Email: {e.Email}, Address: {e.Address}, Department Id: {e.DeptId}");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
            #endregion
            Console.ReadLine();
        }
    }
}
