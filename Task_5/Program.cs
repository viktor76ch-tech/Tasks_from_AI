/*
 У тебя есть текст:
"apple, banana, apple, orange, banana, apple, grape"
Разбей эту строку на отдельные слова (подсказка: метод .Split(',')).
Убери лишние пробелы по краям у каждого слова (подсказка: .Trim()).
Но проще использовать перегрузку .Split(new[] { ", " }, 
StringSplitOptions.RemoveEmptyEntries).
Посчитай, сколько раз встречается каждое слово.
Выведи результат в консоль в формате: apple: 3, banana: 2 и т.д. 
(Порядок не важен, главное посчитать).
Подсказка: Для подсчета повторений в C# идеально подходит 
LINQ-метод GroupBy().
 
 */

using System;
using System.Linq;


namespace Task_5
{
    internal class Program
    {
        public void CountWordRepetitions(string str)
        {
            var arrayWords = str.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries)
            .GroupBy(x => x.ToLower())
            .Select(g => new { Word = g.Key, Count = g.Count() });
            foreach (var item in arrayWords)
            {
                Console.WriteLine($"{ item.Word}: {item.Count}");
            }
        }
        static void Main(string[] args)
        {
            string str = "apple, banana, apple, orange, banana, apple, grape";
            Program p = new Program();
            p.CountWordRepetitions(str);
        }
    }
}
