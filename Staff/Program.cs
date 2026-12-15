namespace StaffRegister;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- STAFF REGISTER ---");

        List<Employee> staffRegister = new List<Employee>(); 
        fillList(staffRegister); // Test employers 

        bool alternative = true; 
        while (alternative)
        {
            Console.Write("\n1. Add employee | 2. See employees | 3. Exit: ");
            string menu = Console.ReadLine() ?? ""; 

            if (menu == "1")
            {
                Console.Write("\nNew employee name: ");
                string inputName = Console.ReadLine()!;

                Console.Write("New employee salary: ");
                string inputSalary = Console.ReadLine()!;

                addEmployeeToRegister(staffRegister, inputName, inputSalary);
            }
            if (menu == "2")
            {
                printRegister(staffRegister); 
            }
            if (menu == "3")
            {
                Console.WriteLine("Bye!");
                alternative = false; 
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

    public static void printRegister(List<Employee> register)
    {
        Console.WriteLine($"\n{"Name", -20} {"Salary [sek]", 16}");
        foreach(Employee employee in register)
        {
            Console.WriteLine(employee);
        }   
    }

    public static void addEmployeeToRegister(List<Employee> register, string inputName, string inputSalary)
    {
        Employee newEmp = new Employee(inputName, inputSalary); 
        register.Add(newEmp); 
    }
}
