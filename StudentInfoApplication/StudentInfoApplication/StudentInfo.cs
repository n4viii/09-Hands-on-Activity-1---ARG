namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentId;
        private string firstName;
        private string lastName;

        public StudentInfo()
        {
            this.studentId = "";
            this.firstName = "";
            this.lastName = "";
        }

        public StudentInfo(string studentId, string firstName, string lastName)
        {
            this.studentId = studentId;
            this.firstName = firstName;
            this.lastName = lastName;
        }


        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }
    }
}
