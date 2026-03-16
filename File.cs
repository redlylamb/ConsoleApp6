using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class File : FileSystemItem
    {
        private readonly long _size;

        public File(string name, long size) : base(name)
        {
            _size = size;
        }

        public override long GetSize() => _size;

        public override void Display(int depth = 0)
        {
            Console.WriteLine(new string(' ', depth) + $"{Name} ({_size} байт)");
        }
    }
}
