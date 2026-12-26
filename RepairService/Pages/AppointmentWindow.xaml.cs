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
using RepairService;

namespace RepairService.Pages
{
    public partial class AppointmentWindow : Window
    {
        public AppointmentWindow(
            int appointmentId,
            string clientName,
            string repairType,
            DateTime appointmentDate,
            string description,
            string status)
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);

            AppointmentIdText.Text = appointmentId.ToString();
            ClientNameText.Text = clientName;
            RepairTypeText.Text = repairType;
            DateText.Text = appointmentDate.ToString("dd.MM.yyyy HH:mm");
            DescriptionText.Text = description;
            StatusText.Text = status;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

