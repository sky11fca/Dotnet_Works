// init only properties

public class UserDTO
{
    //public string Name { get; set; } //Declaring getters and setters in C#
    //public int Age { get; set; }
    
    public string Name { get; init; } //Replacing the setters with init only
    public int Age { get; init; }

    //YOu can do this also. but is recommended to declare attributes as above
    /*private string name;
    private int age;
    
    public string getName(){
        return name;
    }
    public int getAge(){
        return age;
    }*/
}


public class Program
{
    public static void Main()
    {
        var user = new UserDTO
        {
            Name = "John",
            Age = 20
        };
        
        System.Console.WriteLine($"Name: {user.Name} Age: {user.Age}");

        //user.Name = "Jane"; //ERROR: Init-Only properties cannot be set after construction
    }
}

//same reaction as if it we have get and set

//What is the idea: Init-only properties can be defined only once. The closest thing to immutable properties in C# is init-only properties.