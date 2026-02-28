using FirstWebApi.Models;

namespace FirstWebApi.Data
{
    public static class DataProvider
    {
        public static List<Employee> Employees { get; set; } = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                Name = "John Doe",
                Email = "john@gmail.com",
                Position = "Software Engineer",
                Age = 30,
                Salary = 60000,
                PhotoPath = "images/john.png"
            },
            new Employee
            {
                Id = 2,
                Name = "Jane Smith",
                Email = "smith@mail.com",
                Position = "Project Manager",
                Age = 35,
                Salary = 80000,
                PhotoPath = "images/jane.png"
            },
        };
    }
}
