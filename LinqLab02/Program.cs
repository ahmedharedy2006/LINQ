using LinqLab02.Models;
using LinqLab02.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqLab02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var repo = new Repository();
            var employees = repo.Employees;

            // 1. First 4 Employees (Method Syntax)
            var first4 = employees.Take(4);
            Console.WriteLine("1. First 4 Employees:");
            foreach (var e in first4) Console.WriteLine(e);

            // 2. First 3 Employees with Salary > 5000 (Method Syntax)
            var first3Salary = employees.Where(e => e.Salary > 5000).Take(3);
            Console.WriteLine("\n2. First 3 Employees with Salary > 5000:");
            foreach (var e in first3Salary) Console.WriteLine(e);

            // 3. Last 4 Employees (Method Syntax)
            var last4 = employees.Skip(Math.Max(0, employees.Count - 4));
            Console.WriteLine("\n3. Last 4 Employees:");
            foreach (var e in last4) Console.WriteLine(e);

            // 4. Second 2 Employees (Method Syntax)
            var second2 = employees.Skip(1).Take(2);
            Console.WriteLine("\n4. Second 2 Employees:");
            foreach (var e in second2) Console.WriteLine(e);

            // 5. All Employees While Name length < 5 (Method Syntax)
            var whileNameLen = employees.TakeWhile(e => (e.Name?.Length ?? 0) < 5);
            Console.WriteLine("\n5. Employees While Name length < 5:");
            foreach (var e in whileNameLen) Console.WriteLine(e);

            // 6. Distinct Employees (IEqualityComparer, Method Syntax)
            var distinctEmps = employees.Distinct(new EmployeeComparer());
            Console.WriteLine("\n6. Distinct Employees:");
            foreach (var e in distinctEmps) Console.WriteLine(e);

            // 7. Name and Id of All Employees (Method Syntax)
            var nameId = employees.Select(e => new { e.Name, e.Id });
            Console.WriteLine("\n7. Name and Id of All Employees:");
            foreach (var e in nameId) Console.WriteLine($"Id: {e.Id}, Name: {e.Name}");

            // 8. Name and Id of All Employees (Query Syntax)
            var nameIdQuery = from e in employees select new { e.Name, e.Id };
            Console.WriteLine("\n8. Name and Id of All Employees (Query):");
            foreach (var e in nameIdQuery) Console.WriteLine($"Id: {e.Id}, Name: {e.Name}");

            // 9. Name and DeptName of All Employees (Query Syntax)
            var nameDeptQuery = from e in employees select new { e.Name, e.DeptName };
            Console.WriteLine("\n9. Name and DeptName of All Employees (Query):");
            foreach (var e in nameDeptQuery) Console.WriteLine($"Name: {e.Name}, Dept: {e.DeptName}");

            // 10. Name and DeptName of All Employees (Method Syntax)
            var nameDept = employees.Select(e => new { e.Name, e.DeptName });
            Console.WriteLine("\n10. Name and DeptName of All Employees:");
            foreach (var e in nameDept) Console.WriteLine($"Name: {e.Name}, Dept: {e.DeptName}");

            // 11. Group by DeptName (Method Syntax)
            var groupByDept = employees.GroupBy(e => e.DeptName);
            Console.WriteLine("\n11. Employees Grouped by DeptName:");
            foreach (var group in groupByDept)
            {
                Console.WriteLine($"Dept: {group.Key}");
                foreach (var e in group) Console.WriteLine($"  {e}");
            }

            // 12. Group by DeptName (Query Syntax)
            var groupByDeptQuery = from e in employees group e by e.DeptName;
            Console.WriteLine("\n12. Employees Grouped by DeptName (Query):");
            foreach (var group in groupByDeptQuery)
            {
                Console.WriteLine($"Dept: {group.Key}");
                foreach (var e in group) Console.WriteLine($"  {e}");
            }

            // 13. Min, Max, Avg Salary
            var minSalary = employees.Min(e => e.Salary);
            var maxSalary = employees.Max(e => e.Salary);
            var avgSalary = employees.Average(e => e.Salary);
            Console.WriteLine($"\n13. Min Salary: {minSalary}, Max Salary: {maxSalary}, Avg Salary: {avgSalary:F2}");

            // 14. Employees Where Salary < Avg Salary
            var belowAvg = employees.Where(e => e.Salary < avgSalary);
            Console.WriteLine("\n14. Employees with Salary < Avg Salary:");
            foreach (var e in belowAvg) Console.WriteLine(e);

            // 15. Set Operations on int lists
            var list1 = new List<int> { 1, 2, 3, 4, 5 };
            var list2 = new List<int> { 4, 5, 6, 7, 8 };
            Console.WriteLine("\n15. Set Operations:");
            Console.WriteLine($"Except: {string.Join(", ", list1.Except(list2))}");
            Console.WriteLine($"Concat: {string.Join(", ", list1.Concat(list2))}");
            Console.WriteLine($"Union: {string.Join(", ", list1.Union(list2))}");
            Console.WriteLine($"Intersect: {string.Join(", ", list1.Intersect(list2))}");

            // 16. Zip Operator
            var phones = new List<string> { "123", "456", "789" };
            var names = new List<string> { "Alice", "Bob", "Charlie" };
            var zipped = names.Zip(phones, (n, p) => $"{n}: {p}");
            Console.WriteLine("\n16. Zip Operator:");
            foreach (var z in zipped) Console.WriteLine(z);
        }
    }
}
