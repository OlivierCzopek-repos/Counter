using Microsoft.Maui.Controls;
using counterOC.ViewModels;


namespace counterOC
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainPageViewModel();
        }

        // Obsługa przycisku "Add Counter"
        private async void OnAddCounterClicked(object sender, EventArgs e)
        {
            var vm = BindingContext as MainPageViewModel;
            if (vm == null) return;

            // Formularz: nazwa licznika
            string name = await DisplayPromptAsync("New Counter", "Enter counter name:", "OK", "Cancel", "Counter name");
            if (name == null) return; // anulowano

            // Formularz: wartość początkowa
            string startValueStr = await DisplayPromptAsync("Starting Value", "Enter starting value (default 0):", "OK", "Cancel", "0");
            if (startValueStr == null) return; // anulowano

            int startValue = 0;
            int.TryParse(startValueStr, out startValue);

            // Jeśli nie podano nazwy, nadaj automatyczną
            if (string.IsNullOrWhiteSpace(name))
                name = $"Counter {vm.Counters.Count + 1}";

            // Kolory 

            string colorHex = await DisplayPromptAsync("Counter Color", "Enter color in HEX (for example #FF0000 for RED)", "OK", "Cancel", "#D3D3D3");
            if (colorHex == null) return;

            if (string.IsNullOrWhiteSpace(colorHex)) colorHex = "#D3D3D3";

            vm.AddCounter(name, startValue, colorHex);
        }
    }
}

