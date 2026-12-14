using PRG_MAUI_Car_Register.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class TruckPageViewModel
    {
        private static TruckPageViewModel _instance;
        public static TruckPageViewModel Instance => _instance ??= new TruckPageViewModel();
        public ObservableCollection<Vehicle> sortedVehicleList { get; set; }

        public TruckPageViewModel()
        {
            sortedVehicleList = new ObservableCollection<Vehicle>(MainPageViewModel.Instance.vehicleList.Where(v => v is Truck));
        }
    }
}
