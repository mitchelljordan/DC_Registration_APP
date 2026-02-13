using System.Windows;

namespace DC_Registration_APP
{
    public partial class TechnicalSupportWindow : Window
    {
        public TechnicalSupportWindow()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
