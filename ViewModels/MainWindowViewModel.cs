using CommunityToolkit.Mvvm.ComponentModel;
using Trening.Models;

namespace Trening.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly GusenkovContext _context;

        [ObservableProperty]
        private ViewModelBase? pageSwither;

        [ObservableProperty]
        private User? loginUser=null;

        public static MainWindowViewModel? Instance { get; set; }

        public MainWindowViewModel():this(new GusenkovContext()) { }

        public MainWindowViewModel(GusenkovContext context)
        {
            _context = context;
            Instance = this;
            PageSwither = new LoginViewModel(_context);
        }
        
    }
}
