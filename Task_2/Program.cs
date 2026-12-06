//Задача: Проверить, существует ли файл users.json, и если да — удалить его.

using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("users.json"))
                File.Delete("users.json");
        }
    }
}
