namespace LinqLab02.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? DeptName { get; set; }
        public decimal Salary { get; set; }
        public override string ToString() => $"Id: {Id}, Name: {Name}, Dept: {DeptName}, Salary: {Salary}";
    }
}