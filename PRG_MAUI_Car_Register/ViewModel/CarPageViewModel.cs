using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class CarPageViewModel
    {
        Page currentPage = Shell.Current.CurrentPage;

        private static CarPageViewModel _instance;
        public static CarPageViewModel Instance => _instance ??= new CarPageViewModel();
        public ObservableCollection<Vehicle> sortedVehicleList { get; set; }

        public CarPageViewModel()
        {
            sortedVehicleList = new ObservableCollection<Vehicle>(MainPageViewModel.Instance.vehicleList.Where(v => v is Car));   
        }

    }
}
