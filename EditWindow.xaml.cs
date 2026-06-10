using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace yp
{
    public partial class EditWindow : Window
    {
        //отредактированный студент, который позже отобразится в главном окне
        public Student EditStudent { get; private set; }

        public EditWindow(Student student)
        {
            InitializeComponent();
            //в редактирование добавим выбранного студента
            EditStudent = student;

            //заполнение полей данными студента
            FIO.Text = EditStudent.FIO;
            Group.Text = EditStudent.Group;
            Number.Text = EditStudent.ZNumber;
            Avg.Text = EditStudent.Avg.ToString(CultureInfo.InvariantCulture);
            Form.Text = EditStudent.Form;
        }

        //подсветка ошибок
        private void SetError(Control control, bool error)
        {
            //если ошибка - красная рамка
            if (error)
            {
                control.BorderBrush = Brushes.Red;
                control.BorderThickness = new Thickness(2);
            }
            //если нет ошибки - убираем рамку
            else
            {
                control.ClearValue(Border.BorderBrushProperty);
                control.ClearValue(Border.BorderThicknessProperty);
            }
        }

        //метод сохранения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            //валидация ФИО (если пустое поле)
            if (string.IsNullOrWhiteSpace(FIO.Text))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(FIO, true);
                MessageBox.Show("Введите ФИО студента","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //если не только пробелы и буквы
            if (!Regex.IsMatch(FIO.Text, @"^[А-Яа-яЁёA-Za-z\s]+$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(FIO, true);
                MessageBox.Show("ФИО должно содержать только буквы","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(FIO, false);

            //валидация группы (если не ББББ-ЧЧ-ЧЧ)
            if (!Regex.IsMatch(Group.Text, @"^[А-ЯЁA-Z]{4}-\d{2}-\d{2}$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Group, true);
                MessageBox.Show("Группа должна быть в формате ББББ-ЧЧ-ЧЧ","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Group, false);

            //валидация номера зачётки (если не 8 цифр)
            if (!Regex.IsMatch(Number.Text, @"^\d{8}$"))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                SetError(Number, true);
                MessageBox.Show("Номер зачётки должен состоять из 8 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //иначе обычная рамка
            SetError(Number, false);

            //убираем пробелы, точка по умолчанию
            string input = Avg.Text.Trim();
            input = input.Replace('.', ',');

            //валидация среднего балла
            if (!double.TryParse(input, out double avg))
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                MessageBox.Show("Средний балл должен быть числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Avg, true);
            }
            //если число вне диапозона
            else if (avg < 2.0 || avg > 5.0)
            {
                //выводим сообщение об ошибке - подсвечиваем поле
                MessageBox.Show("Средний балл от 2.0 до 5.0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                SetError(Avg, true);
            }
            //если после точки не 1 цифра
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
                //выводим сообщение об ошибке
                MessageBox.Show("Выберите форму обучения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //сохранение
            EditStudent.FIO = FIO.Text;
            EditStudent.Group = Group.Text;
            EditStudent.ZNumber = Number.Text;
            EditStudent.Avg = avg;
            EditStudent.Form = Form.Text;

            //окно закрыто с успехом
            DialogResult = true;
        }

        //метод отмены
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