
/* Employee
Modells an emplyee with name and salary
*/

namespace StaffRegister; 

public class Employee{

    private string _name { get; set; } // Fields, camelCase
    public decimal salary { get; set; }
    const decimal TAXRATE = 1; 
    static int Nr { get; set; } // en del av en employee, 


    public Employee(string inputName, decimal inputSalary) 
    {
        _name = inputName; 
        salary = inputSalary; 
        Nr++; 
    }



    public override string ToString() => $"{Nr} {_name}    {salary}";

    /*
    public override string ToString()
    {
        return $"{Nr}{name}{salary}";
    }
    */
    
}