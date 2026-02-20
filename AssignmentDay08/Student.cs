namespace AssignmentDay08
{

    /*
     The primary purpose of a copy constructor is to create a new object by copying the variables from an existing object of the same type. More specifically, it allows you, the developer, to control how that copy is made—ensuring that you perform a deep copy of any mutable reference types 
    (like arrays, lists, or custom objects) so that the new object and the original object
    do not accidentally share the same memory addresses.
     */
    public class GradeDetails
    {
        public string Score { get; set; }

        public GradeDetails(string score)
        {
            Score = score;
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Reference type attribute
        public GradeDetails Grade { get; set; }

        // Standard Constructor
        public Student(int id, string name, string score)
        {
            Id = id;
            Name = name;
            Grade = new GradeDetails(score);
        }

        // 2. COPY CONSTRUCTOR (Creates a Deep Copy)
        public Student(Student existingStudent)
        {
            this.Id = existingStudent.Id;
            this.Name = existingStudent.Name;
            // DEEP COPY: We create a brand new object in memory 
            this.Grade = new GradeDetails(existingStudent.Grade.Score);
        }

        // 3. Method to create a Shallow Copy using C#'s built-in tool
        public Student CreateShallowCopy()
        {
            // MemberwiseClone copies value types, but only copies 
            // the *references* (memory addresses) of reference types.
            return (Student)this.MemberwiseClone();
        }
    }
}


