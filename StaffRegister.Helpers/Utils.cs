
/* Utils.cs

Static helper class. Gets and validates user inputs. 

Uses IUI to make it testable (not locked to Console)


*/


using StaffRegister.Abstractions;

namespace StaffRegister.Helpers; 

public static class Util {
        public static string AskForString(string prompt, IUI ui) {
            string answer;
            bool success = false;
            do {
                ui.Print($"{prompt}: ");
                answer = ui.GetInput();

                if (string.IsNullOrWhiteSpace(answer))
                    ui.Print($"You must enter a valid {prompt}");
                else
                    success = true;

            }
            while (!success);

            return answer;
        }

        public static decimal AskForDecimal(string prompt, IUI ui){
            do {
                string input = AskForString(prompt, ui);

                if (decimal.TryParse(input, out decimal result)){
                    return result; 
                }
                else {
                    ui.Print($"Not a valid {prompt}");
                }
            }
            while (true);
        }
    }
