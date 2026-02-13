using System.Windows;

namespace DC_Registration_APP
{
    public partial class ReadHelpWindow : Window
    {
        public ReadHelpWindow()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
