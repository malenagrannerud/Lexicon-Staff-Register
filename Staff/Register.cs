
/* StaffRegister.Register.cs

Models a register of employees. Implements IRegister


*/


namespace StaffRegister; 

internal class Register : IRegister {
    
    private List<Employee> _employees; 

    public Register() {
        _employees = new List<Employee>(); 
    }

    public void AddEmployee(string name, decimal salary) {
        Employee employee = new Employee(name, salary); 
        _employees.Add(employee); 
    }

    public IReadOnlyList<Employee> GetEmployees() { 
            return _employees.AsReadOnly();
        }
    /*
    public List<Employee> GetEmployees() {
        // Not good. Returns a poiner to List --> can be changed outside despite private
        return _employees; 
    }
    */
}
