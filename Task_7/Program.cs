/*
 Задача:
В папке C:\Downloads лежат файлы с фотографиями (*.jpg). Напиши программу, которая:

Находит все .jpg файлы в этой папке.

Проверяет, был ли файл изменен более 30 дней назад (то есть он старый).

Если файл старый — перемещает его в папку C:\Downloads\Archive.

 */


using System;
using System.IO;


namespace Task_7
{
    internal class Program
    {
        public static void MoveOldFiles(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Такой директории не существует");
                return;
            }

            string[] filesJpg;
            filesJpg = Directory.GetFiles(path, "*.jpg");

            if (!Directory.Exists(Path.Combine(path, "Archive")))
                Directory.CreateDirectory(Path.Combine(path, "Archive"));
            foreach (var item in filesJpg)
            {
                if (DateTime.Today - File.GetLastWriteTime(item) > TimeSpan.FromDays(30))
                {
                    string itemPath = Path.Combine(path, "Archive", Path.GetFileName(item));

                    if (File.Exists(itemPath))
                    {
                        string name = Path.GetFileNameWithoutExtension(item);
                        string ext = Path.GetExtension(item);
                        itemPath = Path.Combine(path, "Archive", $"2_{name}{ext}");
                    }
                    File.Move(item, itemPath);
                }
            }
        }
        static void Main(string[] args)
        {
            string path = @"C:\Downloads";
            MoveOldFiles(path);
        }
    }
}
