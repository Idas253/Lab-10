using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_10
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Student[] students = new Student[]
            {
                new Student("Путин В.В", 2000, "Москва Ул.Ильинка 23", "8 800 200-40-40", 3, "Лучший"),
                new Student("Трамп Д.Д", 2017, "Вашингтон Ул.Пенсильвания-авеню 1600", "202-456-1111", 2, "Средний"),
                new Student("Эмманюэль Жан-Мишель Фредерик Макрон", 2017, "55 Rue du Faubourge Saint-Honore 75008 Parise France", "+33(1)42-92-81-00", 1, "Худший")

            };
            Student.Вывод_Экземпляра(students);
            Student.ФИО(students);
            Student.Факультет(students);
            Student.Год(students);
        }
    }
}
