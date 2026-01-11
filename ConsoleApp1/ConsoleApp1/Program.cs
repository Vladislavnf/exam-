using System;
using System.Collections.Generic;
using System.Linq;

namespace GrammyAwards
{
    // Класс для хранения информации о номинанте
    public class Nominee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Achievements { get; set; }
        public int Votes { get; set; }
        public DateTime NominationDate { get; set; }

        public Nominee(int id, string name, string category, string achievements)
        {
            Id = id;
            Name = name;
            Category = category;
            Achievements = achievements;
            Votes = 0;
            NominationDate = DateTime.Now;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n=== Информация о номинанте ===");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Категория: {Category}");
            Console.WriteLine($"Достижения за год: {Achievements}");
            Console.WriteLine($"Голосов: {Votes}");
            Console.WriteLine($"Дата номинации: {NominationDate.ToShortDateString()}");
        }
    }

    // Класс для управления номинациями
    public class AwardCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Nominee> Nominees { get; set; }

        public AwardCategory(string name, string description)
        {
            Name = name;
            Description = description;
            Nominees = new List<Nominee>();
        }

        public void DisplayCategoryInfo()
        {
            Console.WriteLine($"\n--- Категория: {Name} ---");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Количество номинантов: {Nominees.Count}");
        }
    }

    // Главный класс программы
    class Program
    {
        static List<Nominee> nominees = new List<Nominee>();
        static List<AwardCategory> categories = new List<AwardCategory>();
        static Dictionary<string, int> userVotes = new Dictionary<string, int>(); // Для отслеживания голосов пользователей

        static void Main(string[] args)
        {
            InitializeData();

            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║     СИСТЕМА ОТБОРА НА ГРЭММИ        ║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            bool exit = false;
            while (!exit)
            {
                DisplayMainMenu();
                Console.Write("\nВыберите опцию: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SearchNominee();
                        break;
                    case "2":
                        ViewCategories();
                        break;
                    case "3":
                        VoteForNominee();
                        break;
                    case "4":
                        AddNewNominee();
                        break;
                    case "5":
                        ViewResults();
                        break;
                    case "6":
                        Console.WriteLine("\nСпасибо за участие в отборе на Грэмми!");
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void InitializeData()
        {
            // Инициализация категорий
            categories.Add(new AwardCategory("Лучший новый исполнитель",
                "Присуждается исполнителю, который выпустил прорывной дебютный альбом"));

            categories.Add(new AwardCategory("Альбом года",
                "Присуждается за выдающийся альбом, демонстрирующий высокое художественное качество"));

            categories.Add(new AwardCategory("Запись года",
                "Присуждается за отдельную запись, демонстрирующую техническое и художественное мастерство"));

            categories.Add(new AwardCategory("Песня года",
                "Присуждается автору/авторам за выдающуюся песню"));

            // Инициализация номинантов
            nominees.Add(new Nominee(1, "Тейлор Свифт", "Альбом года",
                "Выпустила альбом 'Midnights', побивший рекорды по стримингу. " +
                "Провела успешный мировой тур 'The Eras Tour'. " +
                "Стала самым награждаемым артистом в истории премии."));

            nominees.Add(new Nominee(2, "Билли Айлиш", "Запись года",
                "Выпустила саундтрек 'What Was I Made For?' для фильма 'Барби'. " +
                "Песня стала вирусной и получила признание критиков. " +
                "Продолжает развивать тему экологической сознательности."));

            nominees.Add(new Nominee(3, "Оливия Родриго", "Лучший новый исполнитель",
                "Дебютный альбом 'GUTS' получил признание критиков. " +
                "Две песни из альбома достигли первого места в чартах. " +
                "Сильное влияние на молодое поколение слушателей."));

            nominees.Add(new Nominee(4, "Бейонсе", "Альбом года",
                "Выпустила инновационный альбом 'RENAISSANCE'. " +
                "Провела масштабный мировой тур. " +
                "Внесла значительный вклад в популяризация house-музыки."));

            // Распределение номинантов по категориям
            foreach (var category in categories)
            {
                var categoryNominees = nominees.Where(n => n.Category == category.Name).ToList();
                category.Nominees.AddRange(categoryNominees);
            }
        }

        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║           ГЛАВНОЕ МЕНЮ               ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║ 1. 🔍 Поиск номинанта                ║");
            Console.WriteLine("║ 2. 📋 Просмотр категорий             ║");
            Console.WriteLine("║ 3. 🗳️  Голосование                   ║");
            Console.WriteLine("║ 4. ➕ Добавить нового номинанта      ║");
            Console.WriteLine("║ 5. 📊 Просмотр результатов           ║");
            Console.WriteLine("║ 6. ❌ Выход                          ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
        }

        static void SearchNominee()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК НОМИНАНТА ===");
            Console.Write("Введите имя номинанта: ");
            string searchName = Console.ReadLine();

            var foundNominees = nominees.Where(n =>
                n.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (foundNominees.Any())
            {
                Console.WriteLine($"\nНайдено {foundNominees.Count} номинант(ов):");

                foreach (var nominee in foundNominees)
                {
                    Console.WriteLine($"\n--- {nominee.Name} ---");
                    Console.WriteLine($"Категория: {nominee.Category}");
                    Console.WriteLine($"Почему достоин премии: {nominee.Achievements}");
                    Console.WriteLine($"Текущее количество голосов: {nominee.Votes}");
                }
            }
            else
            {
                Console.WriteLine("\nНоминант не найден. Возможные варианты:");
                var suggestions = nominees.Take(3).ToList(); // Предлагаем первых трех номинантов

                foreach (var suggestion in suggestions)
                {
                    Console.WriteLine($"- {suggestion.Name} (категория: {suggestion.Category})");
                }

                Console.WriteLine("\nХотите добавить этого артиста? (да/нет)");
                string response = Console.ReadLine();

                if (response.ToLower() == "да")
                {
                    AddNewNominee();
                }
            }
        }

        static void ViewCategories()
        {
            Console.Clear();
            Console.WriteLine("=== КАТЕГОРИИ ПРЕМИИ ГРЭММИ ===\n");

            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i].Name}");
                Console.WriteLine($"   Описание: {categories[i].Description}");
                Console.WriteLine($"   Номинантов: {categories[i].Nominees.Count}");

                if (categories[i].Nominees.Any())
                {
                    Console.WriteLine("   Топ номинантов:");
                    var topNominees = categories[i].Nominees
                        .OrderByDescending(n => n.Votes)
                        .Take(3);

                    foreach (var nominee in topNominees)
                    {
                        Console.WriteLine($"   - {nominee.Name} ({nominee.Votes} голосов)");
                    }
                }
                Console.WriteLine();
            }
        }

        static void VoteForNominee()
        {
            Console.Clear();
            Console.WriteLine("=== ГОЛОСОВАНИЕ ===");

            // Показать категории для голосования
            Console.WriteLine("\nВыберите категорию для голосования:");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i].Name}");
            }

            Console.Write("\nНомер категории: ");
            if (int.TryParse(Console.ReadLine(), out int categoryChoice) &&
                categoryChoice > 0 && categoryChoice <= categories.Count)
            {
                var selectedCategory = categories[categoryChoice - 1];

                Console.WriteLine($"\nНоминанты в категории '{selectedCategory.Name}':");
                for (int i = 0; i < selectedCategory.Nominees.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {selectedCategory.Nominees[i].Name} " +
                                     $"(голосов: {selectedCategory.Nominees[i].Votes})");
                }

                Console.Write("\nНомер номинанта: ");
                if (int.TryParse(Console.ReadLine(), out int nomineeChoice) &&
                    nomineeChoice > 0 && nomineeChoice <= selectedCategory.Nominees.Count)
                {
                    var selectedNominee = selectedCategory.Nominees[nomineeChoice - 1];

                    // Проверка, не голосовал ли уже пользователь в этой категории
                    string voteKey = $"{selectedCategory.Name}_{selectedNominee.Id}";

                    if (!userVotes.ContainsKey(voteKey))
                    {
                        selectedNominee.Votes++;
                        userVotes[voteKey] = 1;
                        Console.WriteLine($"\n✅ Вы успешно проголосовали за {selectedNominee.Name}!");

                        // Показать достижения номинанта
                        Console.WriteLine($"\nДостижения {selectedNominee.Name}:");
                        Console.WriteLine(selectedNominee.Achievements);
                    }
                    else
                    {
                        Console.WriteLine("\n⚠️ Вы уже голосовали в этой категории!");
                    }
                }
                else
                {
                    Console.WriteLine("\nНеверный выбор номинанта!");
                }
            }
            else
            {
                Console.WriteLine("\nНеверный выбор категории!");
            }
        }

        static void AddNewNominee()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОГО НОМИНАНТА ===\n");

            Console.Write("Введите имя номинанта: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nВыберите категорию:");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i].Name}");
            }

            Console.Write("\nНомер категории: ");
            if (int.TryParse(Console.ReadLine(), out int categoryChoice) &&
                categoryChoice > 0 && categoryChoice <= categories.Count)
            {
                string category = categories[categoryChoice - 1].Name;

                Console.Write("\nВведите достижения номинанта за год: ");
                string achievements = Console.ReadLine();

                // Генерируем новый ID
                int newId = nominees.Count > 0 ? nominees.Max(n => n.Id) + 1 : 1;

                // Создаем нового номинанта
                var newNominee = new Nominee(newId, name, category, achievements);
                nominees.Add(newNominee);

                // Добавляем номинанта в соответствующую категорию
                categories[categoryChoice - 1].Nominees.Add(newNominee);

                Console.WriteLine($"\n✅ Номинант {name} успешно добавлен в категорию '{category}'!");
                Console.WriteLine($"ID номинанта: {newId}");
            }
            else
            {
                Console.WriteLine("\nНеверный выбор категории!");
            }
        }

        static void ViewResults()
        {
            Console.Clear();
            Console.WriteLine("=== РЕЗУЛЬТАТЫ ГОЛОСОВАНИЯ ===\n");

            Console.WriteLine("📊 ОБЩАЯ СТАТИСТИКА:");
            Console.WriteLine($"Всего номинантов: {nominees.Count}");
            Console.WriteLine($"Всего голосов: {nominees.Sum(n => n.Votes)}");
            Console.WriteLine($"Всего проголосовавших пользователей: {userVotes.Count / categories.Count}");

            Console.WriteLine("\n🏆 ТОП-5 НОМИНАНТОВ ПО ГОЛОСАМ:");
            var topNominees = nominees
                .OrderByDescending(n => n.Votes)
                .Take(5);

            int position = 1;
            foreach (var nominee in topNominees)
            {
                Console.WriteLine($"{position}. {nominee.Name} - {nominee.Votes} голосов ({nominee.Category})");
                position++;
            }

            Console.WriteLine("\n🏅 РЕЗУЛЬТАТЫ ПО КАТЕГОРИЯМ:");
            foreach (var category in categories)
            {
                Console.WriteLine($"\n--- {category.Name} ---");
                var categoryTop = category.Nominees
                    .OrderByDescending(n => n.Votes)
                    .Take(3);

                foreach (var nominee in categoryTop)
                {
                    Console.WriteLine($"  {nominee.Name}: {nominee.Votes} голосов");
                }
            }
        }
    }
}