using GestionDesDates;

namespace BancDeTestManuel
{
    public partial class BancDeTestGDates : Form
    {
        public BancDeTestGDates()
        {
            InitializeComponent();
        }

        private void btnLancerLeTest_Click(object sender, EventArgs e)
        {
            try
            {
                txtErreur.Text = "";
                txtReponse.Text = GDates.GetDayNumberInYear(int.Parse(txtJour.Text), int.Parse(txtMois.Text) , int.Parse(txtAnnee.Text) ).ToString();
                txtAnneeBissextile.Text = GDates.IsLeapYear(int.Parse(txtAnnee.Text)) ? "Oui":"Non";
            }
            catch (Exception ex)
            {
                txtErreur.Text = $"Une exception est survenue lors de l'exécution du test : {ex.Message}";
            }
        }
    }
}
