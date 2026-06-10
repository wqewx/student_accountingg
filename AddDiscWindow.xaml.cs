using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace yp
{
    public partial class AddDiscWindow : Window
    {
        //созданная дисциплина
        public Discipline CreatedDisc { get; private set; }

        public AddDiscWindow()
        {
            InitializeComponent();
        }

        //подсветка ошибочного поля
        private void SetError(Control control, bool error)
        {
            //если ошибка - красная рамка
            if (error)
            {
                control.BorderBrush = Brushes.Red;
                control.BorderThickness = new Thickness(2);
            }
            //если ошибки нет убираем рамку
            else
            {
                control.ClearValue(Border.BorderBrushProperty);
                control.ClearValue(Border.BorderThicknessProperty);
            }
        }

        //метод сохранения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            //проверка названия дисциплины (если не только цифры, буквы, точки, запятые и пробелы)
            if (!Regex.IsMatch(Title.Text, @"^[А-Яа-яЁёA-Za-z0-9\s.,]+$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Title, true);
                MessageBox.Show("Название дисциплины может содержать только буквы, цифры, пробелы, точки и запятые", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Title, false);

            //проверка количества часов
            if (!int.TryParse(Hours.Text, out int hours))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Hours, true);
                MessageBox.Show("Количество часов должно быть целым числом", "Ошибка",  MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //если меньше 0 или 0
            if (hours <= 0)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Hours, true);
                MessageBox.Show("Количество часов должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Hours, false);

            //проверка семестра
            if (!int.TryParse(Semestr.Text, out int semestr))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Semestr, true);
                MessageBox.Show("Семестр должен быть целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //если вне диапозона
            if (semestr < 1 || semestr > 8)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Semestr, true);
                MessageBox.Show("Семестр должен быть от 1 до 8", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Semestr, false);

            //проверка преподавателя (пустое поле)
            if (string.IsNullOrWhiteSpace(Prep.Text))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Prep, true);
                MessageBox.Show("Введите ФИО преподавателя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //если не только буквы и пробелы
            if (!Regex.IsMatch(Prep.Text, @"^[А-Яа-яЁёA-Za-z\s]+$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Prep, true);
                MessageBox.Show("ФИО преподавателя должно содержать только буквы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Prep, false);

            //создание дисциплины
            CreatedDisc = new Discipline
            {
                //заполняем поля
                Name = Title.Text,
                Hours = hours,
                Semestr = semestr,
                Prep = Prep.Text
            };
            //закрываем с успехом
            DialogResult = true;
            Close();
        }

        //метод отмены
        private void No_Click(object sender, RoutedEventArgs e)
        {
            //выводим сообщение о подтверждении
            MessageBoxResult result = MessageBox.Show("Отменить добавление?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //если да - закрываем окно
            if (result == MessageBoxResult.Yes)
            {
                Close();
            }
        }
    }
}