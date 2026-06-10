using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yp
{
    public class Discipline
    {
        public int d_id {  get; set; } //свойство айди
        public string Name { get; set; } //свойство название дисциплины
        public int Hours { get; set; } //свойство количество часов
        public int Semestr {  get; set; } //свойство семестр
        public string Prep { get; set; } //свойство ФИО преподавателя
    }
}
