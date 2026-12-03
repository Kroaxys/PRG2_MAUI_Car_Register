using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class CarPageViewModel
    {
        Page currentPage = Shell.Current.CurrentPage;

        private static CarPageViewModel _instance;
        public static CarPageViewModel Instance => _instance ??= new CarPageViewModel();

        public CarPageViewModel()
        {
            Debug.WriteLine("Testing my balls right now");
        }

    }
}
