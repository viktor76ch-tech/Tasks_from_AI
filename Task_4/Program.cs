/*
 Написать метод, который скачивает картинку по заданному URL-адресу 
 (например, https://picsum.photos/200/300) и сохраняет её на диск 
 в папку с проектом под именем downloaded_image.jpg.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Task_4
{
    internal class Program
    {
        public static readonly WebClient dlPic = new WebClient();
        public static void downloadPicture(string path, string jpgUrl)
        { 
            dlPic.DownloadFile(jpgUrl, path);
        }
        static void Main(string[] args)
        {
            string path = @"C:\Downloads\GoodMoning.jpg";
            string jpgUrl = @"https://i.pinimg.com/originals/50/11/75/501175483a373b4144e7794944463011.png";
            downloadPicture(path, jpgUrl);
        }
    }
}
