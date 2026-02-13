using System.Windows;

namespace DC_Registration_APP
{
    public partial class AboutAppWindow : Window
    {
        public AboutAppWindow()
        {
            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
