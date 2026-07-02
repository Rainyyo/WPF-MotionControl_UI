using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Events;
using Prism.Services.Dialogs;

namespace AssistService.Wpf_Service
{

    public static class Extensions
    {
        public static ButtonResult Password(this IDialogHostService dialogHost, string title, string psw = "")
        {
            DialogParameters dialogParameters = new DialogParameters();
            dialogParameters.Add("Title", title);
            dialogParameters.Add("Password", psw);
            return dialogHost.ShowDialog("PasswordDialog", dialogParameters);
        }

        public static void Password(this IDialogHostService dialogHost, string title, Action<IDialogResult> callback, string psw = "")
        {
            DialogParameters dialogParameters = new DialogParameters();
            dialogParameters.Add("Title", title);
            dialogParameters.Add("Password", psw);
            dialogHost.ShowDialog("PasswordDialog", dialogParameters, callback);
        }

        public static void ResgiterMessage(this IEventAggregator aggregator, Action<MessageModel> action, string filterName = "Main")
        {
            aggregator.GetEvent<MessageEvent>().Subscribe(action, ThreadOption.PublisherThread, keepSubscriberReferenceAlive: true, (MessageModel m) => m.Filter.Equals(filterName));
        }

        public static void ResgiterMessageUI(this IEventAggregator aggregator, Action<MessageModel> action, string filterName = "Main")
        {
            aggregator.GetEvent<MessageEvent>().Subscribe(action, ThreadOption.UIThread, keepSubscriberReferenceAlive: true, (MessageModel m) => m.Filter.Equals(filterName));
        }

        public static void SendMessage(this IEventAggregator aggregator, string message, string filterName = "Main")
        {
            aggregator.GetEvent<MessageEvent>().Publish(new MessageModel
            {
                Filter = filterName,
                Message = message
            });
        }
    }
    public class MessageModel
    {
        public string Filter { get; set; }

        public string Message { get; set; }
    }
    public class MessageEvent : PubSubEvent<MessageModel>
    {
    }
}
