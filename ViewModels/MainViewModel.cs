using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;
using ToDoList.Models;

namespace ToDoList.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _newTaskTitle = string.Empty;
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                _newTaskTitle = value;
                OnPropertyChanged();
                AddCommand.ChangeCanExecute();
            }
        }

        public ObservableCollection<ToDoItem> Tasks { get; } = new();

        public Command AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleCompleteCommand { get; }
        public ICommand EditCommand { get; }

        public MainViewModel()
        {
            AddCommand = new Command(AddTask, () => !string.IsNullOrWhiteSpace(NewTaskTitle));
            DeleteCommand = new Command<ToDoItem>(DeleteTask);
            ToggleCompleteCommand = new Command<ToDoItem>(ToggleComplete);
            EditCommand = new Command<ToDoItem>(EditTask);
        }

        private async void EditTask(ToDoItem item)
        {
            if(item == null) return;

            string editres = await App.Current.MainPage.DisplayPromptAsync("Отредачить задачу", "Новое название: ", initialValue: item.Title);

            if (!string.IsNullOrWhiteSpace(editres)) item.Title = editres;
        }
        private void AddTask()
        {
            Tasks.Add(new ToDoItem { Title = NewTaskTitle });
            NewTaskTitle = string.Empty;
        }

        private void DeleteTask(ToDoItem item)
        {
            if (item != null)
            {
                Tasks.Remove(item);
            }
        }

        private void ToggleComplete(ToDoItem item)
        {
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
