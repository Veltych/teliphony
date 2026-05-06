using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;
using teliphony.Models;
//using teliphony.Models.Contacts;
using teliphony.Services;

namespace teliphony.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;
        private readonly IDialogService _dialogService;
        private Contact _contact = null!;

        private string _editName = string.Empty;
        private string _editPhone = string.Empty;
        public string EditName
        {
            get => _editName;
            //set { _contact.Name = value; OnPropertyChanged(); }
            set => Set(ref _editName, value);
        }
        public string EditPhone
        {
            get => _contact.Phone;
            //set { _contact.Phone = value; OnPropertyChanged(); }
            set => Set(ref _editPhone, value);
        }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ContactEditViewModel(INavigationService navigation, IDialogService dialogService)
        {
            _navigation = navigation;
            _dialogService = dialogService;
            //SaveCommand = new RelayCommand(
            //() => _navigation.NavigateTo<ContactsListViewModel>());
            //CancelCommand = new RelayCommand(
            //() => _navigation.NavigateTo<ContactsListViewModel>());
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }
        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c) 
            {
                _contact = c;
                c.Name = EditName;
                c.Phone = EditPhone;
            }
        }

        private void Save()
        {
            _contact.Name = EditName;
            _contact.Phone = EditPhone;

            _dialogService.ShowInfo("Contact обновлен");
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        private bool CanSave()
        {
            return Contact.Validate(EditName, EditPhone);
        }

        private void Cancel()
        {
            _navigation.NavigateTo<ContactsListViewModel>();
        }
    }
}
