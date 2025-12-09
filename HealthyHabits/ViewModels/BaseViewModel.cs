using CommunityToolkit.Mvvm.ComponentModel;

namespace HealthyHabits.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        bool _isBusy;
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        string _title = string.Empty;
        public string Title { get => _title; set => SetProperty(ref _title, value); }
    }
}
