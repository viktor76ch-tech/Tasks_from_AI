/*
 Написать метод, который скачивает картинку по заданному URL-адресу 
 (например, https://picsum.photos/200/300) и сохраняет её на диск 
 в папку с проектом под именем downloaded_image.jpg.
*/


//С асинхронностью, скачивание файла через HttpClient, сохраняем картинку
// как массив байтов byte[]

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;
using System.Net.Configuration;

namespace Task_4_3
{
    internal class Program
    {
        public static readonly HttpClient dlPic = new HttpClient();
        public static async Task<byte[]> DownloadPictureAsync(string jpgUrl)
        { 
            byte[] picture = null;
            picture = await dlPic.GetByteArrayAsync(jpgUrl);
            return picture;
        }
        static async Task Main(string[] args)
        {
            string path = @"C:\Downloads\Good Day.jpg";
            string jpgUrl = @"https://photowords.ru/pics_max/photowords_ru_8371.jpg";
            byte[] pic = await DownloadPictureAsync(jpgUrl);
            File.WriteAllBytes(path, pic);
        }
    }
}
