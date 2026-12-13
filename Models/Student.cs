namespace LearningApplication.Models
{
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Std { get;set;}
        public List<Subject>Subjects { get;set; }
    }
}
