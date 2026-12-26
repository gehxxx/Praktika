using RepairService.Models;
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

namespace RepairService.Pages
{
    public partial class CreateAppointmentWindow : Window
    {
        private User currentUser;

        public CreateAppointmentWindow(User user)
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);

            currentUser = user;

            AppointmentDatePicker.DisplayDateStart = DateTime.Today;
            AppointmentDatePicker.SelectedDate = DateTime.Today.AddDays(1);

            LoadRepairTypes();
        }

        private void LoadRepairTypes()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT RepairTypeID, TypeName FROM RepairTypes";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    RepairTypeComboBox.ItemsSource = table.DefaultView;
                    RepairTypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки видов ремонта: " + ex.Message);
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (RepairTypeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип ремонта!");
                return;
            }

            if (AppointmentDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            if (AppointmentDatePicker.SelectedDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Нельзя выбрать прошедшую дату!");
                return;
            }

            if (TimeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите время!");
                return;
            }

            DataRowView repairType =
                RepairTypeComboBox.SelectedItem as DataRowView;

            int repairTypeID =
                Convert.ToInt32(repairType["RepairTypeID"]);

            ComboBoxItem selectedTime =
                TimeComboBox.SelectedItem as ComboBoxItem;

            TimeSpan time = TimeSpan.Parse(selectedTime.Content.ToString());

            DateTime appointmentDate =
                AppointmentDatePicker.SelectedDate.Value.Date.Add(time);

            if (appointmentDate <= DateTime.Now)
            {
                MessageBox.Show("Выберите время в будущем!");
                return;
            }

            string description = DescriptionTextBox.Text.Trim();

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        string clientQuery = @"
                            SELECT ClientID
                            FROM Clients
                            WHERE UserID = @UserID";

                        int clientID;

                        using (SqlCommand command =
                               new SqlCommand(clientQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", currentUser.UserID);

                            object result = command.ExecuteScalar();

                            if (result == null)
                            {
                                string insertClient = @"
                                    INSERT INTO Clients (UserID, FullName, Phone, Email)
                                    VALUES (@UserID, @FullName, '', '');
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand insertCommand =
                                       new SqlCommand(insertClient, connection, transaction))
                                {
                                    insertCommand.Parameters.AddWithValue("@UserID", currentUser.UserID);
                                    insertCommand.Parameters.AddWithValue("@FullName", currentUser.FullName);

                                    clientID = (int)insertCommand.ExecuteScalar();
                                }
                            }
                            else
                            {
                                clientID = Convert.ToInt32(result);
                            }
                        }

                        string appointmentQuery = @"
                            INSERT INTO Appointments
                            (ClientID, RepairTypeID, UserID, AppointmentDate, Description, Status)
                            VALUES
                            (@ClientID, @RepairTypeID, @UserID, @Date, @Description, @Status)";

                        using (SqlCommand command =
                               new SqlCommand(appointmentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ClientID", clientID);
                            command.Parameters.AddWithValue("@RepairTypeID", repairTypeID);
                            command.Parameters.AddWithValue("@UserID", currentUser.UserID);
                            command.Parameters.AddWithValue("@Date", appointmentDate);
                            command.Parameters.AddWithValue("@Description", description);
                            command.Parameters.AddWithValue("@Status", "Новая");

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        MessageBox.Show("Запись успешно создана!");
                        Close();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания записи: " + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
