namespace VPLAssistPlus
{
    public class Student
    {
        // Properties
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Program { get; set; } = string.Empty;
        public int Semester { get; set; }
        public double Marks { get; set; }

        // Default constructor for JSON serialization
        public Student() { }

        // Parameterized constructor
        public Student(int id, string fullName, string program, int semester, double marks)
        {
            Id = id;
            FullName = fullName;
            Program = program;
            Semester = semester;
            Marks = marks;
        }

        // Basic validation logic
        public bool IsValid(out string errorMessage)
        {
            if (Id <= 0)
            {
                errorMessage = "ID must be a positive integer.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(FullName))
            {
                errorMessage = "Full Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Program))
            {
                errorMessage = "Please select a Program.";
                return false;
            }
            if (Semester < 1 || Semester > 8)
            {
                errorMessage = "Semester must be between 1 and 8.";
                return false;
            }
            if (Marks < 0 || Marks > 100)
            {
                errorMessage = "Marks must be between 0 and 100.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}
