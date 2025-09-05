using LinqLab02.Models;
using System.Collections.Generic;

namespace LinqLab02.Models
{
    public class EmployeeComparer : IEqualityComparer<Employee>
    {
        public bool Equals(Employee? x, Employee? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            return x.Id == y.Id && x.Name == y.Name && x.DeptName == y.DeptName && x.Salary == y.Salary;
        }

        public int GetHashCode(Employee obj)
        {
            return HashCode.Combine(obj.Id, obj.Name, obj.DeptName, obj.Salary);
        }
    }
}