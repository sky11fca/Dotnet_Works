//inheritance

public class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Animal sounds");
    }
}

public class Dog : Animal
{
    public override void Speak() //NOT WORKING
    {
        Console.WriteLine("Woof!");
    }
}