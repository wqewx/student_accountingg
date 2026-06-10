using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace yp
{
    public partial class EditDiscWindow : Window
    {
        //редактируемая дисциплина
        public Discipline EditDisc { get; private set; }

        public EditDiscWindow(Discipline discipline)
        {
            InitializeComponent();

            //получаем дисциплину
            EditDisc = discipline;

            //заполняем поля текущими данными
            Name.Text = EditDisc.Name;
            Hours.Text = EditDisc.Hours.ToString();
            Semestr.Text = EditDisc.Semestr.ToString();
            Prep.Text = EditDisc.Prep;
        }

        //метод подсветки поля при ошибке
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

        //метод сохранения изменений
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            //проверка названия дисциплины (не только буквы, цифры, точки, запятые и пробелы)
            if (!Regex.IsMatch(Name.Text, @"^[А-Яа-яЁёA-Za-z0-9\s.,]+$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Name, true);
                MessageBox.Show("Название дисциплины может содержать только буквы, цифры, пробелы, точки и запятые", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Name, false);

            //валидация количества часов
            if (!int.TryParse(Hours.Text, out int hours))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Hours, true);
                MessageBox.Show("Количество часов должно быть целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //валидация положительного значения часов
            if (hours <= 0)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Hours, true);
                MessageBox.Show("Количество часов должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Hours, false);

            //валидация семестра
            if (!int.TryParse(Semestr.Text, out int semestr))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Semestr, true);
                MessageBox.Show("Семестр должен быть целым числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //если цифра вне диапазона
            if (semestr < 1 || semestr > 8)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Semestr, true);
                MessageBox.Show("Семестр должен быть от 1-8", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Semestr, false);

            //валидация ФИО преподавателя (пустое поле)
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

            //сохраняем изменения в объект дисциплины
            EditDisc.Name = Name.Text;
            EditDisc.Hours = hours;
            EditDisc.Semestr = semestr;
            EditDisc.Prep = Prep.Text;

            //закрываем окно с успешным результатом
            DialogResult = true;
            Close();
        }

        //метод отмены редактирования
        private void No_Click(object sender, RoutedEventArgs e)
        {
            //выводим сообщение о подтверждении
            MessageBoxResult result = MessageBox.Show("Отменить редактирование?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //если да - закрываем окно
            if (result == MessageBoxResult.Yes)
            {
                Close();
            }
        }
    }
}