using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GestionDesDates;

namespace BancDeTestWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int numberOfDays = GDates.GetDayNumberInYear(int.Parse(txtJour.Text), int.Parse(txtMois.Text), int.Parse(txtJour.Text));
                txtNbJourAnnee.Text = numberOfDays.ToString();

                bool isLeapYear = GDates.IsLeapYear(int.Parse(txtAnnee.Text));
                txtAnneeBissextile.Text = isLeapYear ? "Oui" : "Non";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}