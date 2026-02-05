using GestionDesDates;


namespace TestsManuelsGDates
{
    internal class Program
    {

        private static void Main()
        {
            Console.WriteLine("Début des tests : ");

            ExecuteTestsOnGetDayNumberInYear();

            Console.WriteLine("Tests terminés! ");
            Console.WriteLine("Appuyez sur une touche pour quitter.");
            Console.ReadKey();

        }

        /// <summary>
        /// This method runs a series of tests and displays the results in the console. It also
        /// handles any unhandled exceptions that occur during test execution and prompts the user before
        /// exiting. 
        /// </summary>
        private static void ExecuteTestsOnGetDayNumberInYear()
        {
            int testNumber = 0;
            int correctTests = 0;

            Console.WriteLine("*** Début des tests sur la fonction GetDayNumberInYear");

            try
            {
                correctTests += ExecuteTestInt(++testNumber, "Premier jour de l'annee", GDates.GetDayNumberInYear(1, 1, 2026), 1) ? 1 : 0;
                correctTests += ExecuteTestInt(++testNumber, "Jour 15/03/2026", GDates.GetDayNumberInYear(15, 3, 2026), 75) ? 1 : 0;
                correctTests += ExecuteTestInt(++testNumber, "Dernier jour de l'annee", GDates.GetDayNumberInYear(31, 12, 2026), 365) ? 1 : 0;
                correctTests += ExecuteTestInt(++testNumber, "Date impossible", GDates.GetDayNumberInYear(0, 12, 2026), 365) ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
                Console.WriteLine($"Les tests se sont terminés sur une exception non gérée au test # {testNumber}");
                Console.WriteLine(ex.Message);
                Console.WriteLine("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");

                Console.ResetColor();

                Console.WriteLine($"Succès : {correctTests}");
                Console.WriteLine($"Tests exécutés : {testNumber}");
            }

            Console.WriteLine("*** Fin des tests sur la fonction GetDayNumberInYear");
        }

        /// <summary>
        /// Compare two integer values and display the result in the console with appropriate coloring for success or failure.
        /// </summary>
        /// <param name="testNumber">Test number to display</param>
        /// <param name="description">Test description to display</param>
        /// <param name="currentValue">Value to test</param>
        /// <param name="expectedResult">expected value from the test</param>
        /// <returns></returns>
        private static bool ExecuteTestInt(int testNumber, string description, int currentValue, int expectedResult)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"{testNumber}- " + description + " : ");
            bool testResult = currentValue == expectedResult;

            if (testResult)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Succès");
             }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Échec : attendu ({expectedResult}) reçu ({currentValue})");
            }
            Console.ResetColor();
            return testResult;
        }
    }
}
