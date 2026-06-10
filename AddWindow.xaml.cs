using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace yp
{
    public partial class AddWindow : Window
    {
        //созданный студент, который вернём в главное окно
        public Student CreatedStuden { get; private set; }

        public AddWindow()
        {
            InitializeComponent();
        }

        //подсветка ошибки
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
            //флаг наличия ошибок
            bool hasError = false;

            //валидация ФИО (если пустое поле или символы кроме букв и пробелов)
            if (string.IsNullOrWhiteSpace(FIO.Text) ||
                !Regex.IsMatch(FIO.Text, @"^[А-Яа-яЁёA-Za-z\s]+$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле и ствим флаг
                MessageBox.Show("ФИО: только буквы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(FIO, true);
                hasError = true;
            }
            //иначе обычная рамка
            else SetError(FIO, false);

            //валидация группы (если не выполняется шаблон ББББ-ЧЧ-ЧЧ)
            if (!Regex.IsMatch(Group.Text, @"^[А-ЯЁA-Z]{4}-\d{2}-\d{2}$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле и ставим флаг
                MessageBox.Show("Группа: формат ББББ-ЧЧ-ЧЧ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Group, true);
                hasError = true;
            }
            //иначе обычная рамка
            else SetError(Group, false);

            //валидация номера зачётки (если не 8 цифр)
            if (!Regex.IsMatch(Number.Text, @"^\d{8}$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле и ствим флаг
                MessageBox.Show("Зачётка: 8 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Number, true);
                hasError = true;
            }
            //иначе обычная рамка
            else SetError(Number, false);

            //убираем пробелы, точка по умолчанию
            string input = Avg.Text.Trim();
            input = input.Replace('.', ',');

            //валидация среднего балла
            if (!double.TryParse(input, out double avg))
            {
                //выводим сообщение об ошибке - подсвечиваем поле и ствим флаг
                MessageBox.Show("Средний балл должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Avg, true);
                hasError = true;
            }
            //если число вне дапазона
            else if (avg < 2.0 || avg > 5.0)
            {
                //выводим сообщение об ошибке - подсвечиваем поле и ствим флаг
                MessageBox.Show("Средний балл от 2.0 до 5.0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Avg, true);
                hasError = true;
            }
            //если после точки не одна цифра
            else if (!Regex.IsMatch(Avg.Text, @"^\d+(\.[0-9])$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Avg, true);
                MessageBox.Show("Средний балл должен быть с 1 цифрой после точки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            else SetError(Avg, false);

            //валидация формы обучения
            if (Form.SelectedIndex == 0)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                MessageBox.Show("Выберите форму обучения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Form, true);
                return;
            }
            //иначе обычная рамка
            else SetError(Form, false);

            //если есть ошибки останавиливаем
            if (hasError)
                return;

            //создание студента
            CreatedStuden = new Student
            {
                //заполняем поля
                FIO = FIO.Text,
                Group = Group.Text,
                ZNumber = Number.Text,
                Avg = avg,
                Form = Form.Text
            };
            //закрываем окно с успехом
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