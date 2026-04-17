using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trening.Models;

namespace Trening.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {

        
        private readonly GusenkovContext _context;
        [ObservableProperty] private User? currentUser;
        [ObservableProperty] private User? selectedUser;
        [ObservableProperty] private ObservableCollection<User> users = new();
        [ObservableProperty] private string? poiskText = string.Empty;
        [ObservableProperty] private string? sortButtonText;
        [ObservableProperty] private bool sortsos = true;

        [RelayCommand]
        public void Load()
        {
            var quary = _context.Users.Include(u => u.Role).AsQueryable();
            if (!string.IsNullOrEmpty(poiskText))
            {
                quary = quary.Where(x => x.FullName.Contains(PoiskText));
            }
            if (sortsos)
            {
                quary = quary.OrderBy(x => x.FullName);
            }
            else
            {
                quary = quary.OrderByDescending(x => x.FullName);
            }
            var list = quary.ToList();
            Users.Clear();
            foreach (var user in list)
            {
                Users.Add(user);
            }
        }

        partial void OnPoiskTextChanged(string value) => Load();

        [RelayCommand]
        public void ClearFilter()
        {
            Sortsos = true;
            PoiskText = string.Empty;
            Load();
        }
        [RelayCommand]
        public void Sort()
        {
            Sortsos = !Sortsos;
            Load();
        }

        [RelayCommand]
        private void NavigationAddUser()
        {
            MainWindowViewModel.Instance!.PageSwither = new AddUserViewModel(_context, CurrentUser);
        }

        public MainViewModel(GusenkovContext context, User currentUser)
        {
            _context = context;
            CurrentUser = currentUser;
            Load();
        }
        

    }
}
