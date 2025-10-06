// See https://aka.ms/new-console-template for more information

using Lab1;

class Program
{
    //function to determine if given string is a course, student or something else:
    static string DetermineType(object obj)
    {
        return obj switch
        {
            Student s => $"Student: Name={s.Name}, Age={s.Age}",
            Course c => $"Course: Title={c.Title}, Credits={c.Credits}",
            _ => "Unknown type"
        };
    }
    
    static void Main(string[] args)
    {
        var studentA = new Student(0, "John Doe", 21, new List<Course> {
            new Course("Python", 4),
            new Course("Machine Learning", 6),
            new Course("Artificial Intelligence", 6)
        });

        string courses = String.Join(",", studentA.Courses);
        
        Console.WriteLine(studentA + courses);
        
        //Clone the student and use with

        var studentB = studentA with { Courses = new List<Course>(studentA.Courses) {
            new Course("Security Information", 5),
        } };
        
        string coursesB = String.Join(",", studentB.Courses);
        Console.WriteLine(studentB + coursesB);
        
        //Declaring an Instructor class

        var instructor = new Instructor
        {
            Name = "John Doe",
            Departament = "Computer Science",
            Email = "john_doe@example.ro"
        };
        
        Console.WriteLine(instructor.ToString());
        
        Course course = new Course("Python", 4);
        
        Console.WriteLine(DetermineType(studentA)); // Should identify as Student
        Console.WriteLine(DetermineType(course)); // Should identify as Course
        Console.WriteLine(DetermineType("Unknown")); // Should identify as Unknown



        List<Course> courseList2 = new List<Course>
        {
            new Course("P.E.", 1),
            new Course("Introduction to .NET", 4),
            new Course("Python", 4),
            new Course("Probabilistic programming", 5),
            new Course("Security Information", 5),
            new Course("Artificial Intelligence", 6),
            new Course("Machine Learning", 6),
        };
        
        Func<int, bool> filterCredits = static credits => credits > 3;
        
        var filteredCourses = courseList2.Where(c => filterCredits(c.Credits)).ToList();
        
        Console.WriteLine(String.Join(", ", filteredCourses));
    }
}