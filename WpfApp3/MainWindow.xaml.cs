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

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        private double usdToIls = 3.63;
        private double ilsToUsd => 1 / usdToIls;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(AmountTextBox.Text, out double amount))
            {
                MessageBox.Show("הכנס מספר תקין.");
                return;
            }

            if (ConversionDirectionComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string direction = selectedItem.Content.ToString();
                double result = 0;
                string resultText = "";

                if (direction == "שקל → דולר")
                {
                    result = amount * ilsToUsd;
                    resultText = $"{amount} ₪ = {result:F2} $";
                }
                else if (direction == "דולר → שקל")
                {
                    result = amount * usdToIls;
                    resultText = $"{amount} $ = {result:F2} ₪";
                }

                ResultTextBlock.Text = resultText;
            }
            else
            {
                MessageBox.Show("בחר כיוון המרה.");
            }
        }
    }
}
