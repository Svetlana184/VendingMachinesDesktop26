using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendingMachinesDesktop26.Model;
using VendingMachinesDesktop26.Services;
using VendingMachinesDesktop26.View;

namespace VendingMachinesDesktop26.ViewModel
{
    public partial class AdminViewModel: BindableBase
    {
        private ObservableCollection<VendingMachine> machines;
        public ObservableCollection<VendingMachine> Machines
        {
            get => machines;
            set
            {
                SetProperty(ref machines, value);
            }
        }
        private MachineService _service;
        public AdminViewModel()
        {
            _service = new MachineService();
            List<VendingMachine> temp_machines = loadMachines();
            machines = new ObservableCollection<VendingMachine>(temp_machines);

        }

        private List<VendingMachine> loadMachines()
        {
            Task<List<VendingMachine>> task = Task.Run(() => _service.GetMachines());
            return task.Result;
        }

        [RelayCommand]
        public void CreateMachine()
        {
            var window = new MachineWindow();
            window.Show();
        }
    }
}
