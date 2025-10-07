//Records

public record Person(string FirstName, string LastName);
/*public record Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}*/

/*var person1 = new Person
{
    FirstName = "John",
    LastName = "Doe"
};*/


/*person1.FirstName
person2.LastName*/

public static class Program
{
    public static void Main()
    {
        var person1 = new Person("John", "Doe");
        var person2 = new Person("Jane", "Doe");

        //person2.LastName = "Go Wild"; //ERROR: Init only attribute
        
        
        Console.WriteLine(person1 == person2); //false
        
        var (firstName, lastName) = person1; //Deconstruction
        Console.WriteLine($"FirstName: {firstName}, LastName: {lastName}");

        var person3 = person1 with { LastName = "Pork" };
        Console.WriteLine(person3);

    }
}

//Records are immutable classes. Once instantiated, cannot be modified.

//Copilot's answer
/*
 * Classes in C# are reference types used for defining objects with encapsulation, inheritance, and mutable state by default. Records, introduced in C# 9, are reference types optimized for immutable data and value-based equality.
   
   **Key differences:**
   - **Immutability:** Records are immutable by default; classes are mutable.
   - **Equality:** Records use value-based equality (two records with the same data are equal); classes use reference equality (two objects are only equal if they reference the same instance).
   - **Deconstruction:** Records support deconstruction out of the box.
   - **With-expressions:** Records support non-destructive mutation using `with` expressions.
   
   Use records for data-centric, immutable objects; use classes for objects with behavior and mutable state.
 */
