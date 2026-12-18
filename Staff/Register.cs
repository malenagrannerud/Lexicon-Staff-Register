
/* StaffRegister.Register.cs

Models a register of employees. Implements the interface IReadOnlyList


*/


namespace StaffRegister; 

internal class Register {
    
    private List<Employee> _employees; 

    public Register() {
        _employees = new List<Employee>(); 
    }

    public void AddEmployee(string name, decimal salary) {
        Employee employee = new Employee(name, salary); 
        _employees.Add(employee); 
    }

    public IReadOnlyList<Employee> GetEmployees() { // I
            return _employees.AsReadOnly();
        }
    /*
    public List<Employee> GetEmployees() {
        // Not good. Returns a poiner to List --> can be changed outside despite private
        return _employees; 
    }
    */
}
