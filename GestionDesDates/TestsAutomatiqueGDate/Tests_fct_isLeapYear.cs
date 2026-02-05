namespace TestsAutomatiquesGDate;

[TestClass]
public class Tests_fct_isLeapYear
{
    [TestMethod]
    public void AnneeBissextile_ReturnTrue()
    {
        //Arrange
        int year = 2024;
        //Act
        bool result = GestionDesDates.GDates.IsLeapYear(year);
        //Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void NotAnneeBissextile_ReturnFalse()
    {
        //Arrange
        int year = 2026;
        //Act
        bool result = GestionDesDates.GDates.IsLeapYear(year);
        //Assert
        Assert.IsFalse(result);
    }
}
