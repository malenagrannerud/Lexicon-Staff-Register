namespace StaffRegister; 

internal class Robot {

        //Struktur på en klass
        //1. Privata fält
        //2. Publika properties
        //3. Konstruktorer
        //4. Methoder

  private string _name; //Privata fält
  private int _age;

  //Publika properties
  //Lite extra funktionalitet här, om vi sätter ett värde under 0 så sätts det automatiskt till 0.
  //Snippet propfull skapar en property med ett bakomliggande fält
        
  public int Age {
            get { return _age; }
            set {
                if (value < 0)
                    _age = 0;
                else
                _age = value;
            }
        }        

        //Autoproperty, om man inte behöver ha validering eller liknande direkt i propertyn.
        //Snippet prop
        //Inget set i detta fallet innebär att det inte går att sätta värdet utanför konstruktorn.
        //Hade vi haft en privat set hade det gått att sätta i klassen men inte utanför

        public int Salary { get; }

        //Static member: den del av objektet snarare än instanser --> har samma värde i hela applikationen
        //Kallas med Robot.Nr(objektet) (ej robot1.Nr(instansen))
        public static int Nr { get; set; }


        //Konstruktor
        //Snippet ctor
        //Fyller alla nya instanser med datan som anges vid skapandet av instansen. 
  public Robot(string name, int age, int salary){
    _name = name;
    Age = age;
    Salary = salary;
    Nr++; 
  }
  
  // Metoder: hämta och sätta värden av privata fält i detta fallet
  public string GetName(){
    return _name;
  }
  public void SetName(string name){
    _name = name; //Validation
  }

  public void SetSalary(int salary) {
    //Salary = salary; 
  }
}
