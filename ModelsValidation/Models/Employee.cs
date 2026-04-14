namespace ModelsValidation.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int DepartmentId { get; set; }   // Foreign Key

        public Department Department { get; set; }
    }
}
