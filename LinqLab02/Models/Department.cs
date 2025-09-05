namespace LinqLab02.Models
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public override string ToString()
        {
            return $"DeptId: {DeptId}, DeptName: {DeptName}";
        }
    }
}