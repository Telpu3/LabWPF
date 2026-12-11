using Lab1Wpf.ViewModels;

namespace Lab1Wpf.Models
{
    // Наследуемся от ViewModelBase, чтобы UI видел изменения
    public class SampleRow : ViewModelBase
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private int _value;
        public int Value
        {
            get => _value;
            set { _value = value; OnPropertyChanged(); }
        }
    }
}