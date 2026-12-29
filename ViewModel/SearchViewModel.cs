using System.Windows.Input;

namespace ProjectOne.ViewModel
{
    public class SearchViewModel
    {
        public WeatherViewModel VM { get; set; }

        public ICommand SearchCommand { get; set; }

        /// <summary>
        /// Checks if the query is not null or whitespace before executing the MakeQuery method from WeatherVM.
        /// </summary>
        /// <param name="vm"></param>
        public SearchViewModel(WeatherViewModel vm) 
        {
            VM = vm;
            SearchCommand = new Command<string>(
                execute: (query) => VM.MakeQuery(), /// Defines what happens when the search command is executed
                canExecute: (query) => !string.IsNullOrWhiteSpace(query) /// The button is enabled only if the query is not null or whitespace

            );
            VM.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(VM.Query))
                {
                    ((Command)SearchCommand).ChangeCanExecute();
                }
            };
        }


        /* 
         * Tässä vanha koodi, josta refaktoroituu yllä oleva versio. Uusi versio ei tarvitse ICommand-rajapinnan erillistä toteutusta.
        public bool CanExecute(object parameter)
        {
            string query = parameter as string;
            if (string.IsNullOrWhiteSpace(query))
            {
                return false;
            }
            return true;
        }

        //The MakeQuery method from WeatherVM is called
        //MakeQuery uses GetCities method from AccuWeatherHelper,
        //which fetches relevant city objects to a List<City>.
        public void Execute(object parameter)
        {
            VM.MakeQuery();
        }*/
    }
}
