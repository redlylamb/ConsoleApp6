using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Folder : FileSystemItem
    {
        private readonly List<FileSystemItem> _children = new();

        public Folder(string name) : base(name) { }

        //свойство только для чтения, чтобы адаптер мог получить доступ к дочерним элементам
        public IReadOnlyList<FileSystemItem> Children => _children;

        public override long GetSize()
        {
            long total = 0;
            foreach (var child in _children)
                total += child.GetSize();
            return total;
        }

        public override void Add(FileSystemItem item)
        {
            _children.Add(item);
        }

        public override void Remove(FileSystemItem item)
        {
            _children.Remove(item);
        }

        public override FileSystemItem? GetChild(int index)
        {
            if (index >= 0 && index < _children.Count)
                return _children[index];
            return null;
        }

        public override void Display(int depth = 0)
        {
            Console.WriteLine(new string(' ', depth) + $"{Name}/");
            foreach (var child in _children)
                child.Display(depth + 2);
        }
    }
}
