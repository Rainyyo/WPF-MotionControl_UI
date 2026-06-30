using System;
using System.Collections.Generic;
using System.Text;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;

namespace AssistService.Wpf_Service
{
    public class NavigationViewModel : BindableBase, INavigationAware
    {
        public readonly IContainerProvider containerProvider;
        public readonly IDialogService dialogService;
        public readonly IEventAggregator aggregator;
        public readonly IDialogHostService dialogHostService;

        public NavigationViewModel(IContainerProvider _containerProvider)
        {
            containerProvider = _containerProvider;
            aggregator = containerProvider.Resolve<IEventAggregator>();
            dialogService = containerProvider.Resolve<IDialogService>();
            dialogHostService = containerProvider.Resolve<IDialogHostService>();
        }
        public virtual bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public virtual void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public virtual void OnNavigatedTo(NavigationContext navigationContext)
        {
            //进入
        }
    }
}
