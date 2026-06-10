using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yp
{
    public class Student
    {
        public int id {  get; set; } //свойство айди
        public string FIO {  get; set; } //свойство ФИО студента
        public string Group { get; set; } //свойство группа
        public string ZNumber { get; set; } //свойство номер зачётки
        public double Avg { get; set; } //свойство средний балл
        public string Form { get; set; } //свойство форма обучения
    }
}
