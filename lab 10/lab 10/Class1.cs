using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace lab_10
{
    internal class Student
    {
        private string name; // чтение и запись
        private int date; // запись
        private string from; // чтение
        private string telephon; // чтение и запись
        private int curs; // запись
        private string facult; // чтение

        public Student(string name, int date, string from, string telephon, int curs, string facult)
        {
            this.name = name;
            this.date = date;
            this.from = from;
            this.telephon = telephon;
            this.curs = curs;
            this.facult = facult;
        }
        public string Name
        {
            get 
            { 
                return name; 
            }
            set 
            { 
                name = value; 
            }
        }
        public int Date
        {
           private get 
            {
                return date; 
            }
            set
            {
                date = value;
            }
        }
        public string From
        {
            get
            {
                return from;
            }
        }

        public string Telephon
        {
            set
            {
                telephon = value;
            }
            get
            {
                return telephon;
            }
        }
        public int Curs
        {
           private get
            {
                return curs;
            }
            set
            {
                curs = value;
            }
        }
        public string Facult
        {
            get 
            { 
                return facult;
            }
        }
        public static void Вывод_Экземпляра(Student[] arr)
        {
            Console.WriteLine("Список студентов:");

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"ФИО: {arr[i].Name}| Поступил: {arr[i].Date}| Адрес: {arr[i].From}| Телефон: {arr[i].Telephon}| Курс: {arr[i].Curs}| Факультет: {arr[i].Facult}");
            }
        }
        public static void ФИО(Student[]arr)
        {
            Console.Write("ФИО всех студентов: ");

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i].Name);
            }
        }
        public static void Факультет(Student[] arr)
        {
            Console.WriteLine("Введите желаемый факультет: Лучший | Средний | Худший");

            string факультет = Console.ReadLine();

            bool проверка = false;

            for (int i = 0; i < arr.Length; i++)
            {
                if (факультет == arr[i].Facult)
                {
                    Console.WriteLine($"ФИО: {arr[i].Name}| Поступил: {arr[i].Date}|  Адрес: {arr[i].From}| Телефон: {arr[i].Telephon}| Курс: {arr[i].Curs}| Факультет: {arr[i].Facult}");
                    проверка = true;
                }
            }
            if (!проверка)
            {
                Console.WriteLine("Такого факультета нет");
            }
        }
        public static void Год(Student[] arr)
        {
            Console.WriteLine("От какого года интересует студент");

            int год = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Студенты {год} года: ");

            bool проверка = false;

            for (int i = 0; i < arr.Length; i++)
            {
                if (год >= arr[i].Date)
                {
                    Console.WriteLine($"ФИО: {arr[i].Name}| Поступил: {arr[i].Date}|  Адрес: {arr[i].From}| Телефон: {arr[i].Telephon}| Курс: {arr[i].Curs}| Факультет: {arr[i].Facult}");
                    проверка = true;
                }
            }
            if (!проверка)
            {
                Console.WriteLine("Такого года не существует");
            }
        }

    }
}
