
/* StaffRegister/Employee.cs

Models an employee with name, salary and salary level. 
Salary levels is calculated based on salary --> no set

*/

namespace StaffRegister; 
internal class Employee {

    public string Name { get; set; } // Property: When has get and set. PascalCase. 
    public decimal Salary { get; set; } // decimal, double --> small error 
    public SalaryLevel SalaryLevel => (Salary < 25000) ? SalaryLevel.Junior : SalaryLevel.Senior;
    
    // ternary-operator: (If condition is true) ? (pick this) : (else, pick this)
    
    /*
    public SalaryLevel SalaryLevel {
        get {
            if (Salary < 25000)
                return SalaryLevel.Junior;
            else
                return SalaryLevel.Senior; 
            }
    }
    */
    public Employee(string inputName, decimal inputSalary) {
        Name = inputName; 
        Salary = inputSalary; 
    }

    public override string ToString() => $"{Name, -20}{Salary, 10}{SalaryLevel}"; 
    // expression-bodied member: => replaces return, also {} not needed
    /*
    public override string ToString() {
        return $"{Name, -20}{Salary,8}{SalaryLevel}";
    }
    */
}
