using System;
using System.Collections.Generic;
using System.Text;
using Prism.Services.Dialogs;

namespace AssistService.Wpf_Service
{
    public interface IDialogHostService : IDialogService
    {
        public ButtonResult ShowDialog(string name, IDialogParameters parameters);
    }
}
