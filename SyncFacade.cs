using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class SyncFacade
    {
        private readonly IFileSystem _source;
        private readonly IFileSystem _target;

        public SyncFacade(IFileSystem source, IFileSystem target)
        {
            _source = source;
            _target = target;
        }

        //синхронизация содержимого папки sourcePath в папку targetPath
        public void SyncFolder(string sourcePath, string targetPath)
        {
            var sourceItems = _source.ListItems(sourcePath);

            foreach (var itemName in sourceItems)
            {
                string sourceFull = CombinePath(sourcePath, itemName);
                string targetFull = CombinePath(targetPath, itemName);

                try
                {
                    var data = _source.ReadFile(sourceFull);
                    _target.WriteFile(targetFull, data);
                    Console.WriteLine($"Скопирован файл {sourceFull} -> {targetFull}");
                }
                catch (Exception)
                {
                    //если не удалось прочитать как файл, вероятно, это папка – пропускаем для простоты
                    Console.WriteLine($"Пропуск {sourceFull} (папка)");
                }
            }
            Console.WriteLine("Синхронизация завершена.\n");
        }

        //полное резервное копирование (рекурсивное копирование всех файлов)
        public void Backup(string sourcePath, string backupPath)
        {
            BackupRecursive(sourcePath, backupPath);
            Console.WriteLine("Резервное копирование завершено.\n");
        }

        private void BackupRecursive(string source, string target)
        {
            var items = _source.ListItems(source);
            foreach (var itemName in items)
            {
                string sourceFull = CombinePath(source, itemName);
                string targetFull = CombinePath(target, itemName);

                try
                {
                    var data = _source.ReadFile(sourceFull);
                    _target.WriteFile(targetFull, data);
                    Console.WriteLine($"Скопирован файл {sourceFull} -> {targetFull}");
                }
                catch
                {
                    //считаем, что это папка, и углубляемся рекурсивно
                    BackupRecursive(sourceFull, targetFull);
                }
            }
        }

        private string CombinePath(string path1, string path2)
        {
            return path1.TrimEnd('/') + "/" + path2;
        }
    }
}
