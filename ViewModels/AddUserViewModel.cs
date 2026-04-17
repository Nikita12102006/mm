using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trening.Models;

namespace Trening.ViewModels
{
    public partial class AddUserViewModel:ViewModelBase
    {
        private readonly GusenkovContext _context;
        private readonly User _currentUser;

        public AddUserViewModel(GusenkovContext context, User currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        [ObservableProperty]
        private string? login = "";

        [ObservableProperty]
        private string? password = "";
        [ObservableProperty]
        private string? errorMessage = "";

        [RelayCommand]
        private async Task AddAsync()
        {
            try
            {
                var user = new User()
                {
                    UsersId = Guid.NewGuid().ToString(),
                    Name = Login,
                    Email = Login,
                    FullName = Login,
                    Password = Password,
                    RoleId = 2,
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                MainWindowViewModel.Instance!.PageSwither = new MainViewModel(_context, _currentUser);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Неизвестная ошибка при добавлении";
            }
        }
    }
}
