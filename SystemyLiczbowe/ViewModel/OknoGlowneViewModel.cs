using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SystemyLiczbowe.Model;

namespace SystemyLiczbowe.ViewModel
{
   public class OknoGlowneViewModel : INotifyPropertyChanged
    {
        private string _liczbaDziesietna;
        private string _liczbaDwojkowa;
        private string _liczbaOsemkowa;
        private string _liczbaSzesnastkowa;



        public string LiczbaDziesietna
        {
            get => _liczbaDziesietna;
            set
            {
                if (_liczbaDziesietna != value) // Tylko jeśli wartość faktycznie się zmienia
                {
                    _liczbaDziesietna = value;
                    OnPropertyChanged(nameof(LiczbaDziesietna));
                    PrzeliczZDziesietnego();
                }
            }
        }

        
        public string LiczbaDwojkowa
        {
            get => _liczbaDwojkowa;
            set
            {
                if (_liczbaDwojkowa != value)
                {
                    _liczbaDwojkowa = value;
                    OnPropertyChanged(nameof(LiczbaDwojkowa));
                    PrzeliczNaDziesietny(2);
                }
            }
        }

        public string LiczbaOsemkowa
        {
            get => _liczbaOsemkowa;
            set
            {
                if (_liczbaOsemkowa != value)
                {
                    _liczbaOsemkowa = value;
                    OnPropertyChanged(nameof(LiczbaOsemkowa));
                    PrzeliczNaDziesietny(8);
                }
            }
        }

        public string LiczbaSzesnastkowa
        {
            get => _liczbaSzesnastkowa;
            set
            {
                if (_liczbaSzesnastkowa != value)
                {
                    _liczbaSzesnastkowa = value;
                    OnPropertyChanged(nameof(LiczbaSzesnastkowa));
                    PrzeliczNaDziesietny(16);
                }
            }
        }


   
        public ICommand WyczyscCommand { get; }
        public ICommand ZamknijCommand { get; }

        public OknoGlowneViewModel()
        {
        

            WyczyscCommand = new RelayCommand(_ => Wyczysc());
            ZamknijCommand = new RelayCommand(_ => Zamknij());
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void PrzeliczZDziesietnego()
        {
            if (long.TryParse(_liczbaDziesietna, out long liczba))
            {
                LiczbaDwojkowa = SystemLiczbowy.KonwertujZDziesietnego(liczba, 2);
                LiczbaOsemkowa = SystemLiczbowy.KonwertujZDziesietnego(liczba, 8);
                LiczbaSzesnastkowa = SystemLiczbowy.KonwertujZDziesietnego(liczba, 16);
            }
            else
            {
                LiczbaDwojkowa = LiczbaOsemkowa = LiczbaSzesnastkowa = string.Empty;
            }
        }


        private void PrzeliczNaDziesietny(int system)
        {
            try
            {
                // Pobieramy wartość z odpowiedniego pola
                string liczbaWejsciowa = system switch
                {
                    2 => LiczbaDwojkowa ?? string.Empty,
                    8 => LiczbaOsemkowa ?? string.Empty,
                    16 => LiczbaSzesnastkowa ?? string.Empty,
                    _ => string.Empty
                };

                Console.WriteLine($"PrzeliczNaDziesietny: system={system}, liczbaWejsciowa={liczbaWejsciowa}");

                // Jeśli pole jest puste, nic nie robimy
                if (string.IsNullOrEmpty(liczbaWejsciowa))
                {
                    LiczbaDwojkowa = LiczbaDziesietna = LiczbaOsemkowa = LiczbaSzesnastkowa = string.Empty;
                    Console.WriteLine("Liczba wejściowa była pusta!");
                    return;
                }

                // Konwertujemy na system dziesiętny
                LiczbaDziesietna = SystemLiczbowy.KonwertujNaDziesietny(liczbaWejsciowa, system).ToString();
                Console.WriteLine($"Nowa LiczbaDziesietna: {LiczbaDziesietna}");

                // Przeliczamy na inne systemy, żeby uzupełnić pola
                PrzeliczZDziesietnego();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd w PrzeliczNaDziesietny: {ex.Message}");
                LiczbaDziesietna = string.Empty;
            }
        }

    


        private void Wyczysc()
        {
            LiczbaDwojkowa = LiczbaDziesietna = LiczbaOsemkowa = LiczbaSzesnastkowa = string.Empty;
        }

        private void Zamknij()
        {
            MessageBoxResult result = MessageBox.Show("Czy napewno zamknac aplikacje?" , "Potwierdzenie" , MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                System.Windows.Application.Current.Shutdown();
            }
        }
    }
}
