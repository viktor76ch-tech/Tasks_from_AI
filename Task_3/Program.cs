/*
В C# получить список всех файлов .txt в папке C:\Data и во всех подпапках, 
отсортировать их по дате последнего изменения (сначала новые) и вывести полные пути.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3
{
    internal class Program
    {
        public static void FindAndSortFiles(string path)
        {
            string[] files;
            files = Directory.GetFiles(path, "*.txt", SearchOption.AllDirectories);
            var sortedFiles = files.OrderByDescending(f => File.GetLastWriteTime(f));
            foreach (var file in sortedFiles)
                {
                    Console.WriteLine(file);
                }
        }
        static void Main(string[] args)
        {
            string path = @"C:\Downloads";
            FindAndSortFiles(path);
        }
    }
}
