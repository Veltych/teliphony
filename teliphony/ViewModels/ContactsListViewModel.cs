using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using teliphony.Models;
using teliphony.Services;

namespace teliphony.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        // Коллекция контактов
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigation;

        public ObservableCollection<Contact> Contacts { get; }
        private string _name = string.Empty;
        private string _phone = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }
        // Команды
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ContactsListViewModel(IDialogService dialogService, INavigationService navigation)
        {
            Contacts = new ObservableCollection<Contact>();
            AddCommand = new RelayCommand(AddContact, () => CanAddContact());
            DeleteCommand = new RelayCommand(DeleteContact, () => CanDeleteContact());
            EditCommand = new RelayCommand(EditContact, () => CanEditContact());
            _dialogService = dialogService;
            _navigation = navigation;
        }
        private void AddContact()
        {
            // Проверка на дубликат по номеру телефона
            if (Contacts.Any(c => c.Phone == _phone))
            {
                _dialogService.ShowWarning(
                "Контакт с таким номером уже существует!");
                return;
            }
            //Contact newContact = new Contact
            //{
            //    Name = Name,
            //    Phone = Phone,
            //};
            //Contacts.Add(newContact);
            Contacts.Add(new Contact(Name, Phone));
            _dialogService.ShowInfo($"{Name}, {Phone}");
            if (Contact.Validate(Name, Phone))
            {
                Contacts.Add(new Contact(Name, Phone));
                _dialogService.ShowInfo("Contact added");

                Name = string.Empty;
                Phone = string.Empty;
            }
            //Name = string.Empty;
            //Phone = string.Empty;
        }
        private bool CanAddContact()
        {
            if (Name != null) { return true; }
            if (Phone != null) { return true; }
            return false; // временная заглушка
        }
        private void DeleteContact()
        {
            if (_dialogService.ShowConfirmation("Вы уверены, что хотите удалить?", "Удаление"))
            {
                if (SelectedContact != null)
                {
                    _dialogService.ShowWarning("tochno???");
                    Contacts.Remove(SelectedContact);
                }
            }
            _dialogService.ShowInfo($"{Name}, {Phone} ты удален!!! idi nahyi!!");
        }
        private bool CanDeleteContact()
        {
            if (SelectedContact != null) { return true; }
            return false; // временная заглушка
        }

        private void EditContact()
        {
            if (SelectedContact != null)
            {
                _navigation.NavigateTo<ContactEditViewModel>(SelectedContact);
            }
        }

        private bool CanEditContact()
        {
            return SelectedContact != null;
        }
    }
}
