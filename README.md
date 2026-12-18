# StaffRegister

Företag i resturangbranchen vill ha ett litet personalregister. De har två krav

1. Registret ska kunna ta emot och lagra anställda med namn och lön (via inmatning i konsolen, inget krav på persistent lagring).

2. Programmet ska kunna skriva ut registret i en konsol.


## Uppgift 1
Vilka klasser bör ingå i programmet? 

## Uppgift 2
Vilka attribut och metoder bör ingå i dessa klasser? 

## Uppgift 3
Skriv programmet 

Försök göra programmet så robust och framtidssäkert som möjligt! 
Ni får gärna lägga på extra funktionalitet!
Bonus för att implementera test! (men inte på bekostnad av att den andra koden blir 
lidande) 


## Lösning 
```text
PersonalRegisterLexNet2026.slnx                  (solution, binder ihop projekten)
│
├── PersonalRegisterLexNet2026/                  (huvudprojekt, körbart)
│   ├── PersonalRegisterLexNet2026.csproj
│   ├── Program.cs          startpunkt, skapar objekten
│   ├── Main.cs             menyloop
│   ├── Employee.cs
│   ├── Payroll.cs          implementerar IPayroll
│   ├── IPayroll.cs
│   ├── SalaryLevel.cs      enum
│   ├── Robot.cs            övningsexempel, används inte
│   └── ConsoleUI.cs        namespace .UI, implementerar IUI
│
├── PersonalRegisterLexNet2026_Abstractions/     (klassbibliotek)
│   ├── PersonalRegisterLexNet2026_Abstractions.csproj
│   └── IUI.cs
│
├── PersonalRegisterLexNet2026_Helpers/          (klassbibliotek)
│   ├── PersonalRegisterLexNet2026_Helpers.csproj
│   ├── Util.cs             AskForString, AskForUInt
│   └── MenuHelpers.cs      konstanterna A, P, Q
│
└── PersonalRegisterLexNet2026Tests/             (testprojekt)
    ├── PersonalRegisterLexNet2026Tests.csproj
    ├── UtilTests.cs
    └── MockUI.cs           namespace .UI, kan ligga här eller i huvudprojektet
```

```mermaid
classDiagram
    class IUI {
        <<interface>>
        +GetInput() string
        +Print(message) void
    }
    class ConsoleUI
    class MockUI
    class IPayroll {
        <<interface>>
        +AddEmployee(name, salary) void
        +AddEmployee(emp) void
        +GetEmployees() IReadOnlyList~Employee~
    }
    class Payroll
    class Employee {
        +Name string
        +Salary uint
        +SalaryLevel SalaryLevel
        +ToString() string
    }
    class SalaryLevel {
        <<enumeration>>
        Junior
        Senior
    }
    class Main {
        +Run() void
    }
    class Util {
        +AskForString(prompt, ui) string
        +AskForUInt(prompt, ui) uint
    }
    class Program

    IUI <|.. ConsoleUI
    IUI <|.. MockUI
    IPayroll <|.. Payroll
    Payroll o-- Employee : "0..*"
    Employee --> SalaryLevel
    Main --> IUI
    Main --> IPayroll
    Util ..> IUI
    Program ..> Main : skapar
```



### Uppgift 1: Kandidater för klasser (substantiv i texten): 
- Register. Hanterar lista av anställda. 
- Employee. Modellerar en anställd med attributen namn och lön. 
- ConsoleUI. Hanterar gränssnittet mot användaren

### Uppgift 2: Attribut och metoder i klasserna
- Register. Har: lista av Employees. Kan AddEmployee(), kan skriva ut registret ToString()
- Employee. Har: namn och lön. Kan skriva ut en employee ToString()
- ConsoleUI. Har: menyval. Kan AddEmployee() och PrintRegister()

### Robust, framtidssäkrad, testbar kod

#### Robusthet
- Validera input: Använd TryParse eller motsvarande i UI-lagret --> felaktiga inmatningar aldrig kraschar programmet.
- Validera i konstruktorn (t.ex. null, tomma strängar och negativa tal) --> ogiltiga objekt ej skapas.
- Hantera kantfall: Programmet ska funka även vid tomma listor, nollvärden eller oväntade menyval.
- Felmeddelanden: Ge användaren återkoppling vid fel istället för tekniska krascher.
  
#### Framtidssäkert
- Separera UI och logik: inga UI-anrop (som Console.WriteLine) i domän- eller logikklasser.
- Ett ansvar per klass (SRP) --> kan byta moduler utan att röra hela programmet
- Inkapsla fält och listor, exponera bara det som behövs via metoder eller skrivskyddade egenskaper.
- Rätt datatyper och tydlig namngivning. 
- DRY kod: Bryt ut upprepad logik till egna hjälpmetoder.
  
#### Testbart
- Testkoden ligger i ett separat projekt, ej i huvudprogrammet.
- Testerna körs direkt mot domän- och logikklasserna utan beroende till konsol eller filer.
- AAA struktur. Varje test är uppdelat i Arrange (förbered), Act (utför) och Assert (kontrollera).
- Testa normalfall ("happy path") och felscenario ("sad path") 
  
------------------------
Q: ToString() istället för Console.WriteLine
- --> Employee formaterar sin text, slipper veta att det är konsol som används.

Q: Get () Set() metoder

