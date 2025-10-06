// See https://aka.ms/new-console-template for more information

//program that runs without main method

List<String> students = new List<string>();

Console.WriteLine("Insert a student name (type 'exit' to finish) :");
while (true)
{
    Console.Write("> ");
    string name = Console.ReadLine();
    if (name == "exit")
    {
        break;
    }
    students.Add(name);
}

Console.WriteLine("Students:" + string.Join(", ", students));