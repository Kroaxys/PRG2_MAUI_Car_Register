using PRG_MAUI_Car_Register.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class MCPageViewModel
    {
        private static MCPageViewModel _instance;
        public static MCPageViewModel Instance => _instance ??= new MCPageViewModel();
        public ObservableCollection<Vehicle> sortedVehicleList { get; set; }

        public MCPageViewModel()
        {
            sortedVehicleList = new ObservableCollection<Vehicle>(MainPageViewModel.Instance.vehicleList.Where(v => v is MC));
        }

    }
}
