using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace WPF
{
    public class RekordWynagrodzenia
    {
        public string Data { get; set; } = string.Empty;
        public string Brutto { get; set; } = string.Empty;
        public string Umowa { get; set; } = string.Empty;
        public string Netto { get; set; } = string.Empty;
        public string Ulga { get; set; } = string.Empty;
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<RekordWynagrodzenia> ListaRekordow { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            ListaRekordow = new ObservableCollection<RekordWynagrodzenia>();
            dgHistoria.ItemsSource = ListaRekordow;

            ListaRekordow.Add(new RekordWynagrodzenia { Data = "2023-10-27", Brutto = "5000,00", Umowa = "O pracę", Netto = "3500,00", Ulga = "Tak" });
            ListaRekordow.Add(new RekordWynagrodzenia { Data = "2023-10-20", Brutto = "4500,00", Umowa = "Zlecenie", Netto = "3150,00", Ulga = "Nie" });
            ListaRekordow.Add(new RekordWynagrodzenia { Data = "2023-10-13", Brutto = "5500,00", Umowa = "O pracę", Netto = "3850,00", Ulga = "Tak" });
        }

        private void BtnObliczIZapisz_Click(object sender, RoutedEventArgs e)
        {
            string wpisanyTekst = txtBrutto.Text.Trim().Replace('.', ',');
            if (!double.TryParse(wpisanyTekst, NumberStyles.Any, new CultureInfo("pl-PL"), out double kwotaBrutto) ||
                !KalkulatorWynagrodzen.WalidujKwoteBrutto(kwotaBrutto))
            {
                MessageBox.Show("Proszę podać poprawną dodatnią kwotę brutto!", "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string rodzajUmowy = rbUmowaOPrace.IsChecked == true ? "Umowa o pracę" : "Umowa zlecenie";
            bool czyUlgaDlaMlodych = chkUlgaDlaMlodych.IsChecked ?? false;

            KalkulatorWynagrodzen kalkulator = new KalkulatorWynagrodzen(kwotaBrutto, rodzajUmowy, czyUlgaDlaMlodych);

            double zusSpoleczny = kalkulator.ObliczZusSpoleczny();
            double skladkaZdrowotna = kalkulator.ObliczSkladkeZdrowotna();
            double zaliczkaPit = kalkulator.ObliczZaliczkePit();
            double kwotaNetto = kalkulator.ObliczWynagrodzenieNetto();

            txtWynikNettoGlowny.Text = $"Wynagrodzenie netto: {kwotaNetto:N2} PLN";
            txtSzczegolyZus.Text = $"Składki ZUS (społeczne): {zusSpoleczny:N2} PLN";
            txtSzczegolyZdrowotne.Text = $"Składka zdrowotna: {skladkaZdrowotna:N2} PLN";
            txtSzczegolyPit.Text = $"Zaliczka na podatek PIT: {zaliczkaPit:N2} PLN";

            string skrotUmowy = rbUmowaOPrace.IsChecked == true ? "O pracę" : "Zlecenie";
            ListaRekordow.Insert(0, new RekordWynagrodzenia
            {
                Data = DateTime.Now.ToString("yyyy-MM-dd"),
                Brutto = kwotaBrutto.ToString("N2"),
                Umowa = skrotUmowy,
                Netto = kwotaNetto.ToString("N2"),
                Ulga = czyUlgaDlaMlodych ? "Tak" : "Nie"
            });
        }
    }
}