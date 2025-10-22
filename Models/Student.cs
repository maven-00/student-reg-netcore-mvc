namespace student_reg_netcore_mvc.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string? Course { get; set; }
    }
}
