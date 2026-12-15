namespace StaffRegister;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- STAFF REGISTER ---");

        var staffRegister = SeedEmployees();

        while (true)
        {
            Console.WriteLine("\n--- STAFF REGISTER ---");
            Console.WriteLine("1. Add employee");
            Console.WriteLine("2. List employees");
            Console.WriteLine("3. Exit");
            Console.Write("Choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddEmployee(staffRegister);
                    break;
                case "2":
                    PrintRegister(staffRegister);
                    break;
                case "3":
                    return; // Avslutar Main och hela programmet rent
                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2 or 3.");
                    break;
            }         
        }       
    }

     private static List<Employee> SeedEmployees() =>
    [
        new("Ann Persson", 30000),
        new("Per Ek", 30000),
        new("Bo Persson", 20000),
        new("Ia Andersson", 10000)
    ];

    

    private static void AddEmployee(List<Employee> register)
    {
        Console.Write("Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Salary (SEK): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal salary) || salary < 0)
        {
            Console.WriteLine("Invalid input. Must be a positive number.");
            return;
        }

        register.Add(new Employee(name, salary));
        Console.WriteLine($"{name} added.");
    }


    public static void PrintRegister(List<Employee> register)
    {
        Console.WriteLine($"\n{"Name", -20} {"Salary [sek]", 16}");
        foreach(Employee employee in register)
        {
            Console.WriteLine(employee);
        }   
    }
}
