using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;
using Lab1Wpf.Models;

namespace Lab1Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // --- Логика для вкладки 1 (Настройки) ---
        private string _selectedTheme = "Светлая";
        public string SelectedTheme
        {
            get => _selectedTheme;
            set { _selectedTheme = value; OnPropertyChanged(); }
        }

        private double _fontSize = 14;
        public double FontSize
        {
            get => _fontSize;
            set { _fontSize = value; OnPropertyChanged(); }
        }

        // --- Логика для вкладки 2 (Оттенки) ---
        public ObservableCollection<ShadeItem> PrimaryShades { get; set; }
        public ObservableCollection<ShadeItem> AccentShades { get; set; }
        public ObservableCollection<ShadeItem> SuccessShades { get; set; }
        public ObservableCollection<ShadeItem> ErrorShades { get; set; }
        public ObservableCollection<ShadeItem> InfoShades { get; set; }

        public MainViewModel()
        {
            // Заполняем таблицы при старте
            PrimaryShades = GenerateShades("#6200EE", "Primary");
            AccentShades = GenerateShades("#03DAC6", "Accent");
            SuccessShades = GenerateShades("#4CAF50", "Success");
            ErrorShades = GenerateShades("#F44336", "Error");
            InfoShades = GenerateShades("#2196F3", "Info");
        }

        // --- Вспомогательные методы (Лр1) ---
        private ObservableCollection<ShadeItem> GenerateShades(string baseHex, string baseName)
        {
            var result = new ObservableCollection<ShadeItem>();
            var baseColor = (Color)ColorConverter.ConvertFromString(baseHex);
            double[] t = { 0.9, 0.7, 0.5, 0.3, 0.15, 0.0, -0.15, -0.3, -0.45, -0.6 };

            for (int i = 0; i < t.Length; i++)
            {
                Color c = t[i] >= 0 ? Mix(baseColor, Colors.White, t[i])
                                    : Mix(baseColor, Colors.Black, -t[i]);
                result.Add(new ShadeItem
                {
                    Name = baseName + " " + (100 + i * 100),
                    Rgb = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B),
                    Brush = new SolidColorBrush(c)
                });
            }
            return result;
        }

        private Color Mix(Color a, Color b, double t)
        {
            return Color.FromRgb(
                (byte)(a.R * (1 - t) + b.R * t),
                (byte)(a.G * (1 - t) + b.G * t),
                (byte)(a.B * (1 - t) + b.B * t));
        }
    }
}