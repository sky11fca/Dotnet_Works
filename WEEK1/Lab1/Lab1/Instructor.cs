namespace Lab1;

public class Instructor
{
    public string Name { get; init; }
    public string Departament { get; init; }
    public string Email { get; init; }

    public override string ToString()
    {
        return "Instructor: " + Name + " Departament: " + Departament + " Email: " + Email + "\n";
    }
}