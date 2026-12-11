//задание 1
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;

//namespace EventApp
//{
//    class Student
//    {
//        public string Name { get; set; }
//        public string Group { get; set; }
//        public List<string> RecentEvents { get; set; } = new List<string>();
//        public bool WantsToParticipate { get; set; }

//        public override string ToString() => $"{Name} ({Group})";
//    }

//    class Program
//    {
//        static string studentsFile = "students.txt";
//        static string eventsFile = "events.txt";

//        static void Main()
//        {
//            // 1. Создаём файл студентов, если нет
//            if (!File.Exists(studentsFile))
//            {
//                File.WriteAllLines(studentsFile, new[]
//                {
//                    "Иванов;Группа A;0",
//                    "Петров;Группа A;1",
//                    "Сидоров;Группа A;0",
//                    "Кузнецова;Группа B;1",
//                    "Смирнова;Группа B;0",
//                    "Попов;Группа B;0",
//                    "Васильев;Группа C;0",
//                    "Николаева;Группа C;1",
//                    "Фёдоров;Группа C;0",
//                });
//            }

//            // 2. Считываем студентов: Имя;Группа;ХочетУчаствовать(0/1)
//            var students = File.ReadAllLines(studentsFile)
//                .Select(line => line.Split(';'))
//                .Select(p => new Student { Name = p[0], Group = p[1], WantsToParticipate = p[2] == "1" })
//                .ToList();

//            // 3. Пользователь создаёт мероприятие
//            Console.Write("Название мероприятия: ");
//            string eventName = Console.ReadLine();
//            Console.Write("Дата: ");
//            string eventDate = Console.ReadLine();
//            Console.Write("Всего участников: ");
//            int totalSlots = int.Parse(Console.ReadLine());
//            Console.Write("От каждой группы: ");
//            int perGroup = int.Parse(Console.ReadLine());

//            var groups = students.GroupBy(s => s.Group).ToList();
//            if (groups.Count < 2)
//            {
//                Console.WriteLine("Нужно как минимум 2 группы!");
//                return;
//            }

//            // 4. Розыгрыш
//            var picked = new List<Student>();
//            var rnd = new Random();

//            foreach (var g in groups)
//            {
//                // Сначала халявщики (не участвовали ни в одном из последних 3 мероприятий) + желающие
//                var candidates = g
//                    .OrderByDescending(s => s.WantsToParticipate)          // желающие вперёд
//                    .ThenBy(s => s.RecentEvents.Count)                     // меньше участий — выше шанс
//                    .ThenBy(_ => rnd.Next())
//                    .Take(perGroup)
//                    .ToList();

//                picked.AddRange(candidates);
//            }

//            // обрезаем до нужного количества
//            picked = picked.Take(totalSlots).ToList();

//            // 5. Формируем строку мероприятия
//            var sb = new System.Text.StringBuilder();
//            sb.AppendLine($"{DateTime.Now:yyyy-MM-dd HH:mm};{eventDate};{eventName}");
//            foreach (var s in picked)
//                sb.AppendLine($"  - {s.Name};{s.Group}");

//            // 6. Дозаписываем в файл мероприятий
//            File.AppendAllText(eventsFile, sb.ToString());

//            // 7. Обновляем историю у выбранных
//            foreach (var s in picked)
//            {
//                s.RecentEvents.Add(eventName);
//                if (s.RecentEvents.Count > 3)
//                    s.RecentEvents.RemoveAt(0);
//            }

//            Console.WriteLine("\n=== Результат розыгрыша ===");
//            Console.WriteLine(sb);
//            Console.WriteLine($"Записано в {eventsFile}");
//        }
//    }
//}
//задание 2
//using System;
//using System.Collections.Generic;

//namespace HobbyApp
//{
//    class Person
//    {
//        public string Name { get; set; }
//        public string Hobby { get; set; }
//        public string Reaction { get; set; }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            var people = new List<Person>
//            {
//                new Person { Name = "Аня",  Hobby = "сериалы",  Reaction = "«Ура! Скорее смотреть!»" },
//                new Person { Name = "Борис", Hobby = "концерты", Reaction = "«Беру билеты!»" },
//                new Person { Name = "Вика",  Hobby = "книги",    Reaction = "«Наконец-то продолжение!»" },
//            };

//            // список возможных событий
//            var possibleEvents = new List<string> { "новый сезон сериала", "концерт рок-группы", "выход новой книги" };

//            Console.WriteLine("Доступные события:");
//            for (int i = 0; i < possibleEvents.Count; i++)
//                Console.WriteLine($"{i + 1}. {possibleEvents[i]}");

//            Console.Write("Выберите номер события: ");
//            int choice = int.Parse(Console.ReadLine()) - 1;

//            if (choice < 0 || choice >= possibleEvents.Count)
//            {
//                Console.WriteLine("Неверный выбор.");
//                return;
//            }

//            string selectedEvent = possibleEvents[choice];
//            Console.WriteLine($"\nСобытие: {selectedEvent}\n");

//            bool any = false;
//            foreach (var p in people)
//            {
//                if (selectedEvent.Contains(p.Hobby.TrimEnd('ы')) || selectedEvent.Contains(p.Hobby))
//                {
//                    Console.WriteLine($"{p.Name} ({p.Hobby}) → {p.Reaction}");
//                    any = true;
//                }
//            }

//            if (!any)
//                Console.WriteLine("Никто не заинтересован в этом событии.");
//        }
//    }
//}