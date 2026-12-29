using ProjectOne.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ProjectOne.ViewModel
{
    public class MainPageViewModel
    {
        public ICommand NavigateToFindCityCommand { get; }
        public MainPageViewModel() 
        {
            NavigateToFindCityCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(FindCity));
            }); 
        }
    }
}
