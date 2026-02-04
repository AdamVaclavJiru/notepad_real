using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace Notepad_real
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool autoSave = false;
        bool darkMode = true;
        bool oteviram = false;
        bool[] klavesy = new bool[255];
        List<FrameworkElement> elementsInWindowXaml = new();
        string fullPath = "";
        string obsah = "";
        string configFilePath = "NotepadConfig\\NotepadConfig.txt";
        string defaultOpenFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string configFileFullpath = string.Empty;
        int casOdStartuRelace = 0;

        // popřipade udelat konfiguraci, ze si treba muzu vypnout cas atd?? neco special jeste v configu.
        // ukládání, autosave... atd kontrola zmen, smazani souboru ASI HOTOVE?
        // rozdelit ten kod na class partialy... neco.. ASI HOTOVE?
        // BUTTON EXIT DONE! NA LEVÉ
        // TABY PRO REZIM A JEJICH POLE MUSI BYT? NEMUZU POUZIT TY ZE ZALOZEK CO VYTVARIM? DUPLIKATY? IDK KOUKNOUT NA TO.
        // dodelat placeholder pro nahrazovani a hledani? kdyz napisu neco, zmizi, kdyz prazdy je videt.
        // brush selection, textselection , caretbrush.. 
        // max taby dokonceno, error s message pri zavreni vsech projektu bez ulozeni a autosavu dokonceno
        // prochazeni s vypisem indexu radku a sloupce smazano, zbytecne, ulehceny kod.
        // styles buttony done
        // ukočení procházení..
        // max taby nove i u vytvareni souboru - vyhodnocovani je již po kliknutí na button, ne po vybrani souboru vic pro usery, jen pri tab on


        // aby neslo otevirat stejnou zalozku dvakrat?
        /// <summary>
        /// takže, ještě upravit to u heldani nebo nahrazovani, kdyz je pouze slova tak hledat cokoliv a opacne... to co tam je na to se prepne, to neni aktivni
        /// 
        /// 
        /// prepisu soubor, v pruzkumnikovi, tak smazat ten dosud otevreny?
        /// </summary>
        public MainWindow()
        {
            this.Loaded += MainWindowLoaded;
            InitializeComponent();
            obsahProgramu.Visibility = Visibility.Collapsed;
            DispatcherTimer casovac = new();
            casovac.Interval = new TimeSpan(0, 0, 0, 0, 1000);
            casovac.Tick += Casovac;
            casovac.Start();
            string root = defaultOpenFolder + "\\NotepadConfig";
            configFileFullpath = System.IO.Path.Combine(defaultOpenFolder, configFilePath); // v mainwindow to nejde, musi byt tady
            inputVyhledavaniVTextu.TextChanged += KontrolaInputuVyhledavani;
            vyrazNahrazujiciInput.TextChanged += KontrolaInputuNahrazeni;
            hledanyVyrazKNahrazeniInput.TextChanged += KontrolaInputuHledaniKNahrazeni;

            if (!Directory.Exists(root))
            {
                try
                {
                    Directory.CreateDirectory(root);
                    using (StreamWriter sw = new(configFileFullpath))
                    {
                        MessageBox.Show(configFileFullpath);
                        sw.WriteLine("Autosave: false");
                        sw.WriteLine("Mode: dark");
                    }
                    AutoSave.Content = "Zapnout AutoSave";
                    modeButton.Content = "LightMode";
                    autoSave = false;
                    darkMode = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    MessageBox.Show("Vytvořen konfigurační soubor.", "Oznámení", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            try
            {
                using (StreamReader sr = new(configFileFullpath))
                {
                    string text = "";
                    while ((text = sr.ReadLine()) != null)
                    {
                        for (int i = 0; i < text.Length; i++)
                        {
                            string[] parts = text.Split(": ");
                            if (parts[0] == "Autosave")
                            {
                                if (parts[1] == "true") { autoSave = true; AutoSave.Content = "Vypnout AutoSave"; }
                                else if (parts[1] == "false") { autoSave = false; AutoSave.Content = "Zapnout AutoSave"; }
                            }
                            if (parts[0] == "Mode")
                            {
                                if (parts[1] == "dark") { darkMode = true; modeButton.Content = "LightMode"; }
                                else if (parts[1] == "light") { darkMode = false; modeButton.Content = "DarkMode"; }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            vstupText.TextChanged += ZmenaObsahuVstupu;
            vstupText.AcceptsReturn = true; // asi enter?
            vstupText.SelectionChanged += ZmenaUmisteniKurzoruText;
        }

        bool ukazatMsgBoxUlozenoKeyUp = false;
        private void UlozitStavajiciSoubor(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(fullPath))
            {
                try
                {
                    using (StreamWriter sw = new(fullPath))
                    {
                        sw.Write(obsah);
                        MessageBox.Show("Obsah byl uložen", "Oznámení", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else NeniVybranyZadnySoubor();
        }
        private void Casovac(object? sender, EventArgs e)
        {
            DateTime aktualniCas = DateTime.Now;
            aktualniCasBlock.Text = aktualniCas.ToString();
            casOdStartuRelace += 1;
            int hodiny = 0;
            int minuty = 0;
            int sekundy = 0;
            int vypocetniSekundy = casOdStartuRelace; // nemuzu prepsat tu hodnotu

            if (vypocetniSekundy >= 3600)
            {
                hodiny = vypocetniSekundy / 3600;
                vypocetniSekundy %= 3600;
            }
            if (vypocetniSekundy >= 60)
            {
                minuty = vypocetniSekundy / 60;
                vypocetniSekundy %= 60;
            }
            sekundy = vypocetniSekundy;
            aktualniRelaceBlock.Text = "Relace: " + hodiny.ToString() + "h " + minuty.ToString() + "m " + sekundy.ToString() + "s";
        }
        private void Vytvorit(object sender, RoutedEventArgs e)
        {
            if (souboryNaNovemTabu)
            {
                if (!TestingMaximumNumberOfTabs())
                {
                    MessageBox.Show("Maximálni počet záložek dosažen.", "Maximum záložek", MessageBoxButton.OKCancel, MessageBoxImage.Error);
                    return;
                }
            }

            bool prvniZalozka = panelZalozek.Children.Count == 0;
            if (!souboryNaNovemTabu && !string.IsNullOrEmpty(fullPath))
            {
                KontrolaAktualniZalozky(fullPath, obsah);
            }
            SaveFileDialog saveFileDialog = new();
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            saveFileDialog.InitialDirectory = path;
            saveFileDialog.Title = "Vytváření souborů.";
            saveFileDialog.Filter = "Textový soubor (*.txt)|*.txt";
            bool? result = saveFileDialog.ShowDialog();
            fullPath = saveFileDialog.FileName;

            if (result == true)
            {
                if (souboryNaNovemTabu || prvniZalozka) // se vytváří vždy nová ta hlavní nebo zůstava ta prvni porad stalice? asi maze
                {
                    PridaniTabu(null, null);
                    ZalozkyCestySouboru.Add(fullPath);
                    ZalozkyNazvySouboru.Add(saveFileDialog.SafeFileName);
                    ZalozkyObsahyZalozek.Add(obsah);
                    ZalozkyIdentifikatory.Add(aktualniZalozka);
                } else
                {
                    ZalozkyObsahyZalozek[ZalozkyIndexAktualni] = "";
                    ZalozkyCestySouboru[ZalozkyIndexAktualni] = fullPath;
                    ZalozkyNazvySouboru[ZalozkyIndexAktualni] = saveFileDialog.SafeFileName;
                }
                    try
                    {
                        bool pripravenoZapsat = true;
                        if (Directory.Exists(path))
                        {
                            if (File.Exists(fullPath))
                            {
                                MessageBoxResult result1 = MessageBox.Show("Soubor již existuje. Chcete ho přepsat?", "Oznámení", MessageBoxButton.YesNo, MessageBoxImage.Question);
                                if (result1 == MessageBoxResult.No) { pripravenoZapsat = false; }
                            }
                            if (pripravenoZapsat)
                            {
                                using (StreamWriter sw = new StreamWriter(fullPath))
                                {
                                    sw.Write("");
                                }
                                obsahProgramu.Visibility = Visibility.Visible;
                                ZalozkyIndexAktualni = SpocitatIndexAktualnihoTabu();
                                vstupText.Text = "";
                                NastavitCaretIndexNaPosledniZnak();
                            }
                        }
                        else { MessageBox.Show("Cesta neexistuje."); }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                if (ZalozkySpany[ZalozkyIndexAktualni] is TextBlock textblock)
                {
                    if (textblock.Inlines.Any())
                    {
                        foreach (var inline in textblock.Inlines)
                        {
                            if (inline is Span spanElement)
                            {
                                spanElement.Inlines.Clear();
                                spanElement.Inlines.Add(new Run(saveFileDialog.SafeFileName));
                                //var spanContent = ((Run)spanElement.Inlines.FirstInline).Text;
                                break;
                            }
                        }
                    }

                }
            }
        }
        private void Otevrit(object sender, RoutedEventArgs e)
        {
            try
            {
                if (souboryNaNovemTabu)
                {
                    if (!TestingMaximumNumberOfTabs())
                    {
                        MessageBox.Show("Maximálni počet záložek dosažen.", "Maximum záložek", MessageBoxButton.OKCancel, MessageBoxImage.Error);
                        return;
                    }
                }

                bool prvniZalozka = panelZalozek.Children.Count == 0 ? true : false;
                oteviram = true; // jinak resource error

                if (!souboryNaNovemTabu && !string.IsNullOrEmpty(fullPath)) // pokud na stejnem tabu - kontrola, jinak na novem (starý zůstavá) nepřepisuje není třeba to kontorlovat.
                {
                    KontrolaAktualniZalozky(fullPath, obsah);
                }
                OpenFileDialog openFileDialog = new();
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (Directory.Exists(path))
                {
                    openFileDialog.InitialDirectory = path;
                    openFileDialog.Title = "Vyber si textový soubor.";
                    openFileDialog.Filter = "Textové dokumenty (*.txt)|*.txt";
                    bool? result = openFileDialog.ShowDialog(); // bool? je true,false a null
                    if (result == true)
                    {
                        if (souboryNaNovemTabu)
                        {
                            for (int i = 0; i < ZalozkyCestySouboru.Count; i++)
                            {

                                if (ZalozkyCestySouboru[i] == openFileDialog.FileName
                                    && ZalozkyIdentifikatory[i] != "deleted")
                                {
                                    // přesměrovat...
                                    ZalozkyIndexAktualni = i;
                                    aktualniZalozka = ZalozkyIdentifikatory[ZalozkyIndexAktualni];
                                    fullPath = ZalozkyCestySouboru[ZalozkyIndexAktualni];
                                    PrepnutiTabu(null,null);
                                    return;

                                }
                            }
                        }

                        fullPath = openFileDialog.FileName;
                        if (souboryNaNovemTabu || prvniZalozka)
                        {
                            PridaniTabu(null, null); // prepociam i novy index... ale kdyz nevolam, tak to musim pak zavolat?:
                            ZalozkyCestySouboru.Add(fullPath);
                            ZalozkyNazvySouboru.Add(openFileDialog.SafeFileName);
                            ZalozkyObsahyZalozek.Add(obsah);
                            ZalozkyIdentifikatory.Add(aktualniZalozka);
                        } else
                        {
                            ZalozkyObsahyZalozek[ZalozkyIndexAktualni] = "";
                            ZalozkyCestySouboru[ZalozkyIndexAktualni] = fullPath;
                            ZalozkyNazvySouboru[ZalozkyIndexAktualni] = openFileDialog.SafeFileName;
                        }
                        using (StreamReader sr = new StreamReader(fullPath))
                        {
                            ZalozkyIndexAktualni = SpocitatIndexAktualnihoTabu();
                            // ZalozkyObsahyZalozek[ZalozkyIndexAktualni] = obsah; // předtím než se provede textChanged -- zmenit index, jinak se provede event se spatnym indexem...
                            obsah = sr.ReadToEnd();
                            vstupText.Text = obsah;
                        }
                        obsahProgramu.Visibility = Visibility.Visible;
                        NastavitCaretIndexNaPosledniZnak();
                        var fileName = openFileDialog.SafeFileName;
                        var shortenName = "";
                        if (ZalozkySpany[ZalozkyIndexAktualni] is TextBlock textblock)
                        {
                            if (textblock.Inlines.Any())
                            {
                                foreach (var inline in textblock.Inlines)
                                {
                                    if (inline is Span spanElement)
                                    {
                                        spanElement.Inlines.Clear();
                                        for(int i = 0; i < fileName.Length; i++)
                                        {
                                            if (fileName.Length < 8)
                                            {
                                                if (i < 10) shortenName += fileName[i];
                                                else { break; }
                                            }
                                            else
                                            {
                                                if (i < 8) shortenName += fileName[i];
                                                else { shortenName += ".."; break; }
                                            }
                                        }
                                        spanElement.Inlines.Add(new Run(shortenName));
                                        // var spanContent = ((Run)spanElement.Inlines.FirstInline).Text;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Cesta k souboru neexistuje: (" + path + ")", "Upozornění", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                oteviram = false; // aby se neprovedel event textChanged kdyz jeste ote viram soubor
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ZmenaObsahuVstupu(object sender, TextChangedEventArgs e)
        {
            KurzorMysi();
            obsah = vstupText.Text;
            if (autoSave && !string.IsNullOrEmpty(fullPath) && !oteviram)
            {
                try
                {
                    if (File.Exists(fullPath))
                    {
                        using (StreamWriter sw = new(fullPath))
                        {
                            sw.Write(obsah);
                        }
                    }
                    else MessageBox.Show("Soubor neexistuje: " + fullPath);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }

            VypocetSlovAZnaku();
            if (ZalozkyObsahyZalozek.Count > 0 && panelZalozek.Children.Count > 0) // upravit
            {
                ZalozkyObsahyZalozek[ZalozkyIndexAktualni] = obsah; 
            }
        }
        private void VypocetSlovAZnaku()
        {
            string text = vstupText.Text;
            char[] oddelovace = new char[] { ' ', '\n', '\r', '\t' };
            string[] slova = text.Split(oddelovace, StringSplitOptions.RemoveEmptyEntries);
            int pocetSlov = slova.Length;
            pocetSlovBlock.Text = Convert.ToString("Počet slov: " + pocetSlov);

            int pocetOdradkovani = 0; // kvuli \r\n jsou dva znaky
            for (int k = 0; k < text.Length; k++)
            {
                if (text[k] == '\n') pocetOdradkovani++;
            }
            int pocetZnaku = vstupText.Text.Length - pocetOdradkovani;
            pocetZnakuBlock.Text = Convert.ToString("Počet znaků: " + pocetZnaku);
        }
        private void Autosave(object sender, RoutedEventArgs e)
        {
            try
            {
                string celyText = "";
                using (StreamReader sr = new(configFileFullpath))
                {
                    while (!sr.EndOfStream)
                    {
                        if(!string.IsNullOrEmpty(celyText)) {
                            celyText += "\r\n";
                        }
                        string line = sr.ReadLine();

                        string[] parts = line.Split(": ");
                        if (parts[0] != "Autosave") {
                            celyText += line; // neřeším...
                        } else
                        {
                            if(autoSave) { celyText += parts[0] + ": false"; AutoSave.Content = "Zapnout Autosave"; autoSave = false; }
                            else { celyText += parts[0] + ": true"; AutoSave.Content = "Vypnout Autosave"; autoSave = true; }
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
        }
        public void KontrolaAktualniZalozky(string fullPth, string obsahFile)
        {
            string ulozenyObsah = "";
            if (!string.IsNullOrEmpty(fullPth))
            {
                try
                {
                    using (StreamReader sr = new(fullPth))
                    {
                        ulozenyObsah = sr.ReadToEnd();
                    }
                    if (ulozenyObsah != obsahFile)
                    {
                        MessageBoxResult odpoved =
                        MessageBox.Show("Chcete uložit neuloženou práci?", "Uložení souboru", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (odpoved == MessageBoxResult.Yes)
                        {
                            using StreamWriter sw = new(fullPth);
                            sw.Write(obsahFile);
                            MessageBox.Show("Obsah byl uložen", "Oznámení", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private List<string> KontrolaUlozenychZalozek()
        {
            List<string> indexyTabuCoNejsouUlozene = new();

            for (int i = 0; i < ZalozkyCestySouboru.Count; i++)
            {
                if (ZalozkyIdentifikatory[i] != "deleted") {
                    string fullPth = ZalozkyCestySouboru[i];
                    string obsahZalozky = ZalozkyObsahyZalozek[i];
                    try
                    {
                        using (StreamReader sr = new(fullPth))
                        {
                            string ulozenyObsah = sr.ReadToEnd();
                            if (ulozenyObsah != obsahZalozky)
                            {
                                indexyTabuCoNejsouUlozene.Add(ZalozkyNazvySouboru[i]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            return indexyTabuCoNejsouUlozene;
        } 
        private void OtevritVPruzkumnikovi(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(fullPath))
            {
                NeniVybranyZadnySoubor();
            }
            else
            {
                try
                {
                    string arguments = $"/select, \"{fullPath}\"";
                    System.Diagnostics.Process.Start("explorer.exe", arguments);
                }
                catch (System.Exception ex)
                {
                    Console.WriteLine($"Nastala chyba: {ex.Message}");
                }
            }
        }

        private void KurzorMysi()
        {
            int poziceKurzoru = vstupText.CaretIndex;
            caretIndexBlock.Text = "CaretIndex: " + poziceKurzoru;
            string text = vstupText.Text;
            int cisloRadku = 1;
            int cisloSloupce = 1;

            for (int i = 0; i <= text.Length; i++)
            {
                if (i == poziceKurzoru)
                {
                    cisloRadkuBlock.Text = "Řádek: " + cisloRadku; cisloSloupceBlock.Text = "Sloupec: " + cisloSloupce;
                    break;
                }
                if (text[i] == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                {
                    cisloRadku++; cisloSloupce = 1;
                }
                else if (text[i] != '\n' && text[i] != '\r')
                {
                    cisloSloupce++;
                }
            }
        }
        private void SmazatSoubor(object sender, RoutedEventArgs e) // mazani jeste mozna nejak doladit
        {
            if (File.Exists(fullPath))
            {
                MessageBoxResult result = MessageBox.Show("Opravdu checete odstranit tento soubor?", "Upozornění", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        File.Delete(fullPath);
                        MessageBox.Show("Soubor: " + fullPath + " byl smazán.", "Oznámení", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    if (ZalozkyCelyKontejner[ZalozkyIndexAktualni] is Border kontejner)
                    {
                        panelZalozek.Children.Remove(kontejner);
                        ZalozkyIdentifikatory[ZalozkyIndexAktualni] = "deleted";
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
                        fullPath = "";
                        obsah = "";
                    }
                }
            }
            else NeniVybranyZadnySoubor();
        }
        private void UkonceniProgramu(object sender, CancelEventArgs e)
        {
            List<string> indexyTabuCoNejsouUlozene = KontrolaUlozenychZalozek();
            int pocetTabu = indexyTabuCoNejsouUlozene.Count;
            if (pocetTabu > 0)
            {
                MessageBoxResult odpoved = MessageBox.Show("Máte neuložené soubory. Chcete je uložit?: " + string.Join(", ",indexyTabuCoNejsouUlozene), "Ukončení s uložením", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (odpoved == MessageBoxResult.Yes)
                {
                    for (int i = 0; i < ZalozkyCestySouboru.Count; i++)
                    {
                        if (ZalozkyIdentifikatory[i] != "deleted")
                        {
                            string fullPth = ZalozkyCestySouboru[i];
                            string obsahZalozky = ZalozkyObsahyZalozek[i];

                            using (StreamWriter sw = new(fullPth))
                            {
                                sw.WriteLine(obsahZalozky);
                            }
                        }
                    }
                    MessageBox.Show("Soubory uloženy","Uloženo",MessageBoxButton.OK,MessageBoxImage.Information);
                }
            }
        }

        public MainWindow(string fullPathCMD,string fileName) : this()
        {
            fullPath = fullPathCMD;
            string textOfOpenedFile = "";
            try
            {
                if (File.Exists(fullPathCMD))
                {
                    using (StreamReader sr = new StreamReader(fullPathCMD))
                    {
                        textOfOpenedFile = sr.ReadToEnd();
                    }
                    bool prvniZalozka = panelZalozek.Children.Count == 0 ? true : false;
                    if (souboryNaNovemTabu || prvniZalozka)
                    {
                        PridaniTabu(null, null);
                    }
                    if (souboryNaNovemTabu || prvniZalozka)
                    {
                        ZalozkyCestySouboru.Add(fullPathCMD);
                        ZalozkyNazvySouboru.Add(fileName);
                        ZalozkyObsahyZalozek.Add(textOfOpenedFile);
                        ZalozkyIdentifikatory.Add(aktualniZalozka);
                    }
                    vstupText.Text = textOfOpenedFile;
                    obsahProgramu.Visibility = Visibility.Visible;
                    NastavitCaretIndexNaPosledniZnak();

                    if (ZalozkySpany[ZalozkyIndexAktualni] is TextBlock textblock)
                    {
                        if (textblock.Inlines.Any())
                        {
                            foreach (var inline in textblock.Inlines)
                            {
                                if (inline is Span spanElement)
                                {
                                    var spanContent = ((Run)spanElement.Inlines.FirstInline).Text;
                                    spanElement.Inlines.Clear();
                                    spanElement.Inlines.Add(new Run(fileName));
                                    break;
                                }
                            }
                        }

                    }
                }
                else MessageBox.Show("Soubor neexistuje.", "Soubor", MessageBoxButton.OKCancel, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ZmenaVelikostiOkna(object sender, SizeChangedEventArgs e)
        {
            // tadyto kdyžtak až budu dělat responzivitu?
            return;
        }
        
        private void NastavitCaretIndexNaPosledniZnak()
        {
            var vstupTxt = vstupText;
            if (vstupTxt.Text.Length > 0)
            {
                vstupTxt.CaretIndex = vstupTxt.Text.Length;
            }
            vstupTxt.Focus();
        }
        private void NeniVybranyZadnySoubor()
        {
            MessageBox.Show("Není vybraný žádný soubor!", "Informace", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void VypnoutProgram()
        {
            System.Windows.Application.Current.Shutdown();
        }

        private void HledatPouzeSlova(object sender, RoutedEventArgs e)
        {
            var button = buttonPouzeSlovaHledani;
            button.Content = button.Content.ToString() == "Pouze slova" ? "Cokoliv" : "Pouze slova";
        }
        private void ZmenaUmisteniKurzoruText(object sender, RoutedEventArgs e)
        {
            KurzorMysi();
        }

    } // mainwindow
} // namespace

