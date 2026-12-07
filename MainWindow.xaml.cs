using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Szkola
{
    public partial class MainWindow : Window
    {
        List<Grupa> klasy = new List<Grupa>();

        string plikWejsciowy = "uczniowie.txt";
        string plikWynikowy = "wynik.txt";

        public MainWindow()
        {
            InitializeComponent();

            Wczytaj();
            WyswietlKlasy();
        }

        // Wczytywanie uczniow z pliku
        void Wczytaj()
        {
            if (!File.Exists(plikWejsciowy))
            {
                MessageBox.Show("Nie mozna otworzyc pliku uczniowie.txt");
                return;
            }

            string[] linie = File.ReadAllLines(plikWejsciowy);

            foreach (string linia in linie)
            {
                string[] dane = linia.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries
                );

                if (dane.Length != 4)
                    continue;

                string imie = dane[0];
                string nazwisko = dane[1];
                string nazwaKlasy = dane[2];

                if (!int.TryParse(dane[3], out int nr))
                    continue;

                Uczen u = new Uczen(
                    imie,
                    nazwisko,
                    nazwaKlasy,
                    nr
                );

                // Sprawdzanie czy klasa juz istnieje
                Grupa grupa = klasy.FirstOrDefault(
                    k => k.Nazwa == nazwaKlasy
                );

                // Jesli nie istnieje, tworzymy nowa
                if (grupa == null)
                {
                    grupa = new Grupa(nazwaKlasy);
                    klasy.Add(grupa);
                }

                grupa.Dodaj(u);
            }
        }

        // Wyswietlanie klas w zakladkach
        void WyswietlKlasy()
        {
            tabKlasy.Items.Clear();

            if (klasy.Count == 0)
            {
                txtUczniowie.Text = "Brak uczniow.";
                return;
            }

            foreach (Grupa grupa in klasy)
            {
                TabItem zakladka = new TabItem();

                zakladka.Header = grupa.Nazwa;
                zakladka.Tag = grupa;

                tabKlasy.Items.Add(zakladka);
            }

            tabKlasy.SelectionChanged += TabKlasy_SelectionChanged;

            tabKlasy.SelectedIndex = 0;

            PokazUczniow();
        }

        // Zmiana zakladki
        void TabKlasy_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            PokazUczniow();
        }

        // Wyswietlanie uczniow wybranej klasy
        void PokazUczniow()
        {
            TabItem wybrana = tabKlasy.SelectedItem as TabItem;

            if (wybrana == null)
                return;

            Grupa grupa = wybrana.Tag as Grupa;

            if (grupa == null)
                return;

            txtUczniowie.Clear();

            foreach (Uczen u in grupa.Uczniowie)
            {
                txtUczniowie.AppendText(
                    u.Imie + " " +
                    u.Nazwisko + " " +
                    u.Klasa + " " +
                    u.Nr + Environment.NewLine
                );
            }
        }

        // Przycisk sortowania
        private void btnSortuj_Click(
            object sender,
            RoutedEventArgs e)
        {
            Sortuj();

            Zapisz();

            WyswietlKlasy();

            MessageBox.Show("Dane zostaly posortowane i zapisane!");
        }

        // Sortowanie uczniow i klas
        void Sortuj()
        {
            // Sortowanie uczniow wedlug nazwisk
            foreach (Grupa grupa in klasy)
            {
                grupa.Sortuj();
            }

            // Sortowanie klas wedlug numerow
            klasy = klasy
                .OrderBy(k =>
                {
                    string liczba = new string(
                        k.Nazwa.TakeWhile(char.IsDigit).ToArray()
                    );

                    return int.TryParse(liczba, out int nr)
                        ? nr
                        : int.MaxValue;
                })
                .ToList();
        }

        // Zapisywanie danych do pliku
        void Zapisz()
        {
            using (StreamWriter plik = new StreamWriter(plikWynikowy))
            {
                foreach (Grupa grupa in klasy)
                {
                    foreach (Uczen u in grupa.Uczniowie)
                    {
                        plik.WriteLine(
                            u.Imie + " " +
                            u.Nazwisko + " " +
                            u.Klasa + " " +
                            u.Nr
                        );
                    }

                    plik.WriteLine();
                }
            }
        }
    }

    // Klasa Uczen
    public class Uczen
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Klasa { get; set; }
        public int Nr { get; set; }

        public Uczen(
            string imie,
            string nazwisko,
            string klasa,
            int nr)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Klasa = klasa;
            Nr = nr;
        }
    }

    // Klasa Grupa
    public class Grupa
    {
        public string Nazwa { get; set; }

        public List<Uczen> Uczniowie { get; set; }

        public Grupa(string nazwa)
        {
            Nazwa = nazwa;
            Uczniowie = new List<Uczen>();
        }

        // Dodawanie ucznia
        public void Dodaj(Uczen u)
        {
            Uczniowie.Add(u);
        }

        // Sortowanie uczniow
        public void Sortuj()
        {
            Uczniowie = Uczniowie
                .OrderBy(u => u.Nazwisko)
                .ToList();
        }
    }
}