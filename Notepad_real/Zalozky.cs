using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Notepad_real
{
    public partial class MainWindow
    {
        int ZalozkyIndexAktualni = 0;
        string aktualniZalozka = "";
        List<string> ZalozkyIdentifikatory = new();
        List<string> ZalozkyObsahyZalozek = new();
        List<string> ZalozkyNazvySouboru = new();
        List<string> ZalozkyCestySouboru = new();
        List<TextBlock> ZalozkySpany = new();
        List<Button> ZalozkyKrizky = new();
        List<Border> ZalozkyCelyKontejner = new();

        private void PridaniTabu(object sender, RoutedEventArgs e)
        {
            aktualniZalozka = Identifikator();
            ZalozkyIndexAktualni = SpocitatIndexAktualnihoTabu();
            foreach (Border kontejner in ZalozkyCelyKontejner)
            {
                kontejner.BorderThickness = new Thickness(1);
                kontejner.BorderBrush = darkMode ? Brushes.White : Brushes.Black;
            }
            Border border = new()
            {
                BorderBrush = darkMode ? Brushes.WhiteSmoke : Brushes.Black,
                BorderThickness = new Thickness(2),
                Margin = new Thickness(5, 0, 0, 0),
                Tag = aktualniZalozka,
                Cursor = Cursors.Hand,
            };
            TextBlock zalozka = new()
            {
                VerticalAlignment = VerticalAlignment.Top,
                Height = 30,
                Padding = new Thickness(0, 5, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = double.NaN,
                Background = darkMode ? Brushes.Black : Brushes.White,
                Foreground = darkMode ? Brushes.White : Brushes.Black, // podle stavu 
                Tag = aktualniZalozka,

            };
            zalozka.MouseDown += PrepnutiTabu;
            Span zalozkaSpan = new()
            {
                FontWeight = FontWeights.Bold,
            };
            Button buttonUkoncitZalozku = new()
            {
                Content = "X",
                Width = 20,
                Height = 30,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(2, 0, 0, 0),
                Background = darkMode ? Brushes.Black : Brushes.White,
                Foreground = darkMode ? Brushes.White : Brushes.Black, // podle stavu 
                Tag = aktualniZalozka,
                VerticalContentAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Arrow,
            };
            Panel.SetZIndex(border, 100);
            buttonUkoncitZalozku.Click += ZavreniTabu;
            StackPanel stackPanel = new()
            {
                Width = double.NaN,
                Orientation = Orientation.Horizontal,
            };
            zalozkyTabyProBarevnyRezim.Add(zalozka); // není TOTO USELESS???
            zalozkyTabyProBarevnyRezim.Add(buttonUkoncitZalozku);
            zalozkyTabyProBarevnyRezim.Add(border);
            ZalozkySpany.Add(zalozka);
            ZalozkyKrizky.Add(buttonUkoncitZalozku);
            ZalozkyCelyKontejner.Add(border);

            zalozka.Inlines.Add(zalozkaSpan);
            zalozkaSpan.Inlines.Add(new Run(""));
            stackPanel.Children.Add(zalozka);
            stackPanel.Children.Add(buttonUkoncitZalozku);
            border.Child = stackPanel;
            panelZalozek.Children.Add(border);
        }
        private void ZavreniTabu(object sender, RoutedEventArgs e)
        {
            var vstupTxt = vstupText;
            var krizekNakliknuty = sender as Button;
            aktualniZalozka = krizekNakliknuty.Tag.ToString();
            ZalozkyIndexAktualni = SpocitatIndexAktualnihoTabu();
            string obsahZaviraneZalozky = ZalozkyObsahyZalozek[ZalozkyIndexAktualni];
            string fullPathZaviraneZalozky = ZalozkyCestySouboru[ZalozkyIndexAktualni];
            KontrolaAktualniZalozky(fullPathZaviraneZalozky, obsahZaviraneZalozky);

            for (int i = 0; i < ZalozkyCelyKontejner.Count; i++)
            {
                if (ZalozkyCelyKontejner[i] is Border kontejner)
                {
                    if (kontejner.Tag != null && kontejner.Tag.ToString() == aktualniZalozka)
                    {
                        panelZalozek.Children.Remove(kontejner);
                        ZalozkyIdentifikatory[i] = "deleted";
                        break;
                    }
                }
            }
            if (panelZalozek.Children.Count > 0)
            {
                for (int i = 0; i < ZalozkyIdentifikatory.Count; i++)
                {
                    if (ZalozkyIdentifikatory[i] != "deleted")
                    {
                        ZalozkyIndexAktualni = i;
                        aktualniZalozka = ZalozkyIdentifikatory[ZalozkyIndexAktualni];
                        fullPath = ZalozkyCestySouboru[ZalozkyIndexAktualni];
                        PrepnutiTabu(null, null);
                        break;
                    }
                }
            }
            else // žádna aktivni zalozka
            {
                obsahProgramu.Visibility = Visibility.Collapsed;
                fullPath = ""; // aby se neprovadela kontrola filu a oznameni o ulzeni
            }
        }
        private void PrepnutiTabu(object sender, MouseButtonEventArgs e)
        {
            var vstupTxt = vstupText;
            if (e != null && e.Source != null) // pokud to volam přímo ze záložky, jinak zůstavájí indexy stejné
            {
                TextBlock text = sender as TextBlock;
                aktualniZalozka = text.Tag.ToString();
                ZalozkyIndexAktualni = SpocitatIndexAktualnihoTabu();
            }
            for (int i = 0; i < ZalozkyCelyKontejner.Count; i++)
            {
                if (ZalozkyCelyKontejner[i] is Border kontejner)
                {
                    if (i == ZalozkyIndexAktualni)
                    {
                        kontejner.BorderThickness = new Thickness(2);
                        kontejner.BorderBrush = darkMode ? Brushes.WhiteSmoke : Brushes.Black;
                    }
                    else
                    {
                        kontejner.BorderThickness = new Thickness(1);
                        kontejner.BorderBrush = darkMode ? Brushes.White : Brushes.Black;
                    }
                }
            }
            fullPath = ZalozkyCestySouboru[ZalozkyIndexAktualni]; 
            vstupTxt.Text = ZalozkyObsahyZalozek[ZalozkyIndexAktualni];
            NastavitCaretIndexNaPosledniZnak();
        }
        private int SpocitatIndexAktualnihoTabu()
        {
            int index = 0;
            for (int i = 0; i < ZalozkyIdentifikatory.Count; i++)
            {
                string guid = ZalozkyIdentifikatory[i];
                if (guid == aktualniZalozka)
                {
                    index = i; break;
                }
            }
            return index;
        }
        public static string Identifikator()
        {
            return Guid.NewGuid().ToString();
        }
        bool souboryNaNovemTabu = false;
        private void NaNovemTabuButton(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                button.Content = souboryNaNovemTabu ? "V novém tabu" : "Na stejném tabu";
                souboryNaNovemTabu = souboryNaNovemTabu ? false : true;
            }
        }
        private bool TestingMaximumNumberOfTabs()
        {
            var count = panelZalozek.Children.Count;
            if (count < 8)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
