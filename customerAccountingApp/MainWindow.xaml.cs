using finalExam_diplom_.controls;
using finalExam_diplom_.forms;
using System.Windows;
using System.Windows.Controls;

namespace finalExam_diplom_
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainButton_Click(mainButton, new RoutedEventArgs());
        }

        private void CheckStateButton(object sender)
        {
            Button[] buttons = { mainButton, reportButton };

            Button? blockButton = sender as Button;

            foreach (Button button in buttons)
            {
                button.IsEnabled = true;
            }

            if (blockButton != null)
                blockButton.IsEnabled = false;
        }

        private void MainButton_Click(object sender, RoutedEventArgs e)
        {
            MainControl mc = new MainControl(null);
            useControl.Content = mc;
            headerTextBox.Text = "Заявки клиентов";

            CheckStateButton(mainButton);
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            reportControl rc = new reportControl();
            useControl.Content = rc;
            headerTextBox.Text = "Отчетность";

            CheckStateButton(reportButton);
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationForm form = new AuthorizationForm();
            form.Show();
            this.Close();
        }
    }
}