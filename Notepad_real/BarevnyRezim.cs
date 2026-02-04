using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Notepad_real
{
    public partial class MainWindow
    {

        List<FrameworkElement> zalozkyTabyProBarevnyRezim = new();

        private void MainWindowLoaded(object sender, RoutedEventArgs e)
        {
            elementsInWindowXaml = FindElementsWithTag(this);
            ZmenaBarevnehoRezimu();
        }
        public static List<FrameworkElement> FindElementsWithTag(DependencyObject parent)
        {
            var foundElements = new List<FrameworkElement>();
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                // Zde je klíčová změna: Použijeme 'is' pro bezpečné přetypování
                if (child is FrameworkElement element)
                {
                    if (element.Tag != null)
                    {
                        foundElements.Add(element);
                    }
                }
                // Rekurzivně zavoláme metodu pro vnořené prvky
                foundElements.AddRange(FindElementsWithTag(child));
            }
            return foundElements;
        }
        private void TmavyASvetlyRezimButton(object sender, RoutedEventArgs e)
        {
            try
            {
                string celyText = "";
                using (StreamReader sr = new(configFileFullpath))
                {
                    while (!sr.EndOfStream)
                    {
                        if (!string.IsNullOrEmpty(celyText))
                        {
                            celyText += "\r\n";
                        }
                        string line = sr.ReadLine();

                        string[] parts = line.Split(": ");
                        if (parts[0] != "Mode")
                        {
                            celyText += line; // neřeším...
                        }
                        else
                        {
                            if (darkMode) { celyText += parts[0] + ": light"; modeButton.Content = "DarkMode"; darkMode = false; }
                            else { celyText += parts[0] + ": dark"; modeButton.Content = "LightMode"; darkMode = true; }
                        }
                    }
                }
                using (StreamWriter sw = new(configFileFullpath))
                {
                    sw.WriteLine(celyText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ZmenaBarevnehoRezimu();
        }
        private void ZmenaBarevnehoRezimu()
        {
            var backgroundBrush = darkMode ? Brushes.Black : Brushes.White;
            var foregroundBrush = darkMode ? Brushes.White : Brushes.Black;

            foreach (var element in zalozkyTabyProBarevnyRezim)
            {
                if (element is TextBlock block)
                {
                    block.Background = darkMode ? Brushes.Black : Brushes.White;
                    block.Foreground = darkMode ? Brushes.White : Brushes.Black;
                }
                if (element is Button button)
                {
                    button.Background = darkMode ? Brushes.Black : Brushes.White;
                    button.Foreground = darkMode ? Brushes.White : Brushes.Black;
                }
                if (element is Border border)
                {
                    border.BorderBrush = darkMode ? Brushes.White : Brushes.Black;
                }
            }

            for (int i = 0; i < elementsInWindowXaml.Count; i++)
            {
                if (elementsInWindowXaml[i] != null)
                {
                    if (elementsInWindowXaml[i] is FrameworkElement element)
                    {
                        if (element.Tag != null && element.Tag.ToString() == "mode")
                        {
                            if (element is Control control)
                            {
                                control.Background = backgroundBrush;
                                control.Foreground = foregroundBrush;
                            }
                            else if (element is Panel panel) // Např. Grid, StackPanel
                            {
                                panel.Background = backgroundBrush;
                            }
                            else if (element is Border border)
                            {
                                border.Background = backgroundBrush;
                            }
                            else if (element is TextBlock block)
                            {
                                block.Foreground = foregroundBrush;
                            }
                            else if (element is TextBox box)
                            {
                                box.Background = backgroundBrush;
                                box.Foreground = foregroundBrush;
                            }
                        }
                    }
                }
            }
            if (darkMode)
            {
                modeButton.Content = "LightMode";
            }
            else if (!darkMode)
            {
                modeButton.Content = "DarkMode";
            }
            inputVyhledavaniVTextu.Background = hledanyVyrazKNahrazeniInput.Background = vyrazNahrazujiciInput.Background = Brushes.Transparent;
            inputVyhledavaniVTextu.CaretBrush = hledanyVyrazKNahrazeniInput.CaretBrush = vyrazNahrazujiciInput.CaretBrush = foregroundBrush;
        }



    }
}
