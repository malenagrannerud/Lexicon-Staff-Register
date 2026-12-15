



/* 





*/

namespace StaffRegister;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- STAFF REGISTER ---");


        List<Employee> staffRegister = new List<Employee>(); 
        
        Employee e1 = new Employee("Ann Persson", "30 000");
         Console.WriteLine(e1);

        staffRegister.Add(e1); 

      

        foreach(Employee employee in staffRegister)
        {
            Console.WriteLine(employee);

        }




       Console.WriteLine("Input a new employee");
        string inputName = Console.ReadLine()!; 
        string inputSalary = Console.ReadLine()!;
        Employee e2 = new Employee(inputName, inputSalary)!; 
        staffRegister.Add(e2); 


    }
}
