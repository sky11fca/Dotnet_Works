//pattern matching

object obj = "test";
if (obj is string s)
{
    Console.WriteLine(s);
}

if (obj is int i)
{
    Console.WriteLine(i);   
}

if(obj is not null and not int)
{
    Console.WriteLine($"obj not null and not int {obj}");
}

public record Person(string Name, int Age);

static partial class Program
{
    public static void Main()
    {
        Person person = new Person("John", 20);

        switch (person)
        {
            case Person p when p.Age <= 18:
                Console.WriteLine($"Too young! {p.Name} is a minor");
                break;
            case Person p when p.Age >= 18:
                Console.WriteLine($"Welcome {p.Name}");
                break;
            default:
                Console.WriteLine("Unknown person");
                break;
                
        }
    }
}

