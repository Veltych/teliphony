using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using teliphony.Services;

namespace teliphony.ViewModels
{
    public class MainWindowViewModel
    {
        private readonly INavigationService _navigation;

        public INavigationService NavigationService => _navigation;

        public MainWindowViewModel(INavigationService navigation)
        {
            _navigation = navigation;
            ShowContactsCommand = new RelayCommand(() => _navigation.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(() => _navigation.NavigateTo<AboutViewModel>());
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }
    }
}
