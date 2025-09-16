// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        
        string[] a = {"C", "C++", "C#", "Java", "Python", "JavaScript", "Kotlin", "Rust", "Go", "C#"};
        
        for (int i = 0; i < a.Length; i++)
        {
            Console.WriteLine(a[i]);
        }
        
        Console.WriteLine("Willy Nilly! In this hell of a semester, I shall be learning " + a[9]);
    }
}