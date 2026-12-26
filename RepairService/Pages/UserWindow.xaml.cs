using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using RepairService.Data;
using RepairService.Models;

namespace RepairService.Pages
{
    public partial class UserWindow : Window
    {
        private User currentUser;

        public UserWindow(User user)
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);

            currentUser = user;

            WelcomeText.Text = "Здравствуйте, " + currentUser.FullName + "!";

            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            A.AppointmentID AS [Номер записи],
                            R.TypeName AS [Тип ремонта],
                            A.AppointmentDate AS [Дата и время],
                            A.Description AS [Описание],
                            A.Status AS [Статус]
                        FROM Appointments A
                        INNER JOIN Clients C ON A.ClientID = C.ClientID
                        INNER JOIN RepairTypes R ON A.RepairTypeID = R.RepairTypeID
                        WHERE C.UserID = @UserID
                        ORDER BY A.AppointmentDate DESC";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserID", currentUser.UserID);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    AppointmentsGrid.ItemsSource = table.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки записей: " + ex.Message);
            }
        }

        private void CreateAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            CreateAppointmentWindow window =
                new CreateAppointmentWindow(currentUser);

            window.ShowDialog();

            LoadAppointments();
        }
        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow();
            settings.ShowDialog();
        }

        private void CancelAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите запись!");
                return;
            }

            DataRowView selectedRow =
                AppointmentsGrid.SelectedItem as DataRowView;

            int appointmentID =
                Convert.ToInt32(selectedRow["Номер записи"]);

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите отменить эту запись?",
                "Отмена записи",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                UPDATE A
                SET A.Status = N'Отменена'
                FROM Appointments A
                INNER JOIN Clients C ON A.ClientID = C.ClientID
                WHERE A.AppointmentID = @ID
                AND C.UserID = @UserID
                AND A.Status = N'Новая'";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ID", appointmentID);
                    command.Parameters.AddWithValue("@UserID", currentUser.UserID);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Запись успешно отменена!");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Эту запись нельзя отменить. Возможно, она уже обработана.");
                    }
                }

                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отмены записи: " + ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите запись!");
                return;
            }

            DataRowView row = AppointmentsGrid.SelectedItem as DataRowView;

            if (row == null)
                return;

            AppointmentWindow window = new AppointmentWindow(
                Convert.ToInt32(row["Номер записи"]),
                currentUser.FullName,
                Convert.ToString(row["Тип ремонта"]),
                Convert.ToDateTime(row["Дата и время"]),
                Convert.ToString(row["Описание"]),
                Convert.ToString(row["Статус"])
            );

            window.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}
