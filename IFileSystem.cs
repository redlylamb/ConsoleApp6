using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public interface IFileSystem
    {
        List<string> ListItems(string path);      //список имён в папке
        byte[] ReadFile(string path);              //чтение файла (имитация)
        void WriteFile(string path, byte[] data);  //запись файла (имитация)
        void DeleteItem(string path);               //удаление файла или папки
    }
}
