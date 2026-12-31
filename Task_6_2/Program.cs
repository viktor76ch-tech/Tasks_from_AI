/*
  В классе Product(Task_6) добавь свойство Category (строка). 
  Не забудь добавить его в конструктор.
  Обнови создание товаров в Main. Придумай категории. Например:

  Ноутбук (Цена: 100000, Категория: "Компьютеры")
  Монитор (Цена: 50000, Категория: "Компьютеры")
  Мышка (Цена: 500, Категория: "Аксессуары")
  Клавиатура (Цена: 1000, Категория: "Аксессуары")
  Процессор (Цена: 25000, Категория: "Комплектующие")

  Напиши код, который группирует товары по категориям и выводит 
  на экран только названия категорий и общую сумму цен товаров 
  в этой категории.
  (Подсказка: используй group.Sum(p => p.Price)).
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace Task_6_2
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public Product(string name, double price, string category)
        {
            Name = name;
            Price = price;
            Category = category;
        }
    }
    internal class Program
    {

        static void PrintSumByCategory(List<Product> products)
        {
            var categories = products.GroupBy(x => x.Category);
            foreach (var category in categories)
            {
                Console.WriteLine($"{category.Key}: общая сумма - {category.Sum(s => s.Price)}");
            }
        }

        static void Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product("Ноутбук", 50000, "Компьютеры"),
                new Product("Мышь", 500, "Аксессуары"),
                new Product("Монитор", 15000, "Компьютеры"),
                new Product("Клавиатура", 1300, "Аксессуары"),
                new Product("Процессор", 17000, "Комплектующие")
            };

            PrintSumByCategory(products);
        }
    }
}

