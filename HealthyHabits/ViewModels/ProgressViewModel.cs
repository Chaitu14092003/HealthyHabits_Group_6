using CommunityToolkit.Mvvm.ComponentModel;
using HealthyHabits.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyHabits.ViewModels
{
    public partial class ProgressViewModel : BaseViewModel
    {
        private readonly IHabitRepository _repo;

        public ObservableCollection<double> Streaks { get; } = new();

        public ProgressViewModel(IHabitRepository repo)
        {
            _repo = repo;
            Title = "Progress";
        }

        public async Task LoadAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                Streaks.Clear();
                var list = await _repo.GetHabitsAsync();
                foreach (var h in list)
                    Streaks.Add(h.Streak);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
