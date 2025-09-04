public static class EnumerableExtensions
{
    public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
    {
        if (collection == null) throw new ArgumentNullException(nameof(collection));
        if (convertToNumber == null) throw new ArgumentNullException(nameof(convertToNumber));

        T maxItem = null;
        float maxValue = float.MinValue;

        foreach (var item in collection)
        {
            var value = convertToNumber(item);
            if (maxItem == null || value > maxValue)
            {
                maxValue = value;
                maxItem = item;
            }
        }
        return maxItem;
    }
}

// Класс для коллекции динохавров
public class Dino
{
    public string Name { get; set; }
    public float Weight { get; set; }
    public float Length { get; set; }


    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; }

        public FileArgs(string fileName) => FileName = fileName;
    }

    public class FileSearcher
    {
        public event EventHandler<FileArgs> FileFound;

        public void Search(string path)
        {
            if (!Directory.Exists(path))
            {
                Console.WriteLine($"Каталог \"{path}\" не найден.");
                return;
            }

            foreach (var file in Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories))
            {
                var args = new FileArgs(file);
                OnFileFound(args);

                if (args.Cancel)
                {
                    Console.WriteLine("Поиск прерван пользователем.");
                    break;
                }
            }
        }
        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }
    class Program
    {
        static void Main()
        {
            var dinos = new List<Dino>
        {
            new Dino { Name = "Тираннозавр", Weight = 8.4f, Length = 12.3f },
            new Dino { Name = "Брахиозавр", Weight = 56.0f, Length = 26.0f },
            new Dino { Name = "Стегозавр", Weight = 5.0f, Length = 9.0f },
            new Dino { Name = "Трицератопс", Weight = 6.0f, Length = 8.5f },
            new Dino { Name = "Спинозавр", Weight = 7.5f, Length = 14.0f }
        };

            var heaviest = dinos.GetMax(d => d.Weight);
            Console.WriteLine($"Самый тяжёлый динозавр: {heaviest.Name}, вес {heaviest.Weight} тонн");

            var longest = dinos.GetMax(d => d.Length);
            Console.WriteLine($"Самый длинный динозавр: {longest.Name}, длина {longest.Length} метров");


            var searcher = new FileSearcher();


            searcher.FileFound += (s, e) =>
            {
                Console.WriteLine($"Файл найден: {e.FileName}");
                if (e.FileName.EndsWith(".csproj"))
                {
                    Console.WriteLine("Нашли .csproj — остановка поиска!");
                    e.Cancel = true;
                }
            };

            Console.WriteLine("\nПоиск файлов в текущем каталоге:");
            searcher.Search(Directory.GetCurrentDirectory());
        }
    }
}
