/*
 Написать метод, который скачивает картинку по заданному URL-адресу 
 (например, https://picsum.photos/200/300) и сохраняет её на диск 
 в папку с проектом под именем downloaded_image.jpg.
*/


//С асинхронностью, скачивание файла через HttpClient, сохраняем картинку
// через поток

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;

namespace Task_4_4
{
    internal class Program
    {
        public static readonly HttpClient dlPic = new HttpClient();
        public static async Task DownloadPictureAsync(string jpgUrl, string path)
        {
            using (Stream stream = await dlPic.GetStreamAsync(jpgUrl))
            using (FileStream picture = new FileStream(path, FileMode.Create, FileAccess.Write))
            { 
                await stream.CopyToAsync(picture);
            }
        }
        static async Task Main(string[] args)
        {
            string path = @"C:\Downloads\Good_Day.jpg";
            string jpgUrl = @"https://i.pinimg.com/736x/15/3c/6a/153c6ab6f13a6b3cfc010575ba64ade4.jpg";
            await DownloadPictureAsync(jpgUrl, path);
        }
    }
}

