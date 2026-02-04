using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Notepad_real
{
    public partial class MainWindow : Window
    {
        private void VyhledatVTextuShow(object sender, RoutedEventArgs e)
        {
            ZobrazitPoleProVyhledaniVTextu();
        }
        private void NahraditVyrazShow(object sender, RoutedEventArgs e)
        {
            ZobrazitPoleNahrazovaniVTextu();
        }

        private void KontrolaInputuHledaniKNahrazeni(object sender, TextChangedEventArgs e)
        {
            var placeholder = hledanyVyrazKNahrazeniPlaceholder;
            if (sender is TextBox VstupVyraz)
            {
                if (VstupVyraz.Text.Length > 0)
                {
                    placeholder.Visibility = Visibility.Collapsed;
                }
                else
                {
                    placeholder.Visibility = Visibility.Visible;
                }
            }
        }
        private void KontrolaInputuNahrazeni(object sender, TextChangedEventArgs e)
        {
            //works..
            var placeholder = vyrazNahrazujiciPlaceholder;
            if (sender is TextBox VstupVyraz)
            {
                if (VstupVyraz.Text.Length > 0)
                {
                    placeholder.Visibility = Visibility.Collapsed;
                }
                else
                {
                    placeholder.Visibility = Visibility.Visible;
                }
            }
        }


        private void KontrolaInputuVyhledavani(object sender, TextChangedEventArgs e)
        {
            var placeholder = inputVyhledavaniPlaceholder;
            if (sender is TextBox vstupHledani)
            {
                if (vstupHledani.Text.Length > 0)
                {
                    placeholder.Visibility = Visibility.Collapsed;
                }
                else
                {
                    placeholder.Visibility = Visibility.Visible;
                }
            }
        }


        private void ZobrazitPoleNahrazovaniVTextu()
        {
            var gridHledani = menuHledaniGrid;
            if (gridHledani.Visibility == Visibility.Visible) gridHledani.Visibility = Visibility.Collapsed;

            var inputVyrazu = hledanyVyrazKNahrazeniInput;
            var text = vstupText;
            var grid = menuNahrazovaniGrid;
            if (grid.Visibility == Visibility.Collapsed)
            {
                grid.Visibility = Visibility.Visible;
                inputVyrazu.Focus();
            }
            else
            {
                grid.Visibility = Visibility.Collapsed;
                text.Focus();
            }
        }
        public void ZobrazitPoleProVyhledaniVTextu()
        {
            var gridNahrazovani = menuNahrazovaniGrid;
            if (gridNahrazovani.Visibility == Visibility.Visible) gridNahrazovani.Visibility = Visibility.Collapsed;

            var input = inputVyhledavaniVTextu; // hledaná část
            var grid = menuHledaniGrid;
            var textInput = vstupText; // psaní textu.
            input.Text = "";
            if (grid.Visibility == Visibility.Collapsed)
            {
                grid.Visibility = Visibility.Visible;
                input.Focus();
            }
            else
            {
                grid.Visibility = Visibility.Collapsed;
                textInput.Focus();
            }
        }
        private void NahraditPouzeSlova(object sender, RoutedEventArgs e)
        {
            var button = nahraditPouzeSlovaButton;
            if (nahraditPouzeSlova) { nahraditPouzeSlova = false; button.Content = "Pouze slova"; }
            else { nahraditPouzeSlova = true; button.Content = "Kdekoliv"; }
        }
        bool nahraditPouzeSlova = false;
        private void NahraditVyrazVTextu(object sender, RoutedEventArgs e)
        {
            prochazimVysledekCislo = -1;
            caretIndexyVysledku.Clear();
            var inputVyhledani = hledanyVyrazKNahrazeniInput.Text;
            var inputNahradit = vyrazNahrazujiciInput.Text;
            var inputText = vstupText.Text;
            int startIndex = 0;
            var button = filtrVelikostiNahrazovaniButton; //
            var velikostPismen = button.Content.ToString() == "a!=A" ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal; 

            if (!string.IsNullOrEmpty(inputVyhledani) && !string.IsNullOrEmpty(inputNahradit))
            {
                string novyObsahTextInputu = "";
                List<int> zacatkyVyrazu = new();
                while (startIndex < inputText.Length)
                {
                    int index = inputText.IndexOf(inputVyhledani, startIndex, velikostPismen);
                    if (index != -1)
                    {
                        startIndex = index + inputVyhledani.Length;
                        int startVyrazu = index; // prvni znak takže -1 je před slovem
                        int endVyrazu = index + inputVyhledani.Length; // za slovem
                        if (!nahraditPouzeSlova) // pokud hledam jen text nezavísle na slovech, tak vždy zapsat.
                        {
                            zacatkyVyrazu.Add(startVyrazu);
                        }
                        else
                        {
                            if(startVyrazu == 0)
                            {
                                if(endVyrazu <= inputText.Length - 1 && IsThatAWord(inputText[endVyrazu]))
                                {
                                    zacatkyVyrazu.Add(index);
                                }
                            } 
                            // minimalne jsem na 1, takze 1 nebo víc - 1 je  min. 0 - bez kontroly
                            else if (IsThatAWord(inputText[startVyrazu - 1])) 
                            {
                                if(endVyrazu <= inputText.Length - 1 && IsThatAWord(inputText[endVyrazu]))
                                {
                                    zacatkyVyrazu.Add(index);
                                }
                            }
                        }
                    }
                    else break; 
                }
                bool vysledekNalezen = zacatkyVyrazu.Count > 0;
                if (vysledekNalezen) 
                {
                    int jizProjiteZacatky = 0;
                    int pocetVsechZacatku = zacatkyVyrazu.Count;
                    MessageBoxResult result = MessageBox.Show("Nalezeno " + pocetVsechZacatku + " výrazů. ( " + string.Join(" ", zacatkyVyrazu) + " ) Chcete všechny nahradit?", "Varování", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.Yes)
                    {
                        for (int i = 0; i < inputText.Length; i++)
                        {
                            bool opsatZnak = true;
                            if (jizProjiteZacatky <= pocetVsechZacatku) // optimalizace kodu, abych neprochazel zbytecne
                            {
                                for (int j = 0; j < zacatkyVyrazu.Count; j++)
                                {
                                    int zacatekVyrazu = zacatkyVyrazu[j];
                                    if (i == zacatekVyrazu)
                                    {
                                        opsatZnak = false;
                                        for (int k = 0; k < inputNahradit.Length; k++)
                                        {
                                            novyObsahTextInputu += inputNahradit[k];
                                        }
                                        i += inputVyhledani.Length - 1; // posouvám v textu o tu co jsem vyhledaval (ta tam byla)
                                                                        // takže začnu o ten stejný počet míst dál a vynechám to. Neposouvám o tu "Nahradit část"
                                                                        // jsem an prvním indexu, takže posunout o lenght - 1? jinak replacuju i ten dalsi znak - opraveno
                                        jizProjiteZacatky++;
                                        break;
                                    }
                                }
                            }
                            if (opsatZnak)
                            {
                                novyObsahTextInputu += inputText[i];
                            }
                        }
                        vstupText.Text = novyObsahTextInputu;
                    }
                }
                else MessageBox.Show("Nenalezeny žádné výsledky.", "Upozornění", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Není zadán žádný výraz.", "Upozornění", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        List<int> caretIndexyVysledku = new();
        bool rezimVysledku = false;
        int prochazimVysledekCislo = -1;

        private bool IsThatAWord(char c)
        {
            if(char.IsWhiteSpace(c) || c == ' ' || c == '.' || c == ',' || c == '?' || c == '!') return true;
            else return false;
        }

        private void VyhledatVTextu(object sender, RoutedEventArgs e)
        {
            bool hledatPouzeSlova = buttonPouzeSlovaHledani.Content.ToString() == "Pouze slova" ? false : true;
            prochazimVysledekCislo = -1;
            caretIndexyVysledku.Clear();
            var inputVyhledani = inputVyhledavaniVTextu;
            string hledam = inputVyhledani.Text;
            var inputText = vstupText;
            string hledamV = inputText.Text;
            // bez mezer? nebo proč crash když hledam mezery?
            int startIndex = 0;
            var button = buttonFiltrVelikostPismen;
            var velikostPisem = button.Content.ToString() == "a!=A" ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            if (!string.IsNullOrEmpty(hledam))
            {
                while (startIndex < hledamV.Length)
                {
                    int index = hledamV.IndexOf(hledam, startIndex, velikostPisem);
                    if (index != -1)
                    {
                        startIndex = index + hledam.Length;
                        if (hledatPouzeSlova)
                        {
                            if(index == 0)
                            {
                                if (index + hledam.Length <= hledamV.Length - 1 && IsThatAWord(hledamV[index + hledam.Length])) 
                                { 
                                    caretIndexyVysledku.Add(index);
                                }
                            } 
                            else if(IsThatAWord(hledamV[index - 1]))
                            {
                                if(index + hledam.Length <= hledamV.Length - 1 && IsThatAWord(hledamV[index + hledam.Length]))
                                {
                                    caretIndexyVysledku.Add(index);
                                }
                            }
                        }
                        else
                        {
                            caretIndexyVysledku.Add(index);
                        }
                    }
                    else break;
                }
                bool vysledekNalezen = caretIndexyVysledku.Count > 0;
                if (vysledekNalezen) // stači ověřit count ne?
                {
                    int pocetVysledku = caretIndexyVysledku.Count;
                    rezimVysledku = true;
                    vstupText.Focus();
                    MessageBox.Show("Celkem " + pocetVysledku + " výsledků.", "Výsledky", MessageBoxButton.OK, MessageBoxImage.Information);
                    outputPocetVysledkuVTextu.Text = "[F2] a [F1] pro výsledky, F3 ukončit";
                    setFirstFoundIndex = false;
                }
                else MessageBox.Show("Hledání neodpovídají žádne výsledky.", "Nenalezeno", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else MessageBox.Show("Není zadán žádný výraz.", "Žádný výraz", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        bool setFirstFoundIndex = false;
        private void FiltrVelikostiPismenHledani(object sender, RoutedEventArgs e)
        {
            var button = buttonFiltrVelikostPismen;
            button.Content = button.Content.ToString() == "a!=A" ? "a==A" : "a!=A";
        }
        private void FiltrVelikostiPismenNahrazovani(object sender, RoutedEventArgs e)
        {
            var button = filtrVelikostiNahrazovaniButton;
            button.Content = button.Content.ToString() == "a!=A" ? "a==A" : "a!=A";
        }
        private void ProchazeniVysledkuVTextu(string stav)
        {
            if (!setFirstFoundIndex)
            {
                prochazimVysledekCislo = 0;
                setFirstFoundIndex = true;
            }
            else
            {
                if (stav == "sDoprava")
                {
                    prochazimVysledekCislo++;
                    if (prochazimVysledekCislo == caretIndexyVysledku.Count)
                    {
                        prochazimVysledekCislo = 0;
                    }
                }
                else if (stav == "sDoleva")
                {
                    if (prochazimVysledekCislo != -1) prochazimVysledekCislo--;

                    if (prochazimVysledekCislo == -1)
                    {
                        prochazimVysledekCislo = caretIndexyVysledku.Count - 1;
                    }
                }
                else // ukoncitProchazeni I PRI UKONCENI TABU HLEDANI?
                {
                    rezimVysledku = false;
                    prochazimVysledekCislo = -1;
                    outputPocetVysledkuVTextu.Text = "";
                }
            }
            for (int i = 0; i < caretIndexyVysledku.Count; i++)
            {
                if (i == prochazimVysledekCislo)
                {
                    vstupText.CaretIndex = caretIndexyVysledku[i];
                    break;
                }
            }
        }

    }
}
