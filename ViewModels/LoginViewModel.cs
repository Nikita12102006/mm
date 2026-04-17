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
    public partial class LoginViewModel: ViewModelBase
    {
        private readonly GusenkovContext _context;

        public LoginViewModel() : this(new GusenkovContext())
        {
           
        }

        public LoginViewModel(GusenkovContext context)
        {
            _context = context;
        }

        [ObservableProperty]
        private string? email = "";

        [ObservableProperty]
        private string? password = "";

        [ObservableProperty]
        private string? errorMessage = "";

        [RelayCommand]
        private void Login()
        {
            try
            {
                var user = _context.Users.FirstOrDefault(x => x.Email == Email && x.Password == Password);
                if (user != null)
                {
                    MainWindowViewModel.Instance!.LoginUser = user;
                    MainWindowViewModel.Instance!.PageSwither = new MainViewModel(_context,user);
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Неизвестная ошибка" + ex.Message;
            }
            
        }
    }
}
