using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Controls.Primitives;


namespace RepairService
{
    public static class ThemeManager
    {
        public static bool IsDarkTheme = false;

        public static void ApplyTheme(Window window)
        {
            if (window == null) return;

            Color windowColor;
            Color panelColor;
            Color altRowColor;
            Color borderColor;
            Color textColor;
            Color mutedColor;
            Color inputColor;

            if (IsDarkTheme)
            {
                windowColor = Color.FromRgb(15, 23, 42);      
                panelColor = Color.FromRgb(30, 41, 59);       
                altRowColor = Color.FromRgb(22, 32, 50);    
                borderColor = Color.FromRgb(51, 65, 85);    
                textColor = Color.FromRgb(248, 250, 252);    
                mutedColor = Color.FromRgb(148, 163, 184);   
                inputColor = Color.FromRgb(15, 23, 42);      
            }
            else
            {
                windowColor = Color.FromRgb(241, 244, 249); 
                panelColor = Colors.White;
                altRowColor = Color.FromRgb(250, 251, 252);  
                borderColor = Color.FromRgb(226, 232, 240);  
                textColor = Color.FromRgb(30, 41, 59);      
                mutedColor = Color.FromRgb(100, 116, 139);   
                inputColor = Colors.White;
            }

            window.Background = new SolidColorBrush(windowColor);

            ApplyToElement(
                window,
                panelColor,
                altRowColor,
                borderColor,
                textColor,
                mutedColor,
                inputColor);
        }

        public static void AttachAutoTheme(Window window)
        {
            if (window == null) return;

            window.Loaded -= OnWindowLoaded;
            window.Loaded += OnWindowLoaded;
        }

        private static void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Window win)
                ApplyTheme(win);
        }

        public static void ApplyToAllWindows()
        {
            foreach (Window window in Application.Current.Windows)
            {
                ApplyTheme(window);
            }
        }

        private static void ApplyToElement(
            DependencyObject parent,
            Color panelColor,
            Color altRowColor,
            Color borderColor,
            Color textColor,
            Color mutedColor,
            Color inputColor)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is Border border)
                {
                    if (border.TemplatedParent == null)
                    {
                        border.Background = new SolidColorBrush(panelColor);
                        if (border.BorderThickness != default)
                            border.BorderBrush = new SolidColorBrush(borderColor);
                    }
                }
                else if (child is TextBlock text)
                {
                    if (text.TemplatedParent == null)
                    {
                        bool isSecondaryCaption = text.FontSize <= 13.5 && !IsDarkTheme;
                        text.Foreground = new SolidColorBrush(isSecondaryCaption ? mutedColor : textColor);
                    }
                }
                else if (child is TextBox textBox)
                {
                    textBox.Background = new SolidColorBrush(inputColor);
                    textBox.Foreground = new SolidColorBrush(textColor);
                    textBox.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is PasswordBox passwordBox)
                {
                    passwordBox.Background = new SolidColorBrush(inputColor);
                    passwordBox.Foreground = new SolidColorBrush(textColor);
                    passwordBox.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is ComboBox comboBox)
                {
                    comboBox.Background = new SolidColorBrush(inputColor);
                    comboBox.Foreground = new SolidColorBrush(textColor);
                    comboBox.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is DatePicker datePicker)
                {
                    datePicker.Background = new SolidColorBrush(inputColor);
                    datePicker.Foreground = new SolidColorBrush(textColor);
                    datePicker.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is DataGrid dataGrid)
                {
                    dataGrid.Background = new SolidColorBrush(panelColor);
                    dataGrid.Foreground = new SolidColorBrush(textColor);
                    dataGrid.RowBackground = new SolidColorBrush(panelColor);
                    dataGrid.AlternatingRowBackground = new SolidColorBrush(altRowColor);
                    dataGrid.HorizontalGridLinesBrush = new SolidColorBrush(borderColor);
                    dataGrid.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is DataGridRow row)
                {
                    row.Background = new SolidColorBrush(row.GetIndex() % 2 == 0 ? panelColor : altRowColor);
                    row.Foreground = new SolidColorBrush(textColor);
                }
                else if (child is DataGridCell cell)
                {
                    cell.Foreground = new SolidColorBrush(textColor);
                }
                else if (child is DataGridColumnHeader header)
                {
                    header.Background = new SolidColorBrush(altRowColor);
                    header.Foreground = new SolidColorBrush(mutedColor);
                    header.BorderBrush = new SolidColorBrush(borderColor);
                }
                else if (child is Button button)
                {
                    string content = button.Content?.ToString() ?? string.Empty;
                    bool isLogout = content.IndexOf("Выйти", StringComparison.OrdinalIgnoreCase) >= 0
                                    || content.IndexOf("Отменить", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (isLogout)
                    {
                        button.Background = new SolidColorBrush(
                            IsDarkTheme ? Color.FromRgb(127, 29, 29) : Color.FromRgb(254, 242, 242));
                        button.Foreground = new SolidColorBrush(
                            IsDarkTheme ? Color.FromRgb(254, 202, 202) : Color.FromRgb(220, 38, 38));
                    }
                    else if (button.Background == null || button.Background == Brushes.Transparent)
                    {
                        button.Background = new SolidColorBrush(Color.FromRgb(49, 91, 154));
                        button.Foreground = Brushes.White;
                    }
                }

                ApplyToElement(
                    child,
                    panelColor,
                    altRowColor,
                    borderColor,
                    textColor,
                    mutedColor,
                    inputColor);
            }
        }
    }
}