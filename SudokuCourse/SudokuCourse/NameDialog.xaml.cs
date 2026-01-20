using System.Windows;

namespace SudokuCourse
{
    public partial class NameDialog : Window
    {
        public string PlayerName;

        public NameDialog()
        {
            InitializeComponent();
            PlayerName = "";
            NameBox.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            PlayerName = NameBox.Text;
            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
