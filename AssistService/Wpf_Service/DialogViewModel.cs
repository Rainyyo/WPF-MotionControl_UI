using System;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;

namespace AssistService.Wpf_Service
{
    public class DialogViewModel : BindableBase, IDialogAware
    {
        public readonly IContainerProvider containerProvider;
        public readonly IEventAggregator aggregator;

        public string Title { get; set; }

        public event Action<IDialogResult> RequestClose;

        public DialogViewModel(IContainerProvider _containerProvider)
        {
            containerProvider = _containerProvider;
            aggregator = containerProvider.Resolve<IEventAggregator>();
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
            RequestClose?.Invoke(dr);
        }
    }
}
