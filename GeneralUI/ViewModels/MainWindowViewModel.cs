using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;

namespace GeneralUI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        internal readonly IRegionManager regionManager;


        private string _title = "Prism Application";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        public MainWindowViewModel(IContainerProvider _containerProvider)
        {
            regionManager = _containerProvider.Resolve<IRegionManager>();
        }
    }
}
