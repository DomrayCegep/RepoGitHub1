namespace GestionDesDates
{
    public class GDates
    {
        public static int GetDayNumberInYear(int day, int month, int year)
        {
            int ndayInYear = day;

            #region Validation des paramètres
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException("Le mois fourni n'existe pas!");
            }

            if (day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                throw new ArgumentOutOfRangeException("Le jour fourni n'existe pas dans le mois et l'année donné.");
            }
            #endregion

            for (int i = 1; i < month; i++)
            {
                ndayInYear += DateTime.DaysInMonth(year, i);
            }

            return ndayInYear;
        }

        public static bool IsLeapYear(int year)
        {
            return DateTime.IsLeapYear(year);
        }
    }
}
