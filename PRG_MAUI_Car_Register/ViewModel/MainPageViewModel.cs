using PRG_MAUI_Car_Register.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace PRG_MAUI_Car_Register.ViewModel
{
    internal class MainPageViewModel : INotifyPropertyChanged
    {
        private static MainPageViewModel _instance;
        public static MainPageViewModel Instance => _instance ??= new MainPageViewModel();
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Vehicle> vehicleList { get; }

        

        private string pickerTypeItem = "Bil";
        public string PickerTypeItem
        {
            get
            {
                return pickerTypeItem;
            }
            set
            {
                if (pickerTypeItem != value)
                {
                    pickerTypeItem = value;
                    OnPropertyChanged(nameof(PickerTypeItem));
                    OnPickerChanged();  
                }
            }
        }
        private ObservableCollection<Vehicle> collectionViewVehiclesItemsSource;
        public ObservableCollection<Vehicle> CollectionViewVehiclesItemsSource
        {
            get
            {
                return collectionViewVehiclesItemsSource;
            }
            set
            {
                collectionViewVehiclesItemsSource = value;
                OnPropertyChanged(nameof(CollectionViewVehiclesItemsSource));
            }
        }
        public bool entryDoorsIsVisible { get; set; } = true;
        public bool entryCategoryIsVisible { get; set; } = false;
        public bool entryLoadCapacityIsVisible { get; set; } = false;
        public string entryManufacturerText { get; set; }
        public string entryYearText { get; set; }
        public string entryRegistrationNumberText { get; set; }
        public string entryModelText { get; set; }
        public string entryDoorsText { get; set; }
        public string entryCategoryText { get; set; }
        public string entryLoadCapacityText { get; set; }
        public bool radioCarIsChecked { get; set; }
        public bool radioMCIsChecked { get; set; }
        public bool radioTruckIsChecked { get; set; }
        public string entrySearchRegistrationNumberText { get; set; }
        public string labelSearchResultText { get; set; } = "Sökresultat visas här...";
        public ICommand? RegisterBtnCommand { get; set; }
        private string selectedRadioVehicles = "Alla";
        public string SelectedRadioVehicles
        {
            get
            {
                return selectedRadioVehicles;
            }
            set 
            {
                if (selectedRadioVehicles != value) 
                {
                    selectedRadioVehicles = value;
                    OnPropertyChanged(nameof(SelectedRadioVehicles));
                    OnRadioCheckedChanged();
                }
            }
        }
        public ICommand? SearchBtnCommand { get; set; }


        public MainPageViewModel()
        {
            vehicleList = new ObservableCollection<Vehicle>();
            collectionViewVehiclesItemsSource = vehicleList;
            RegisterBtnCommand = new Command(() => OnRegisterClicked());
            SearchBtnCommand = new Command(() => OnSearchClicked());


            vehicleList.Add(new Car("Bil", "ABC123", "Volvo", "V60", "2020", 5));
            vehicleList.Add(new Car("Bil", "KLM456", "BMW", "320I", "2019", 4));
            vehicleList.Add(new Car("Bil", "XYZ789", "AUDI", "A4", "2021", 5));
            vehicleList.Add(new Car("Bil", "DEF234", "VOLKSWAGEN", "GOLF", "2018", 5));
            vehicleList.Add(new Car("Bil", "GHT567", "TOYOTA", "COROLLA", "2022", 5));

            vehicleList.Add(new MC("MC", "JKL891", "YAMAHA", "MT07", "2020", "A"));
            vehicleList.Add(new MC("MC", "MNP345", "HONDA", "CB650R", "2021", "A"));
            vehicleList.Add(new MC("MC", "RST678", "KAWASAKI", "Z900", "2023", "A"));

            vehicleList.Add(new Truck("Lastbil", "UVW912", "SCANIA", "R500", "2022", 25.5));
            vehicleList.Add(new Truck("Lastbil", "BCD567", "VOLVO", "FH16", "2021", 30.0));

        }

        private void OnPickerChanged()
        {
            try
            {
                string vehicle = pickerTypeItem.ToString();
                entryDoorsIsVisible = false;
                entryCategoryIsVisible = false;
                entryLoadCapacityIsVisible = false;

                switch (vehicle)
                {
                    case "Bil": { entryDoorsIsVisible = true; break; }
                    case "MC": { entryCategoryIsVisible = true; break; }
                    case "Lastbil": { entryLoadCapacityIsVisible = true; break; }
                }
            }
            catch { throw new ArgumentException("Invalid Picker."); }
            OnPropertyChanged(nameof(entryDoorsIsVisible));
            OnPropertyChanged(nameof(entryCategoryIsVisible));
            OnPropertyChanged(nameof(entryLoadCapacityIsVisible));
        }

        private async Task OnRegisterClicked()
        {
            try
            {
                //Vehicle vehicle = new Vehicle(/*(Vehicle.Type)*/pickerType.SelectedIndex.ToString());

                //vehicle.RegistrationNumber = entryRegistrationNumber.Text;
                //vehicle.Manufacturer = entryManufacturer.Text;
                //vehicle.Model = entryModel.Text; 
                //vehicle.Year = entryYear.Text;

                string manufacturer = entryManufacturerText;
                string year = entryYearText;
                string registrationNumber = entryRegistrationNumberText;
                string model = entryModelText;

                Vehicle vehicle;
                string vehicleType = pickerTypeItem.ToString();

                switch (vehicleType)
                {
                    case "Bil":
                        {
                            if (!int.TryParse(entryDoorsText, out int doors)) { throw new ArgumentException("Ogiltlig symboler för dörrar"); }
                            vehicle = new Car(vehicleType, registrationNumber, manufacturer, model, year, doors);
                            break;
                        }
                    case "MC":
                        {
                            string category = entryCategoryText;
                            vehicle = new MC(vehicleType, registrationNumber, manufacturer, model, year, category);
                            break;
                        }
                    case "Lastbil":
                        {
                            if (!double.TryParse(entryLoadCapacityText, out double loadCapacity)) { throw new ArgumentException("Ogiltlig Lastkapasitet"); }
                            vehicle = new Truck(vehicleType, registrationNumber, manufacturer, model, year, loadCapacity);
                            break;
                        }
                    default: { throw new ArgumentException("Ogiltlig fordonstyp"); }
                }



                vehicleList.Add(vehicle);

                //Vehicle vehicle;

                ClearTextFields();
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.ToString());
                }
        }

        private void OnRadioCheckedChanged()
        {
            // Skapa en temporär filtrerad lista baserat på vilken radioknapp som är vald
            IEnumerable<Vehicle> filteredList;

            switch (selectedRadioVehicles)
            {
                case "Bil":
                    {
                        filteredList = vehicleList.Where(v => v is Car);
                        break;
                    }
                case "MC":
                    {
                        filteredList = vehicleList.Where(v => v is MC);
                        break;
                    }
                case "Lastbil":
                    {
                        filteredList = vehicleList.Where(v => v is Truck); 
                        break;
                    }
                case "Alla":
                    {
                        filteredList = vehicleList;
                        break;
                    }
                default: { throw new ArgumentException("Ogiltlig fordonstyp"); }
            }

            //if (radioCarIsChecked)
            //{
            //    filteredList = vehicleList.Where(v => v is Car).ToList();
            //}
            //else if (radioMCIsChecked)
            //{
            //    filteredList = vehicleList.Where(v => v is MC).ToList();
            //}
            //else if (radioTruckIsChecked)
            //{
            //    filteredList = vehicleList.Where(v => v is Truck).ToList();
            //}
            //else
            //{
            //    // Om "Alla" är vald, visa hela listan
            //    filteredList = vehicleList;
            //}

            CollectionViewVehiclesItemsSource = new ObservableCollection<Vehicle>(filteredList);
        }

        private void OnSearchClicked()
        {
            string searchTerm = entrySearchRegistrationNumberText?.ToLower();

            if (string.IsNullOrEmpty(searchTerm))
            {
                entrySearchRegistrationNumberText = "Ange ett registreringsnummer för att söka.";
                OnPropertyChanged(nameof (entrySearchRegistrationNumberText));
                return;
            }

            var foundVehicle = vehicleList.FirstOrDefault(v => v.RegistrationNumber?.ToLower() == searchTerm);

            if (foundVehicle != null)
            {
                labelSearchResultText = $"Fordon hittat:\n" + foundVehicle.GetDescription();
                OnPropertyChanged(nameof(labelSearchResultText));
            }
            else
            {
                labelSearchResultText = "Inget fordon hittades med det registreringsnumret.";
                OnPropertyChanged(nameof(labelSearchResultText));
            }
        }


        private void ClearTextFields()
        {
            entryRegistrationNumberText = string.Empty;
            entryManufacturerText = string.Empty;
            entryModelText = string.Empty;
            entryYearText = string.Empty;
            entryCategoryText = string.Empty;
            entryDoorsText = string.Empty;
            entryLoadCapacityText = string.Empty;

            OnPropertyChanged(nameof(entryRegistrationNumberText));
            OnPropertyChanged(nameof(entryManufacturerText));
            OnPropertyChanged(nameof(entryModelText));
            OnPropertyChanged(nameof(entryYearText));
            OnPropertyChanged(nameof(entryCategoryText));
            OnPropertyChanged(nameof(entryDoorsText));
            OnPropertyChanged(nameof(entryLoadCapacityText));
        }

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

