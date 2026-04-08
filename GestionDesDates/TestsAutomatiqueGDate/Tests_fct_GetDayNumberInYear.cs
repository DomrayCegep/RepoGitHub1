using GestionDesDates;

namespace TestsAutomatiquesGDate
{
    [TestClass]
    public sealed class Tests_fct_GetDayNumberInYear
    {
        [TestMethod]
        public void DernierJourdDeLAnnee_Retourne365()
        {
            //Arrange
            int day = 31;
            int month = 12;
            int year = 2026;

            //Act
            int result = GDates.GetDayNumberInYear(day, month, year);

            //Assert
            Assert.AreEqual(365, result);
        }

        [TestMethod]
        public void PremierJourdDeLAnnee_Retourne1()
        {
            int result = GDates.GetDayNumberInYear(1, 1, 2026);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void AnneeBissextile_DernierJourdDeLAnnee_Retourne366()
        {
            int result = GDates.GetDayNumberInYear(31, 12, 2028);
            Assert.AreEqual(366, result);
        }

        [TestMethod]
        public void VingtNeufFevrierQuiNexistePas_RetourneException()
        {
            Exception ex = Assert.Throws<ArgumentOutOfRangeException>(() => GestionDesDates.GDates.GetDayNumberInYear(29, 2, 2026));
            Assert.Contains("Le jour fourni n'existe pas dans le mois et l'année donné.", ex.Message);
        }

        [TestMethod]
        public void MoisQuiNexistePas_RetourneException()
        {
            //Arrange
            int day = 31;
            int month = 13;
            int year = 2026;

            //Act
            try
            {
                int result = GDates.GetDayNumberInYear(day, month, year);
            }
            catch(ArgumentOutOfRangeException ex)
            {
                //Assert if the ArgumentOutOfRangeException return the correct message
                Assert.Contains("Le mois fourni n'existe pas!", ex.Message);
            }
            catch(Exception)
            {
                //Force to fail the test if another exception is raised
                Assert.Fail("Une exception inattendue a été levée.");
            }

        }

        [TestMethod]
        public void JourQuiNexistePas_RetourneException()
        {
            Exception ex = Assert.Throws<ArgumentOutOfRangeException>(() => GestionDesDates.GDates.GetDayNumberInYear(0, 8, 2026));
            Assert.Contains("Le jour fourni n'existe pas dans le mois et l'année donné.", ex.Message);
        }
    }
}
