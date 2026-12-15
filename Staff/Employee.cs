

/* Employee

Modells an emplyee with name and salary

*/

namespace StaffRegister; 


public class Employee{

    /*
    public string name; // HAS a name
    public decimal salary; // HAS a salary
    */


    public string Name { get; }
     public decimal Salary { get; }

    public Employee(string inputName, decimal inputSalary) // OR use int.Parse() for salary
    {
        Name = inputName; 
        Salary = inputSalary; 
    }



    public override string ToString() => $"{Name}|{Salary}";
    /*
    public override string ToString()
    {
        return $"{name} {salary}";
    }
    */
    
}