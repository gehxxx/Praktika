using RepairService.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using RepairService;

namespace RepairService.Pages
{
    public partial class AdminWindow : Window
    {
        private DataView appointmentsView;

        public AdminWindow()
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);

            LoadAppointments();
        }

        // Загрузка всех записей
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
                            C.FullName AS [Клиент],
                            C.Phone AS [Телефон],
                            R.TypeName AS [Тип ремонта],
                            A.AppointmentDate AS [Дата и время],
                            A.Description AS [Описание],
                            A.Status AS [Статус]
                        FROM Appointments A
                        INNER JOIN Clients C ON A.ClientID = C.ClientID
                        INNER JOIN RepairTypes R ON A.RepairTypeID = R.RepairTypeID";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    appointmentsView = table.DefaultView;

                    AppointmentsGrid.ItemsSource = appointmentsView;

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки записей: " + ex.Message);
            }
        }

        // Применение поиска, фильтрации и сортировки
        private void ApplyFilters()
        {
            if (appointmentsView == null)
                return;

            string filter = "";

            // Фильтр по статусу
            ComboBoxItem selectedStatus =
                StatusFilterComboBox.SelectedItem as ComboBoxItem;

            if (selectedStatus != null)
            {
                string status = selectedStatus.Content.ToString();

                if (status != "Все статусы")
                {
                    filter = "[Статус] = '" +
                             status.Replace("'", "''") + "'";
                }
            }

            // Поиск по ФИО и телефону
            string search = SearchTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                string safeSearch = search
                    .Replace("'", "''")
                    .Replace("[", "[[]")
                    .Replace("]", "[]]")
                    .Replace("%", "[%]")
                    .Replace("*", "[*]");

                string searchFilter =
                    "([Клиент] LIKE '%" + safeSearch +
                    "%' OR [Телефон] LIKE '%" + safeSearch + "%')";

                if (filter != "")
                    filter += " AND ";

                filter += searchFilter;
            }

            appointmentsView.RowFilter = filter;

            // Сортировка
            ComboBoxItem selectedSort =
                SortComboBox.SelectedItem as ComboBoxItem;

            if (selectedSort != null)
            {
                string sort = selectedSort.Content.ToString();

                switch (sort)
                {
                    case "Сначала новые":
                        appointmentsView.Sort = "[Дата и время] DESC";
                        break;

                    case "Сначала старые":
                        appointmentsView.Sort = "[Дата и время] ASC";
                        break;

                    case "Номер по возрастанию":
                        appointmentsView.Sort = "[Номер записи] ASC";
                        break;

                    case "Номер по убыванию":
                        appointmentsView.Sort = "[Номер записи] DESC";
                        break;
                }
            }
        }

        // Поиск
        private void SearchTextBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Фильтр по статусу
        private void StatusFilterComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Сортировка
        private void SortComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Сброс фильтров
        private void ResetFiltersButton_Click(
            object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            StatusFilterComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;

            ApplyFilters();
        }

        // Выход
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }

        // Подробная информация о записи
        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись в таблице.");
                return;
            }

            DataRowView row =
                AppointmentsGrid.SelectedItem as DataRowView;

            if (row == null)
                return;

            AppointmentWindow window = new AppointmentWindow(
                Convert.ToInt32(row["Номер записи"]),
                Convert.ToString(row["Клиент"]),
                Convert.ToString(row["Тип ремонта"]),
                Convert.ToDateTime(row["Дата и время"]),
                Convert.ToString(row["Описание"]),
                Convert.ToString(row["Статус"])
            );

            window.ShowDialog();
        }

        // Настройки
        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settings = new SettingsWindow();
            settings.ShowDialog();
        }

        // Обновление таблицы
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }

        // Изменение статуса записи
        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите запись!");
                return;
            }

            DataRowView selectedRow =
                AppointmentsGrid.SelectedItem as DataRowView;

            if (selectedRow == null)
                return;

            int appointmentID =
                Convert.ToInt32(selectedRow["Номер записи"]);

            ComboBoxItem selectedStatus =
                StatusComboBox.SelectedItem as ComboBoxItem;

            if (selectedStatus == null)
                return;

            string status = selectedStatus.Content.ToString();

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Appointments
                        SET Status = @Status
                        WHERE AppointmentID = @ID";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@ID", appointmentID);

                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Статус успешно изменён!");

                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения статуса: " + ex.Message);
            }
        }
    }
}

