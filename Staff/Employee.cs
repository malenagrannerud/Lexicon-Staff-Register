

/* Staff/Employee

*/

namespace StaffRegister; 


public class Employee{
    public string name; 
    public string salary; // OR use int.Parse()

    public Employee(string inputName, string inputSalary)
    {
        name = inputName; 
        salary = inputSalary; 
    }

    public override string ToString()
    {
        return $"Name: {name}, Salary: {salary} sek";
    }
    
}