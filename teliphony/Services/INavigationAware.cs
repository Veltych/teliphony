using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace teliphony.Services
{
    public interface INavigationAware
    {
        void OnNavigatedTo(object? parameter);
    }
}
