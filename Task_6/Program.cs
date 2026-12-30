/*
 Задача:
  Создай класс Product с двумя свойствами: Name (строка) и Price (double).
  В методе Main создай список List<Product> из 5 товаров (придумай названия 
  и цены сам, например, "Ноутбук" за 1500, "Мышь" за 50, "Монитор" за 300 и т.д.).
  Используя LINQ, напиши код, который:
  Отфильтрует только те товары, чья цена больше 100. (Подсказка: ищи метод .Where(...)).
  Отсортирует их по цене от большего к меньшему. (Подсказка: .OrderByDescending(...)).
  Выведет на экран только названия этих товаров. (Подсказка: .Select(...)).
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace Task_6
{
    internal class Program
    {
        public class Product
        {
            public string Name { get; set; }
            public double Price { get; set; }
            public Product(string name, double price)
            {
                Name = name;
                Price = price;
            }
        }

        static void FilterByPrice(List<Product> product, double minPrice)
        {
            var products = product
                .Where(x => x.Price > minPrice)
                .OrderByDescending(s => s.Price)
                .Select(o => $"{o.Name}: цена - {o.Price}");
            foreach (var item in products)
            {
                Console.WriteLine(item);
            }
        }

        static void Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product("Ноутбук", 50000),
                new Product("Мышь", 500),
                new Product("Монитор", 15000),
                new Product("Клавиатура", 1300)
            };           

            FilterByPrice(products, 1500);
        }
    }
}
