using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Mvvm;

namespace WpfApp1.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {

        private string _message = "クリックして下さい。";
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public DelegateCommand ClickCommand { get; }

        public MainWindowViewModel()
        {
            ClickCommand = new DelegateCommand(DoClick);
        }

        private void DoClick()
        {
            Message = "クリックされました。";
        }
    }
}
