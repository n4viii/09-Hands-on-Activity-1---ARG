namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentId;
        private string firstName;
        private string lastName;

        public StudentInfo(string studentId, string firstName, string lastName)
        {
            this.studentId = studentId;
            this.firstName = firstName;
            this.lastName = lastName;
        }

        // ✅ These property names MUST match Form1.cs
        public string StudentId
        {
            get { return studentId; }
        }

        public string FirstName
        {
            get { return firstName; }
        }

        public string LastName
        {
            get { return lastName; }
        }
    }
}
