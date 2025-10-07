// See https://aka.ms/new-console-template for more information

/*public class Operations
{
    //public static int Add(int a, int b) => a + b; //LAMBDA EXPRESSION
    
    //static anonymous function
    public static Func<int, int, int> Addition = (a, b) => a + b;
    public static Func<int, int, int> Subtract = (a, b) => a - b;
    public static Func<int, int, int> Multiply = (a, b) => a * b;
    public static Func<int, int, int> Divide = (a, b) => a / b;
}*/



public class Program
{
    public static void Main()
    {
        /*int a = 10;
        int b = 5;

        Console.WriteLine($"Add: {Operations.Addition(a, b)}");
        Console.WriteLine($"Subtract: {Operations.Subtract(a, b)}");
        Console.WriteLine($"Multiply: {Operations.Multiply(a, b)}");
        Console.WriteLine($"Divide: {Operations.Divide(a, b)}");*/
        
        int[] numbers = { -10, -2, 0, 3, 4, 5 };
        
        //Usual apporach to work with arrays
        var minPositive = int.MaxValue;
        
        /*
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] < minPositive)
            {
                minPositive = numbers[i];
            }
        }
        
        Console.WriteLine(minPositive);
        */
        
        //Lambda Apporach
         Console.WriteLine(numbers.Min());
        
         //More about lambda expressions will be covered in LINQ section in courses
    }
}