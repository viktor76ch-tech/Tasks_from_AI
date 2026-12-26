/*
 Написать метод, который скачивает картинку по заданному URL-адресу 
 (например, https://picsum.photos/200/300) и сохраняет её на диск 
 в папку с проектом под именем downloaded_image.jpg.
*/


//С асинхронностью

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Task_4_2
{
    internal class Program
    {
        public static readonly WebClient dlPic = new WebClient();
        public static async Task DownloadPictureAsync(string path, string jpgUrl)
        {
            await dlPic.DownloadFileTaskAsync(jpgUrl, path);
        }
        static async Task Main(string[] args)
        {
            string path = @"C:\Downloads\Good Moning and Day.jpg";
            string jpgUrl = @"https://i.pinimg.com/originals/9e/6d/02/9e6d0254b21c981064c501a61c10ee90.jpg";
            await DownloadPictureAsync(path, jpgUrl);
        }
    }
}