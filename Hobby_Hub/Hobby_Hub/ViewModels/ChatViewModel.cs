using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Hobby_Hub.ViewModels
{
    public class ChatViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Chat> Chats { get; set; }
        private bool isChatListEmpty;

        public bool IsChatListEmpty
        {
            get { return isChatListEmpty; }
            set
            {
                isChatListEmpty = value;
                OnPropertyChanged();
            }
        }

        public ChatViewModel()
        {
            Chats = new ObservableCollection<Chat>
            {
                new Chat
                {
                    UserName = "Алексей Иванов",
                    LastMessage = "Привет, как дела?",
                    LastMessageTime = "10:30",
                    ProfilePicture = "https://avatars.mds.yandex.net/get-shedevrum/12365046/42de43b0cd0e11ee98f36a675b13996c/orig"
                }
            };

            IsChatListEmpty = Chats.Count == 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Chat
    {
        public string UserName { get; set; }
        public string LastMessage { get; set; }
        public string LastMessageTime { get; set; }
        public string ProfilePicture { get; set; }
    }
}
