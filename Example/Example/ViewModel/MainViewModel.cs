using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;


namespace Example.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private string text;
        public ObservableCollection<string> items;

        public MainViewModel()
        {
            text = string.Empty;
            items = new ObservableCollection<string>();
            AddText = new Command(
            execute: () =>
            {
                items.Add(Text);
                OnPropertyChanged(null);
                Text = string.Empty;
                RefreshCanExecutes();
            },
            canExecute: () =>
            {
                return true;
            });
            DeleteText = new Command<string>(
                execute: item =>
                {
                    items.Add(Text);
                    OnPropertyChanged(null);
                    Text = string.Empty;
                    RefreshCanExecutes();
                },
            canExecute: item =>
            {
                return true;
            });
        }
        public string Text
        {
            get => text;
            set
            {
                text = value;
                OnPropertyChanged(Text);
            }
        }

        public ObservableCollection<string> Items
        {
            get => items;
            set
            {
                items = value;
                OnPropertyChanged(null);
            }
        }

        public ICommand AddText { private set; get; }
        public ICommand DeleteText { private set; get; }

        public void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        void RefreshCanExecutes()
        {
            (AddText as Command).ChangeCanExecute();
            (DeleteText as Command).ChangeCanExecute();
        }
    }
}
