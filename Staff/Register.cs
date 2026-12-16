
namespace StaffRegister; 

internal class Register
{
    private List<Employee> _employees; 


    public Register()
    {
        _employees = new List<Employee>(); 
    }

    public void AddEmployee(string name, decimal salary)
    {
        Employee employee = new Employee(name, salary); 
        _employees.Add(employee); 
    }

    public List<Employee> GetEmployees()
    {
        // ToDo: Not good way to do it
        return _employees; 
    }


}