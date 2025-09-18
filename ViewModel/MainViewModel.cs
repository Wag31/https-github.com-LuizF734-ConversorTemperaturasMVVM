using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ConversorTemperaturasMVVM.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // Notificação de alteração para a View
        private void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public event PropertyChangedEventHandler PropertyChanged;


        // Valor digitado pelo usuário
        string _amountText = string.Empty;
        public string AmountText
        {
            get => _amountText;
            set
            {
                if (_amountText != value)
                {
                    _amountText = value;
                    OnPropertyChanged();
                }
            }
        }

        // Resultado da conversão
        string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            set
            {
                if (_resultText != value)
                {
                    _resultText = value;
                    OnPropertyChanged();
                }
            }
        }

        // Commands
        public ICommand ConvertCommand { get; }
        public ICommand ClearCommand { get; }

        public MainViewModel()
        {
            ConvertCommand = new Command(Convert);
            ClearCommand = new Command(Clear);
        }

        //Lógica de conversão Celsius -> Fahrenheit
        void Convert()
        {
            if (string.IsNullOrWhiteSpace(AmountText))
            {
                ResultText = "Digite um valor!";
                return;
            }

            //Tenta converter para double
            if (double.TryParse(AmountText.Replace(".", ","), out double celsius))
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                ResultText = $"{celsius} °C = {fahrenheit:F2} °F";
            }
            else
            {
                ResultText = "Digite um valor válido!";
            }
        }

        // Limpar campos
        void Clear()
        {
            AmountText = string.Empty;
            ResultText = string.Empty;
        }


    }
}
