using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace AssistService.Wpf_Service
{
    public class DialogViewModel : BindableBase,IDialogAware
    {
        public readonly IContainerProvider containerProvider;
        public readonly IEventAggregator aggregator;
        public readonly IDialogService dialogService;

        public string Title { get; set; }

        public DialogCloseListener RequestClose { get; }

        public DialogViewModel(IContainerProvider _containerProvider)
        {
            containerProvider = _containerProvider;
            aggregator = containerProvider.Resolve<IEventAggregator>();
            dialogService = containerProvider.Resolve<IDialogService>();

            RequestClose = new DialogCloseListener();
        }

        public virtual bool CanCloseDialog()
        {
            return true;
        }

        public virtual void OnDialogClosed()
        {
        }

        public virtual void OnDialogOpened(IDialogParameters parameters)
        {
        }

        protected void OnRequestClose(DialogResult dr)
        {
            RequestClose.Invoke(dr);
        }
    }
}
