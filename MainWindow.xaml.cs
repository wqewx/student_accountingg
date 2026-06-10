using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace yp
{
    public partial class MainWindow : Window
    {
        //коллекция студентов
        public ObservableCollection <Student> Students { get; set; } = new ObservableCollection <Student> ();
        //счётчик айди
        private int id = 1;

        //коллекция дисциплин
        public ObservableCollection<Discipline> Disciplines { get; set; } = new ObservableCollection<Discipline>();
        //счётчик айди
        private int d_id = 1;
        public MainWindow()
        {
            InitializeComponent();
            //привязка коллекций к таблицам
            Students_dg.ItemsSource = Students;
            Disc_dg.ItemsSource = Disciplines;
        }

        //кнопка добавления
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            //создаём экземпляр окна
            AddWindow addWindow = new AddWindow();

            //открываем окно в режиме диалога и ждём результат
            if (addWindow.ShowDialog() == true)
            {
                //присваиваем айди и добавляем в коллекцию
                addWindow.CreatedStuden.id = id++;
                Students.Add(addWindow.CreatedStuden);
            }
        }

        //кнопка редактирования
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            //если студент выбран
            if (Students_dg.SelectedItem is Student selected)
            {
                //создаём экземпляр окна
                EditWindow editWindow = new EditWindow(selected);

                //открываем окно
                if (editWindow.ShowDialog() == true)
                {
                    //обновляем таблицу
                    Students_dg.Items.Refresh();
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите студента для редкатирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //кнопка удаления
        private void Del_Click(object sender, RoutedEventArgs e)
        {
            //если студент выбран
            if (Students_dg.SelectedItem is Student selected)
            {
                //выводим сообщение о подтверждении
                var result = MessageBox.Show($"Удалить студента {selected.FIO}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                //если удаление подтверждено удаляем студента
                if(result == MessageBoxResult.Yes)
                {
                    Students.Remove(selected);
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите студента для удаленя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //кнопка обновления
        private void Ref_Click(object sender, RoutedEventArgs e)
        {
            //обновляем таблицу студентов
            Students_dg.Items.Refresh();
        }

        //кнопка добавления
        private void AddD_click(object sender, RoutedEventArgs e)
        {
            //создаём окно
            AddDiscWindow addDiscWindow = new AddDiscWindow();

            //открываем окно и ждём результат
            if (addDiscWindow.ShowDialog() == true)
            {
                //присваиваем айди и добавляем дисциплину в коллекцию
                addDiscWindow.CreatedDisc.d_id = d_id++;
                Disciplines.Add(addDiscWindow.CreatedDisc);
            }
        }

        //кнопка редактирования
        private void EditD_Click(object sender, RoutedEventArgs e)
        {
            //если дисциплина выбрана
            if (Disc_dg.SelectedItem is Discipline selected)
            {
                //создаём окно
                EditDiscWindow editDiscWindow = new EditDiscWindow(selected);

                //открываем окно и ждём результат
                if (editDiscWindow.ShowDialog() == true)
                {
                    //обновляем таблицу дисциплин
                    Disc_dg.Items.Refresh();
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите дисциплину для редкатирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //кнопка удаления
        private void DelD_Click(object sender, RoutedEventArgs e)
        {
            //если дисциплина выбрана
            if (Disc_dg.SelectedItem is Discipline selected)
            {
                //выводим сообщение о подтверждении действия
                var result = MessageBox.Show($"Удалить дисциплину {selected.Name}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);

                //если подтвердили - удаляем дисциплину
                if (result == MessageBoxResult.Yes)
                {
                    Disciplines.Remove(selected);
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите дисциплину для удаленя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //кнопка обнавления - обновляем таблицу
        private void RefD_click(object sender, RoutedEventArgs e)
        {
            Disc_dg.Items.Refresh();
        }

        //двойной клик по таблице — открытие окна редактирования
        private void Red_Open(object sender, MouseButtonEventArgs e)
        {
            //если студент выбран
            if (Students_dg.SelectedItem is Student selected)
            {
                //создаём окно и передаём студента
                EditWindow editWindow = new EditWindow(selected);

                //открываем окно и ждём результат
                if (editWindow.ShowDialog() == true)
                {
                    //обновляем таблицу
                    Students_dg.Items.Refresh();
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите студента для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //двойной клик по таблице — открытие окна редактирования
        private void RedD_Open(object sender, MouseButtonEventArgs e)
        {
            //если дисциплина выбрана
            if (Disc_dg.SelectedItem is Discipline selected)
            {
                //создаём окно и передаём дисциплину
                EditDiscWindow editDiscWindow = new EditDiscWindow(selected);

                //открываем окно и ждём результат
                if (editDiscWindow.ShowDialog() == true)
                {
                    //обновляем таблицу
                    Disc_dg.Items.Refresh();
                }
            }
            //иначе выводим сообщение об ошибке
            else
            {
                MessageBox.Show("Выберите дисциплину для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //обработка закрытия окна
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //выводим сообщение о подтверждении действия
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            //если нет - останавиваем закрытие
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}