namespace LinqLab02.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class Female : User
    {
    }
    public class Male : User
    {
    }
}