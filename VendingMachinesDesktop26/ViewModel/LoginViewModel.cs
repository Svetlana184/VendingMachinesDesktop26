using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using VendingMachinesDesktop26.Services;
using VendingMachinesDesktop26.View;

namespace VendingMachinesDesktop26.ViewModel
{
    public partial class LoginViewModel: ObservableObject
    {
        private LoginService loginService;

        [ObservableProperty]
        private string login;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private LoginWindow loginWindow;
        public LoginViewModel(LoginWindow _loginWindow)
        {
            loginWindow = _loginWindow;
            loginService = new LoginService();
        }

        [RelayCommand]
        public async Task Auth()
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            loginWindow.Close();
        }
    }
}
