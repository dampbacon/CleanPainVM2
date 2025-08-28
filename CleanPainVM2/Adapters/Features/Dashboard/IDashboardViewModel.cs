using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
namespace CleanPainVM2.Adapters.Features.Dashboard
{

    public interface IDashboardViewModel : INotifyPropertyChanged
    {
        //TESTCODE
        string? Text { get; set; }
        string? Error { get; }

        IRelayCommand LoadTextCommand { get; }
        IRelayCommand ValidateTextCommand { get; }

        // Test code
        void PrintState();
    }
}