

/* Staff/Employee

*/

namespace StaffRegister; 


public class Employee{
    public string name; // HAS a name
    public string salary; // HAS a salary

    public Employee(string inputName, string inputSalary) // OR use int.Parse() for salary
    {
        name = inputName; 
        salary = inputSalary; 
    }

    public override string ToString()
    {
        return $"Name: {name}, Salary: {salary} sek";
    }
    
}