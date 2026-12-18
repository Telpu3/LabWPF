using Lab1Wpf.Commands;
using Lab1Wpf.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Lab1Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // --- Логика для вкладки 1 (Настройки) ---
        private string _selectedTheme = "Светлая";
        private double _fontSize = 14;
        public double FontSize
        {
            get => _fontSize;
            set { _fontSize = value; OnPropertyChanged(); }
        }
        private FontFamily _selectedFont = new FontFamily("Segoe UI");
        public FontFamily SelectedFont
        {
            get => _selectedFont;
            set { _selectedFont = value; OnPropertyChanged(); }
        }
        // --- Логика для вкладки 5 (Типы привязок) ---
        private string _demoText = "Начальный текст";
        public string DemoText
        {
            get => _demoText;
            set { _demoText = value; OnPropertyChanged(); }
        }

        private string _oneTimeText = "Зафиксировано";
        public string OneTimeText
        {
            get => _oneTimeText;
            set { _oneTimeText = value; OnPropertyChanged(); }
        }
        // --- Логика для вкладки 2 (Оттенки) ---
        public ObservableCollection<ShadeItem> PrimaryShades { get; set; }
        public ObservableCollection<ShadeItem> AccentShades { get; set; }
        public ObservableCollection<ShadeItem> SuccessShades { get; set; }
        public ObservableCollection<ShadeItem> ErrorShades { get; set; }
        public ObservableCollection<ShadeItem> InfoShades { get; set; }

        // --- Логика для вкладки 3 (Таблицы CRUD) ---
        public ObservableCollection<SampleRow> SourceRows { get; set; }
        public ObservableCollection<SampleRow> TargetRows { get; set; }

        private SampleRow _selectedSourceRow;
        public SampleRow SelectedSourceRow
        {
            get => _selectedSourceRow;
            set { _selectedSourceRow = value; OnPropertyChanged(); }
        }

        private SampleRow _selectedTargetRow;
        public SampleRow SelectedTargetRow
        {
            get => _selectedTargetRow;
            set { _selectedTargetRow = value; OnPropertyChanged(); }
        }

        private SampleRow _clipboardRow;

        // Команды
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand PasteCommand { get; }
        public MainViewModel()
        {
            // Заполняем таблицы при старте
            PrimaryShades = GenerateShades("#6200EE", "Primary");
            AccentShades = GenerateShades("#03DAC6", "Accent");
            SuccessShades = GenerateShades("#4CAF50", "Success");
            ErrorShades = GenerateShades("#F44336", "Error");
            InfoShades = GenerateShades("#2196F3", "Info");
            // Инициализация таблиц для CRUD
            SourceRows = new ObservableCollection<SampleRow>
            {
                new SampleRow { Id = 1, Name = "Строка 1", Value = 10 },
                new SampleRow { Id = 2, Name = "Строка 2", Value = 20 }
            };
            TargetRows = new ObservableCollection<SampleRow>();

            // Настройка команд
            AddCommand = new RelayCommand(_ =>
            {
                int newId = SourceRows.Count > 0 ? SourceRows[SourceRows.Count - 1].Id + 1 : 1;
                SourceRows.Add(new SampleRow { Id = newId, Name = "Новая", Value = 0 });
            });

            DeleteCommand = new RelayCommand(_ =>
            {
                if (SelectedSourceRow != null)
                    SourceRows.Remove(SelectedSourceRow);
            });

            CopyCommand = new RelayCommand(_ =>
            {
                if (SelectedSourceRow != null)
                {
                    _clipboardRow = new SampleRow
                    {
                        Id = SelectedSourceRow.Id,
                        Name = SelectedSourceRow.Name,
                        Value = SelectedSourceRow.Value
                    };
                }
            });

            PasteCommand = new RelayCommand(_ =>
            {
                if (_clipboardRow != null)
                {
                    TargetRows.Add(new SampleRow
                    {
                        Id = _clipboardRow.Id,
                        Name = _clipboardRow.Name,
                        Value = _clipboardRow.Value
                    });
                }
            });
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
        public string SelectedTheme
        {
            get => _selectedTheme;
            set
            {
                _selectedTheme = value;
                OnPropertyChanged();
                ApplyTheme();
            }
        }

        private void ApplyTheme()
        {
            var themeUri = _selectedTheme == "Тёмная"
                ? new Uri("Resources/ThemeDark.xaml", UriKind.Relative)
                : new Uri("Resources/ThemeLight.xaml", UriKind.Relative);

            var themeDict = new ResourceDictionary { Source = themeUri };
            var stylesDict = new ResourceDictionary { Source = new Uri("Resources/Styles.xaml", UriKind.Relative) };

            var merged = Application.Current.Resources.MergedDictionaries;
            merged.Clear();
            merged.Add(themeDict);
            merged.Add(stylesDict);
        }
    }
}