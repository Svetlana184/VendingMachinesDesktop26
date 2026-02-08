using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using VendingMachinesDesktop26.Model;
using VendingMachinesDesktop26.Services;

namespace VendingMachinesDesktop26.ViewModel
{
    public partial class HomeViewModel: BindableBase
    {

        private ObservableCollection<News> newsList;
        public ObservableCollection<News> NewsList
        {
            get { return newsList; }
            set { SetProperty(ref newsList, value); }
        }

        private NewsService _service;
        public HomeViewModel()
        {
            _service = new NewsService();
            List<News>  news = loadMachines();
            newsList = new ObservableCollection<News>(news);
        }

        private List<News> loadMachines()
        {
            Task<List<News>> task = Task.Run(() => _service.GetNews());
            return task.Result;
        }
    }
}
