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

namespace RepairService.Pages
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();

            ThemeManager.AttachAutoTheme(this);

            ThemeComboBox.SelectedIndex =
                ThemeManager.IsDarkTheme ? 1 : 0;
        }

        private void ThemeComboBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            ThemeManager.IsDarkTheme =
                ThemeComboBox.SelectedIndex == 1;

            ThemeManager.ApplyToAllWindows();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
