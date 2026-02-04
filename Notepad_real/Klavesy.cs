using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Notepad_real
{
    public partial class MainWindow : Window
    {
        private void KlavesaStisknutaWindow(object sender, KeyEventArgs e)
        {
            //  MessageBox.Show(Convert.ToInt32(e.Key) + " ");
            int klavesaNaPozici = Convert.ToInt32(e.Key);
            int leftCtrl = 118;
            int f = 49;
            int keyS = 62;
            int enter = 6;
            int F2 = 91;
            int F1 = 90;
            int F3 = 92;

            if (e.Key == Key.Escape)
            {
                if (vstupText.IsFocused || inputVyhledavaniVTextu.IsFocused || vyrazNahrazujiciInput.IsFocused || hledanyVyrazKNahrazeniInput.IsFocused)
                {
                    Keyboard.ClearFocus();
                }
            }

            klavesy[klavesaNaPozici] = true;
            if (klavesy[leftCtrl] && klavesy[f])
            {
                ZobrazitPoleProVyhledaniVTextu();
                e.Handled = true;
            }
            if (klavesy[leftCtrl] && klavesy[keyS])
            {
                e.Handled = true;
                if (!string.IsNullOrEmpty(fullPath))
                {
                    try
                    {
                        using StreamWriter sw = new(fullPath);
                        sw.Write(obsah);
                        ukazatMsgBoxUlozenoKeyUp = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            var input = inputVyhledavaniVTextu;
            if (input.IsFocused)
            {
                if (klavesy[enter])
                {
                    VyhledatVTextu(null, null);
                    klavesy[enter] = false;
                    e.Handled = true;
                }
            }
            if (rezimVysledku)
            {
                if (klavesy[F2])
                {
                    ProchazeniVysledkuVTextu("sDoprava");
                    vstupText.Focus();
                }
                else if (klavesy[F1])
                {
                    ProchazeniVysledkuVTextu("sDoleva");
                    vstupText.Focus();
                }
                else if (klavesy[F3])
                {
                    ProchazeniVysledkuVTextu("ukoncitProchazeni");
                    vstupText.Focus();
                }
            }
        }

        private void KlavesaPustenaWindow(object sender, KeyEventArgs e)
        {
            int klavesaNaPozici = Convert.ToInt32(e.Key);
            klavesy[klavesaNaPozici] = false;

            if (ukazatMsgBoxUlozenoKeyUp)
            {
                MessageBox.Show("Obsah byl uložen", "Oznámení", MessageBoxButton.OK, MessageBoxImage.Information);
                ukazatMsgBoxUlozenoKeyUp = false;
                klavesy[118] = false; klavesy[62] = false;
            }
        }

    }

}
