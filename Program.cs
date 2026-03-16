namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //иерархия с помощью Composite
            var root = new Folder("root");
            var docs = new Folder("Documents");
            var pics = new Folder("Pictures");

            var file1 = new File("readme.txt", 100);
            var file2 = new File("photo.jpg", 5000);
            var file3 = new File("notes.txt", 200);

            docs.Add(file1);
            docs.Add(file3);
            pics.Add(file2);
            root.Add(docs);
            root.Add(pics);

            Console.WriteLine("Структура файловой системы (Composite)");
            root.Display();
            Console.WriteLine($"\nОбщий размер: {root.GetSize()} байт\n");

            //адаптер – приводим наше дерево к интерфейсу IFileSystem
            IFileSystem fs = new CompositeToFileSystemAdapter(root);

            Console.WriteLine("Работа через адаптер");
            Console.WriteLine("Содержимое корня:");
            foreach (var name in fs.ListItems("/"))
                Console.WriteLine($"  {name}");

            Console.WriteLine("\nЧтение файла /Documents/readme.txt:");
            var data = fs.ReadFile("/Documents/readme.txt");
            Console.WriteLine($"Размер прочитанных данных: {data.Length} байт");

            Console.WriteLine("\nЗапись файла /test.txt:");
            fs.WriteFile("/test.txt", new byte[123]);

            Console.WriteLine("\nУдаление файла /Documents/notes.txt:");
            fs.DeleteItem("/Documents/notes.txt");

            //проверка, что удаление сработало
            Console.WriteLine("Содержимое Documents после удаления:");
            foreach (var name in fs.ListItems("/Documents"))
                Console.WriteLine($"  {name}");

            //фасад – синхронизация и бэкап
            //создание второе дерево для приёмника
            var backupRoot = new Folder("backup");
            IFileSystem backupFs = new CompositeToFileSystemAdapter(backupRoot);

            var facade = new SyncFacade(fs, backupFs);

            Console.WriteLine("\nСинхронизация root в backup");
            facade.SyncFolder("/", "/");

            Console.WriteLine("Резервное копирование (backup)");
            facade.Backup("/", "/backup");

            Console.WriteLine("Содержимое backup после операций");
            backupRoot.Display();

            Console.ReadKey();
        }
    }
}
