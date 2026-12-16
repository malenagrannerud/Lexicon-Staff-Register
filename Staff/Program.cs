namespace StaffRegister;

public class Program
{
    private static Register _register = new Register();  // only private members 
    
    static void Main(string[] args)
    {
        SeedEmployees(); // ToDo: Sätt en break point här, se vad som händer 

        while (true)
        {
            printMenu(); 
            
            switch (Console.ReadLine())
            {
                case "1":
                    AddInConsole(); 
                    break;
                case "2":
                    PrintRegister();
                    break;
                case "3":
                    return; // Avslutar Main och hela programmet
                default:
                    Console.WriteLine("Invalid choice. Enter 1, 2 or 3.");
                    break;
            }         
        }       
    }


    // *************************************************

     private static void SeedEmployees()
    {
        _register.AddEmployee("Ann Persson", 30000);
        _register.AddEmployee("Per Ek", 30000);
        _register.AddEmployee("Bo Persson", 20000);
        _register.AddEmployee("Ia Andersson", 10000);
    }
    
    private static void printMenu()
    {
        Console.WriteLine("\n--- STAFF REGISTER ---");
        Console.WriteLine("1. Add employee");
        Console.WriteLine("2. List employees");
        Console.WriteLine("3. Exit");
        Console.Write("Choice: ");
    }

    private static void AddInConsole()
    {
        Console.Write("Enter name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter salary [SEK]: ");
        decimal salary = decimal.Parse(Console.ReadLine()!);

        _register.AddEmployee(name, salary);
        Console.WriteLine($"{name} added.");
    }


    public static void PrintRegister()
    {
        Console.WriteLine($"\n{"NR "}{"NAME    "}{"SALARY [SEK]"}");
        foreach(Employee employee in _register.GetEmployees() )
        {
            Console.WriteLine(employee.ToString());
        }   
    }
}
