using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class CompositeToFileSystemAdapter : IFileSystem
    {
        private readonly FileSystemItem _root;

        public CompositeToFileSystemAdapter(FileSystemItem root)
        {
            _root = root;
        }

        //вспомогательный метод для поиска элемента по пути (пути начинаются с "/")
        private FileSystemItem? FindItem(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "/")
                return _root;

            var parts = path.Trim('/').Split('/');
            FileSystemItem current = _root;

            foreach (var part in parts)
            {
                if (current is Folder folder)
                {
                    var child = folder.Children.FirstOrDefault(c => c.Name == part);
                    if (child == null)
                        return null;
                    current = child;
                }
                else
                {
                    return null; //если встретился файл, а путь ещё не закончился
                }
            }
            return current;
        }

        public List<string> ListItems(string path)
        {
            var item = FindItem(path);
            if (item == null)
                throw new Exception("Path not found");

            if (item is Folder folder)
                return folder.Children.Select(c => c.Name).ToList();
            else
                return new List<string>(); //у файла нет содержимого
        }

        public byte[] ReadFile(string path)
        {
            var item = FindItem(path);
            if (item == null)
                throw new Exception("File not found");

            if (item is File file)
            {
                //имитация чтения: возвращаем массив байт нужного размера
                return new byte[file.GetSize()];
            }
            throw new Exception("Path is not a file");
        }

        public void WriteFile(string path, byte[] data)
        {
            Console.WriteLine($"Запись {data.Length} байт в {path} (имитация)");
        }

        public void DeleteItem(string path)
        {
            if (path == "/" || string.IsNullOrEmpty(path))
                throw new Exception("Cannot delete root");

            var item = FindItem(path);
            if (item == null)
                throw new Exception("Item not found");

            //находим родительский путь
            int lastSlash = path.LastIndexOf('/');
            string parentPath = lastSlash == 0 ? "/" : path.Substring(0, lastSlash);
            var parent = FindItem(parentPath) as Folder;
            if (parent == null)
                throw new Exception("Parent is not a folder or not found");

            parent.Remove(item);
            Console.WriteLine($"Удалён элемент {path}");
        }
    }
}
