using EmployeeAnalyticsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAnalyticsAPI.Data
{
    public static class DbSeeder
    {
        private static readonly string[] FirstNames = {
            "Danish", "Anjum", "Rahul", "krish", "David", "Lisa", "Vaibhov", "kirti",
            "Mega", "Hera", "Bipul", "Lokesh", "Viru", "Virat",
            "Sachin", "Rohit", "Seraz", "KL_Rahul", "Rishab", "Hardik"
        };

        private static readonly string[] LastNames = {
            "Irfan", "Ghambir", "Zahir", "Umesh", "Bhumra", "Chahal", "Harisht",
            "Smith", "Dhavan", "Jadeja", "Starch", "Warner", "Joshon",
            "Britlee", "Anderson", "Decock", "Taylor", "Rasid", "Hidden", "Martin"
        };

        public static void Seed(ApplicationDbContext context)
        {
            // Clear existing data
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // Add Departments
            if (!context.Departments.Any())
            {
                var departments = new[]
                {
                    new Department { Name = "Engineering" },
                    new Department { Name = "Sales" },
                    new Department { Name = "HR" },
                    new Department { Name = "Finance" },
                    new Department { Name = "Marketing" },
                    new Department { Name = "Operations" }
                };
                context.Departments.AddRange(departments);
                context.SaveChanges();
            }

            // Add Employees and Salaries
            if (!context.Employees.Any())
            {
                var random = new Random();
                var departments = context.Departments.ToList();
                var employees = new List<Employee>();
                var salaries = new List<Salary>();

                // Create 8000 employees
                for (int i = 1; i <= 8000; i++)
                {
                    var department = departments[random.Next(departments.Count)];
                    var firstName = FirstNames[random.Next(FirstNames.Length)];
                    var lastName = LastNames[random.Next(LastNames.Length)];

                    var employee = new Employee
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        HireDate = DateTime.Now.AddDays(-random.Next(1, 3650)),
                        DepartmentId = department.Id
                    };
                    employees.Add(employee);
                }

                context.Employees.AddRange(employees);
                context.SaveChanges();

                // Add salaries for each employee
                foreach (var employee in employees)
                {
                    var departmentBaseSalary = employee.DepartmentId switch
                    {
                        1 => 80000m, // Engineering - higher base
                        2 => 60000m, // Sales
                        3 => 55000m, // HR
                        4 => 70000m, // Finance
                        5 => 58000m, // Marketing
                        _ => 50000m  // Operations
                    };

                    // Add some variance to salaries
                    var variance = random.Next(-15000, 25000);
                    var salaryAmount = departmentBaseSalary + variance;

                    var salary = new Salary
                    {
                        EmployeeId = employee.Id,
                        Amount = Math.Round(salaryAmount, 2),
                        EffectiveFrom = employee.HireDate,
                        EffectiveTo = null // Current salary
                    };
                    salaries.Add(salary);
                }

                context.Salaries.AddRange(salaries);
                context.SaveChanges();
            }
        }
    }
}