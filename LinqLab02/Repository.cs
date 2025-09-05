using LinqLab02.Models;
using System.Collections.Generic;

namespace LinqLab02.Data
{
    public class Repository
    {
        public List<Employee> Employees { get; }

        public Repository()
        {
            Employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John", DeptName = "HR", Salary = 4000 },
                new Employee { Id = 2, Name = "Jane", DeptName = "IT", Salary = 6000 },
                new Employee { Id = 3, Name = "Sam", DeptName = "IT", Salary = 5500 },
                new Employee { Id = 4, Name = "Anna", DeptName = "Finance", Salary = 7000 },
                new Employee { Id = 5, Name = "Mike", DeptName = "HR", Salary = 4500 },
                new Employee { Id = 6, Name = "Sara", DeptName = "Finance", Salary = 8000 },
                new Employee { Id = 7, Name = "Paul", DeptName = "IT", Salary = 5000 },
                new Employee { Id = 8, Name = "Kate", DeptName = "Finance", Salary = 7500 },
                new Employee { Id = 9, Name = "Jane", DeptName = "IT", Salary = 6000 }, // duplicate
                new Employee { Id = 10, Name = "John", DeptName = "HR", Salary = 4000 } // duplicate
            };
        }
    }
}
