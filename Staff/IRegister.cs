
/* IRegister.cs
 * Implemented by Register.cs to define a contract for managing employees
 * without exposing the underlying storage implementation.
*/



namespace Staff; 

public interface IRegister{

  void AddEmployee(string name, decimal salary);
  void AddEmployee(Employee emp);
  IReadOnlyList<Employee> GetEmployees();
  
}
