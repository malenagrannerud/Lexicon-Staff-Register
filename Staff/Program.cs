

namespace StaffRegister;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- STAFF REGISTER ---");

        List<Employee> staffRegister = new List<Employee>(); 
        fillList(staffRegister); // Test employers 

        bool isRunning = true; 
        while (isRunning)
        {

            Console.WriteLine("\n1. Add employee | 2. See all employees | 3. Exit");
            string menu = Console.ReadLine(); 

            switch (menu)
            {
                case "1":
                    AddEmployeeToRegister(staffRegister);
                    break;
                case "2":
                    PrintStaffRegister(staffRegister);
                    break;
                case "3":
                    Console.WriteLine("Bye!");
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice, please enter 1, 2 or 3.");
                    break;
            }        
        }       
    }



    public static void fillList(List<Employee> aRegister)
    {
        Employee e1 = new Employee("Ann Persson", "30 000");
        aRegister.Add(e1); 
        Employee e2 = new Employee("Per Ek", "30 000");
        aRegister.Add(e2); 
        Employee e3 = new Employee("Bo Persson", "20 000");
        aRegister.Add(e3); 
        Employee e4 = new Employee("Ia Andersson", "10 000");
        aRegister.Add(e4); 
        
    }


    public static void PrintStaffRegister(List<Employee> aRegister)
    {
        Console.WriteLine("\n--- EMPLOYEES ---");
        foreach (Employee employee in aRegister)
        {
            Console.WriteLine(employee);
        }
    }


    public static void AddEmployeeToRegister(List<Employee> register)
    {
        Console.WriteLine("\nAdd a new employee:");
        Console.Write("Name: ");
        string inputName = Console.ReadLine() ?? "";

        Console.Write("Salary: ");
        string inputSalary = Console.ReadLine() ?? "";

        register.Add(new Employee(inputName, inputSalary));
        Console.WriteLine($"{inputName} has been added!");
    }

}
