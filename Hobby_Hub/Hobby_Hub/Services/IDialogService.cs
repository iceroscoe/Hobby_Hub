using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hobby_Hub.Services
{
    public interface IDialogService
    {
        Task DisplayAlert(string title, string message, string cancel);
    }
}
