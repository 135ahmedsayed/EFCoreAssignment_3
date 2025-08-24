using EFCoreAssignment_3.Context;
using EFCoreAssignment_3.Models;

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
            Console.ReadLine();
        }
    }
}
