using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using teliphony.ViewModels;

namespace teliphony.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public string Name
        {
            //get => _name;
            get { return _name; }
            //set
            //{
            //    if (_name != value)
            //    {
            //        _name = value;
            //        OnPropertyChanged();
            //    }
            //}
            set => Set(ref _name, value);
        }
        public string Phone
        {
            //get => _phone;
            //set
            //{
            //    if (_phone != value)
            //    {
            //        _phone = value;
            //        OnPropertyChanged();
            //    }
            //}
            get { return _phone; } 
            set => Set(ref _phone, value);
        }
        public Contact(string name, string phone)
        {
            if (!Validate(name, phone))
            {
                //throw new ArgumentException("Incorrect contact data");
            }

            _name = name;
            _phone = phone;
        }
        public static bool Validate(string name, string phone)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (string.IsNullOrEmpty(phone))
            {
                return false;
            }

            if (phone.Length == 12 && phone.StartsWith("+7"))
            {
                for (int i = 2; i < phone.Length; i++)
                {
                    if (!char.IsDigit(phone[i]))
                        return false;
                }
                return true;
            }

            if (phone.Length == 10)
            {
                foreach (char c in phone)
                {
                    if (!char.IsDigit(c))
                        return false;
                }
                return true;
            }
            return false;
        }
    }
}
