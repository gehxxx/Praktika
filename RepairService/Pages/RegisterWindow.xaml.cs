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
using System.Data.SqlClient;
using RepairService.Data;

namespace RepairService.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните ФИО, логин и пароль!");
                return;
            }

            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Login = @Login";

                    using (SqlCommand checkCommand =
                           new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Login", login);

                        if ((int)checkCommand.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Такой логин уже существует!");
                            return;
                        }
                    }

                    using (SqlTransaction transaction =
                           connection.BeginTransaction())
                    {
                        try
                        {
                            string userQuery = @"
                                INSERT INTO Users (Login, Password, FullName, RoleID)
                                VALUES (@Login, @Password, @FullName, 2);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int userID;

                            using (SqlCommand command =
                                   new SqlCommand(userQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@Login", login);
                                command.Parameters.AddWithValue("@Password", password);
                                command.Parameters.AddWithValue("@FullName", fullName);

                                userID = (int)command.ExecuteScalar();
                            }

                            string clientQuery = @"
                                INSERT INTO Clients (UserID, FullName, Phone, Email)
                                VALUES (@UserID, @FullName, @Phone, @Email)";

                            using (SqlCommand command =
                                   new SqlCommand(clientQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", userID);
                                command.Parameters.AddWithValue("@FullName", fullName);
                                command.Parameters.AddWithValue("@Phone", phone);
                                command.Parameters.AddWithValue("@Email", email);

                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Регистрация прошла успешно!");
                            Close();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
