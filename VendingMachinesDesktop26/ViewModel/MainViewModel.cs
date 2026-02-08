using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using VendingMachinesDesktop26.View.Pages;

namespace VendingMachinesDesktop26.ViewModel
{
    public partial class MainViewModel:ObservableObject
    {
        private Window currentWindow;

        [ObservableProperty]
        private string selectedPageName;

        [ObservableProperty]
        private Page selectedPage;

        public MainViewModel(Window _currentWindow)
        {
            selectedPage = new HomePage();
            selectedPageName = "Главная";
            this.currentWindow = _currentWindow;
            OpenPage(selectedPage, "Главная", new HomeViewModel());
        }

        [RelayCommand]
        public void HomePage()
        {
            var page = new HomePage();
            OpenPage(page, "Главная", new HomeViewModel());
        }

        [RelayCommand]
        public void MonitorPage()
        {
            var page = new MonitorPage();
            OpenPage(page, "Монитор ТА", new MonitorViewModel());
        }

        [RelayCommand]
        public void AdminPage()
        {
            var page = new AdminPage();
            OpenPage(page, "Администрирование", new AdminViewModel());
        }

        public void OpenPage(Page page, string pageName, BindableBase viewModel)
        {
            SelectedPageName = pageName;
            SelectedPage = page;
            SelectedPage.DataContext = viewModel;

        }
    }
}
