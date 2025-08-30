using EntitiesApp.Domain.Entities;
using EntitiesApp.Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EntitiesApp.Infrastructure.Services;

public class DatabaseInitializer
{
    private readonly IMongoClient _mongoClient;
    private readonly MongoDbSettings _settings;

    // Фиксированные списки для генерации данных
    private static readonly string[] Genres = 
    {
        "Классическая литература", "Научная фантастика", "Детективы", "Романы", 
        "Поэзия", "Драма", "Комедия", "Приключения", "Исторические романы", 
        "Биографии", "Философия", "Психология", "Технические науки", "Медицина",
        "Право", "Экономика", "Политика", "Социология", "Культурология", "Религия"
    };

    private static readonly string[] PublishingHouses = 
    {
        "АСТ", "Эксмо", "Росмэн", "Махаон", "Азбука-Аттикус", "ОЛМА Медиа Групп",
        "Проспект", "КноРус", "Феникс", "Питер", "БХВ-Петербург", "Вильямс",
        "ДМК Пресс", "Альпина Паблишер", "Манн, Иванов и Фербер", "Рипол Классик",
        "Центрполиграф", "Дрофа", "Просвещение", "Учитель", "Златоust", "Флинта",
        "Академический Проект", "Юрайт", "Академия", "КДУ", "Логос", "Статут",
        "Норма", "Инфра-М", "Юнити-Дана", "Дашков и К", "Магистр", "Форум",
        "Вузовский учебник", "Научная книга", "Директ-Медиа", "Лань", "СПбГУ",
        "МГУ", "Наука", "Физматлит", "Едиториал УРСС", "КомКнига", "URSS",
        "Либроком", "КРАСАНД", "ЛКИ", "Добросвет", "Белые альвы", "Амфора",
        "Лимбус Пресс", "Ad Marginem", "Новое литературное обозрение", "ОГИ",
        "Время", "Гелеос", "Corpus", "Издательство Ивана Лимбаха", "Европа",
        "Азбука", "Иностранка", "КоЛибри", "Фантом Пресс", "Терра", "Армада",
        "Альфа-книга", "Центр книги Рудомино", "Радуга", "Художественная литература",
        "Детская литература", "Малыш", "Стрекоза", "Карапуз", "Мозаика-Синтез",
        "Clever", "Нигма", "Поляндрия", "Самокат", "КомпасГид", "Розовый жираф",
        "Мелик-Пашаев", "Речь", "Детгиз", "Энас-Книга", "Настя и Никита",
        "Лабиринт Пресс", "Редкая птица", "Волчок", "Пешком в историю", 
        "Качели", "Абрикобукс", "Манн, Иванов и Фербер", "МИФ.Детство", 
        "Клевер-Медиа-Групп", "Хоббитека", "Попурри", "Харвест"
    };

    // Примеры авторов для генерации вариаций
    private static readonly string[] AuthorTemplates = 
    {
        "Александр {LastName}", "Анна {LastName}", "Владимир {LastName}", "Екатерина {LastName}",
        "Иван {LastName}", "Мария {LastName}", "Николай {LastName}", "Ольга {LastName}",
        "Петр {LastName}", "Светлана {LastName}", "Михаил {LastName}", "Наталья {LastName}",
        "Сергей {LastName}", "Татьяна {LastName}", "Андрей {LastName}", "Елена {LastName}",
        "Дмитрий {LastName}", "Людмила {LastName}", "Алексей {LastName}", "Ирина {LastName}",
        "Юрий {LastName}", "Галина {LastName}", "Евгений {LastName}", "Валентина {LastName}",
        "Борис {LastName}", "Нина {LastName}", "Геннадий {LastName}", "Лариса {LastName}",
        "Виктор {LastName}", "Любовь {LastName}", "Леонид {LastName}", "Тамара {LastName}",
        "Станислав {LastName}", "Вера {LastName}", "Игорь {LastName}", "Надежда {LastName}",
        "Олег {LastName}", "Римма {LastName}", "Валерий {LastName}", "Зинаида {LastName}"
    };

    private static readonly string[] LastNames = 
    {
        "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев",
        "Волков", "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов", "Волкова",
        "Алексеев", "Лебедев", "Семенов", "Егоров", "Павлов", "Козлов", "Степанов",
        "Николаев", "Орлов", "Андреев", "Макаров", "Никитин", "Захаров", "Зайцев",
        "Соловьев", "Борисов", "Яковлев", "Григорьев", "Романов", "Воробьев", 
        "Сергеев", "Кириллов", "Фролов", "Ильин", "Крылов", "Максимов", "Беляев",
        "Жуков", "Муравьев", "Ершов", "Медведев", "Соболев", "Рыбаков", "Горшков",
        "Щербаков", "Колесников", "Виноградов", "Богданов", "Воронин", "Антонов",
        "Тихонов", "Кудрявцев", "Баранов", "Кулаков", "Галкин", "Комаров", "Орехов"
    };

    private static readonly string[] TitleTemplates = 
    {
        "Тайны {Genre}", "История {Genre}", "Основы {Genre}", "Путь к {Genre}",
        "Секреты {Genre}", "Мир {Genre}", "Энциклопедия {Genre}", "Справочник {Genre}",
        "Руководство по {Genre}", "Практикум {Genre}", "Курс {Genre}", "Учебник {Genre}",
        "Хрестоматия {Genre}", "Антология {Genre}", "Сборник {Genre}", "Избранное {Genre}",
        "Произведения {Genre}", "Творчество в {Genre}", "Мастерство {Genre}", "Искусство {Genre}"
    };

    public DatabaseInitializer(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        _mongoClient = mongoClient;
        _settings = settings.Value;
    }

    public async Task InitializeAsync(int recordCount = 100000, int batchSize = 10000)
    {
        var database = _mongoClient.GetDatabase(_settings.DatabaseName);
        var collection = database.GetCollection<Book>(_settings.BooksCollectionName);

        // Проверяем, есть ли уже данные
        var existingCount = await collection.CountDocumentsAsync(FilterDefinition<Book>.Empty);
        if (existingCount >= recordCount)
        {
            Console.WriteLine($"База уже содержит {existingCount} записей. Пропускаем инициализацию.");
            return;
        }

        Console.WriteLine($"Начинаем генерацию {recordCount} записей книг батчами по {batchSize}...");

        var random = new Random();
        var totalBatches = (int)Math.Ceiling((double)recordCount / batchSize);

        for (var batchIndex = 0; batchIndex < totalBatches; batchIndex++)
        {
            var currentBatchSize = Math.Min(batchSize, recordCount - (batchIndex * batchSize));
            var books = GenerateBooks(random, currentBatchSize, batchIndex * batchSize);

            var startTime = DateTime.Now;
            await collection.InsertManyAsync(books, new InsertManyOptions 
            { 
                IsOrdered = false // Неупорядоченная вставка для лучшей производительности
            });

            var elapsed = DateTime.Now - startTime;
            Console.WriteLine($"Батч {batchIndex + 1}/{totalBatches}: вставлено {currentBatchSize} записей за {elapsed.TotalMilliseconds:F0} мс");
        }

        var totalCount = await collection.CountDocumentsAsync(FilterDefinition<Book>.Empty);
        Console.WriteLine($"Инициализация завершена. Всего записей в базе: {totalCount}");
    }

    private List<Book> GenerateBooks(Random random, int count, int startIndex)
    {
        var books = new List<Book>(count);

        for (var i = 0; i < count; i++)
        {
            var genre = Genres[random.Next(Genres.Length)];
            var publishingHouse = PublishingHouses[random.Next(PublishingHouses.Length)];
            var authorTemplate = AuthorTemplates[random.Next(AuthorTemplates.Length)];
            var lastName = LastNames[random.Next(LastNames.Length)];
            var author = authorTemplate.Replace("{LastName}", lastName);

            var titleTemplate = TitleTemplates[random.Next(TitleTemplates.Length)];
            var title = titleTemplate.Replace("{Genre}", genre.ToLower()) + $" (Том {random.Next(1, 6)})";

            var year = random.Next(1950, 2025);
            var isbn = GenerateISBN(random);

            books.Add(new Book
            {
                Id = Guid.NewGuid(),
                Author = author,
                Title = title,
                PublishingHouse = publishingHouse,
                Year = year,
                ISBN = isbn,
                Genre = genre
            });
        }

        return books;
    }

    private string GenerateISBN(Random random)
    {
        // Генерируем ISBN-13 в формате 978-5-XX-XXXXXX-X
        const string part1 = "978";
        const string part2 = "5";
        var part3 = random.Next(10, 100).ToString("00");
        var part4 = random.Next(100000, 1000000).ToString("000000");
        var part5 = random.Next(0, 10).ToString();

        return $"{part1}-{part2}-{part3}-{part4}-{part5}";
    }
}