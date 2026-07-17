using GeneralMotionControlProject.Vision.ViewModels.Barcodes;
using Prism.Ioc;
using Prism.Services.Dialogs;
using System;

namespace GeneralMotionControlProject.Vision.ViewModels
{
    public class FindBarcodeDialogViewModel : FindBarcodeViewModel, IDialogAware
    {
        public string Title { get; set; }

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            
        }
        public FindBarcodeDialogViewModel(IContainerProvider _containerProvider) : base(_containerProvider)
        {
            Title = "扫码";
        }
    }
}
