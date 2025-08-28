using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace CleanPainVM2.Adapters.Features.Dashboard
{

    internal partial class DashboardViewModel : ObservableObject, IDashboardViewModel
    {
        public required TextPresenter TextPresenter { get; init; }
        public required ValidationPresenter ValidationPresenter { get; init; }

        private IRelayCommand? _loadTextCommand;
        private IRelayCommand? _validateTextCommand;

        [ObservableProperty]
        private string? _text;

        [ObservableProperty]
        private string? _error;

        public DashboardViewModel(TextPresenter textPresenter, ValidationPresenter validationPresenter)
        {
            TextPresenter = textPresenter;
            ValidationPresenter = validationPresenter;

            textPresenter.SetViewModel(this);
            validationPresenter.SetViewModel(this);
        }

        public IRelayCommand LoadTextCommand => _loadTextCommand ??= new RelayCommand(() => TextPresenter.LoadText());
        public IRelayCommand ValidateTextCommand => _validateTextCommand ??= new RelayCommand(() => ValidationPresenter.ValidateText(Text ?? ""));

        internal void SetText(string text)
        {
            Text = text;
            Error = null;
        }

        internal void SetError(string? error) => Error = error;

        public void PrintState() => Console.WriteLine($" > Text: '{Text}', Error: '{Error ?? "None"}'");
    }
}