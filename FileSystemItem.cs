using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public abstract class FileSystemItem
    {
        public string Name { get; set; }

        protected FileSystemItem(string name)
        {
            Name = name;
        }

        //получение размера (рекурсивно для папок)
        public abstract long GetSize();

        //методы для управления потомками (для папок), по умолчанию выбрасывают исключение
        public virtual void Add(FileSystemItem item)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }

        public virtual void Remove(FileSystemItem item)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }

        public virtual FileSystemItem? GetChild(int index)
        {
            throw new NotSupportedException("Операция не поддерживается для данного элемента");
        }

        //отображение структуры
        public virtual void Display(int depth = 0)
        {
            Console.WriteLine(new string(' ', depth) + Name);
        }
    }
}
