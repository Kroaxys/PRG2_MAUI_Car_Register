using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class CarPage
    {
        Page currentPage = Shell.Current.CurrentPage;

        CarPage()
        {
            Debug.WriteLine("Currentpage object: ", currentPage);
            Debug.WriteLine("CurrentPage name: ", currentPage.GetType().Name);
        }

    }
}
