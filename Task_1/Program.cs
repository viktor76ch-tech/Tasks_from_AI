/*Задача: в C# прочитать JSON-файл users.json и получить List<User>, 
 где User имеет свойства Name и Age.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task_1
{
    class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var text = File.ReadAllText("users.json");
            List<User> users = JsonSerializer.Deserialize<List<User>>(text);

            foreach (var user in users)
            {
                Console.WriteLine($"{user.Name}, {user.Age}");
            }
            Console.Read();
        }
    }
}
