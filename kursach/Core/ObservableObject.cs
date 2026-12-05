using System.ComponentModel; 

namespace kursach.Core
{
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null) 
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName)); // передаем объект (this) и имя изменившегося свойства (propertyName)
            }
        }
    }
}