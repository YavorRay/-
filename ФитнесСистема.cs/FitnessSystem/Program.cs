using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    
    private static readonly Dictionary<string, int> clientAges =
        new(StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> clientSubscriptions =
        new(StringComparer.OrdinalIgnoreCase);

    
    private static readonly Dictionary<string, List<string>> trainingPrograms =
        new(StringComparer.OrdinalIgnoreCase);

    
    private static readonly Dictionary<string, string> clientPrograms =
        new(StringComparer.OrdinalIgnoreCase);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        LoadSampleData();

        bool isRunning = true;

        while (isRunning)
        {
            ShowMenu();
            Console.Write("Изберете опция: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddClient();
                    break;
                case "2":
                    DeleteClient();
                    break;
                case "3":
                    ShowClients();
                    break;
                case "4":
                    AddTrainingProgram();
                    break;
                case "5":
                    DeleteTrainingProgram();
                    break;
                case "6":
                    ShowTrainingPrograms();
                    break;
                case "7":
                    AssignProgramToClient();
                    break;
                case "8":
                    ShowClientPrograms();
                    break;
                case "0":
                    isRunning = false;
                    Console.WriteLine("Програмата приключи.");
                    break;
                default:
                    Console.WriteLine("Невалиден избор. Опитайте отново.");
                    break;
            }

            if (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("Натиснете Enter, за да продължите...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("========== ФИТНЕС СИСТЕМА ==========");
        Console.WriteLine("1. Добавяне на клиент");
        Console.WriteLine("2. Изтриване на клиент");
        Console.WriteLine("3. Показване на всички клиенти");
        Console.WriteLine("4. Добавяне на тренировъчна програма");
        Console.WriteLine("5. Изтриване на тренировъчна програма");
        Console.WriteLine("6. Показване на всички програми");
        Console.WriteLine("7. Записване на клиент към програма");
        Console.WriteLine("8. Показване на клиентите и техните програми");
        Console.WriteLine("0. Изход");
        Console.WriteLine("====================================");
    }

    private static void LoadSampleData()
    {
        
        clientAges["Иван"] = 22;
        clientAges["Мария"] = 25;
        clientAges["Георги"] = 19;
        clientAges["Елена"] = 31;
        clientAges["Петър"] = 28;

        clientSubscriptions["Иван"] = "Месечен";
        clientSubscriptions["Мария"] = "Годишен";
        clientSubscriptions["Георги"] = "Месечен";
        clientSubscriptions["Елена"] = "Годишен";
        clientSubscriptions["Петър"] = "Месечен";

        
        trainingPrograms["Начинаещи"] = new List<string>
        {
            "Клекове", "Лицеви опори", "Планк"
        };

        trainingPrograms["Отслабване"] = new List<string>
        {
            "Бягане", "Велоергометър", "Скачане на въже"
        };

        trainingPrograms["Мускулна маса"] = new List<string>
        {
            "Лежанка", "Набирания", "Раменни преси"
        };

        trainingPrograms["Кардио"] = new List<string>
        {
            "Бягане", "Колоездене", "Степер"
        };

        trainingPrograms["Гъвкавост"] = new List<string>
        {
            "Йога", "Разтягане", "Пилатес"
        };

        
        clientPrograms["Иван"] = "Мускулна маса";
        clientPrograms["Мария"] = "Отслабване";
        clientPrograms["Георги"] = "Начинаещи";
        clientPrograms["Елена"] = "Гъвкавост";
        clientPrograms["Петър"] = "Кардио";
    }

    private static void AddClient()
    {
        Console.WriteLine("--- Добавяне на клиент ---");
        string name = ReadRequiredText("Име на клиента: ");

        if (clientAges.ContainsKey(name))
        {
            Console.WriteLine("Вече има клиент с това име.");
            return;
        }

        int age = ReadInteger("Възраст: ", 14, 120);

        Console.Write("Абонамент (Месечен/Годишен): ");
        string subscription = ReadSubscription();

        clientAges[name] = age;
        clientSubscriptions[name] = subscription;

        Console.WriteLine("Клиентът е добавен успешно.");
    }

    private static void DeleteClient()
    {
        Console.WriteLine("--- Изтриване на клиент ---");
        string name = ReadRequiredText("Име на клиента: ");

        if (!clientAges.ContainsKey(name))
        {
            Console.WriteLine("Не съществува клиент с това име.");
            return;
        }

        clientAges.Remove(name);
        clientSubscriptions.Remove(name);
        clientPrograms.Remove(name);

        Console.WriteLine("Клиентът е изтрит успешно.");
    }

    private static void ShowClients()
    {
        Console.WriteLine("--- Списък с клиенти ---");

        if (clientAges.Count == 0)
        {
            Console.WriteLine("Няма добавени клиенти.");
            return;
        }

        foreach (var client in clientAges.OrderBy(c => c.Key))
        {
            string program = clientPrograms.TryGetValue(client.Key, out string? assignedProgram)
                ? assignedProgram
                : "Няма записана програма";

            Console.WriteLine(
                $"Име: {client.Key} | Възраст: {client.Value} | " +
                $"Абонамент: {clientSubscriptions[client.Key]} | Програма: {program}");
        }
    }

    private static void AddTrainingProgram()
    {
        Console.WriteLine("--- Добавяне на тренировъчна програма ---");
        string programName = ReadRequiredText("Име на програмата: ");

        if (trainingPrograms.ContainsKey(programName))
        {
            Console.WriteLine("Вече съществува програма с това име.");
            return;
        }

        int exerciseCount = ReadInteger("Брой упражнения: ", 1, 100);
        List<string> exercises = new();

        for (int i = 1; i <= exerciseCount; i++)
        {
            string exercise = ReadRequiredText($"Упражнение {i}: ");

            while (exercises.Any(e => e.Equals(exercise, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Това упражнение вече е добавено в програмата.");
                exercise = ReadRequiredText($"Въведете друго упражнение {i}: ");
            }

            exercises.Add(exercise);
        }

        trainingPrograms[programName] = exercises;
        Console.WriteLine("Тренировъчната програма е добавена успешно.");
    }

    private static void DeleteTrainingProgram()
    {
        Console.WriteLine("--- Изтриване на тренировъчна програма ---");
        string programName = ReadRequiredText("Име на програмата: ");

        if (!trainingPrograms.Remove(programName))
        {
            Console.WriteLine("Не съществува програма с това име.");
            return;
        }

        
        List<string> clientsToUpdate = clientPrograms
            .Where(pair => pair.Value.Equals(programName, StringComparison.OrdinalIgnoreCase))
            .Select(pair => pair.Key)
            .ToList();

        foreach (string clientName in clientsToUpdate)
        {
            clientPrograms.Remove(clientName);
        }

        Console.WriteLine("Програмата е изтрита. Записванията към нея също са премахнати.");
    }

    private static void ShowTrainingPrograms()
    {
        Console.WriteLine("--- Тренировъчни програми ---");

        if (trainingPrograms.Count == 0)
        {
            Console.WriteLine("Няма добавени тренировъчни програми.");
            return;
        }

        foreach (var program in trainingPrograms.OrderBy(p => p.Key))
        {
            Console.WriteLine($"\nПрограма: {program.Key}");
            Console.WriteLine("Упражнения:");

            for (int i = 0; i < program.Value.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {program.Value[i]}");
            }
        }
    }

    private static void AssignProgramToClient()
    {
        Console.WriteLine("--- Записване на клиент към програма ---");

        if (clientAges.Count == 0)
        {
            Console.WriteLine("Няма регистрирани клиенти.");
            return;
        }

        if (trainingPrograms.Count == 0)
        {
            Console.WriteLine("Няма налични тренировъчни програми.");
            return;
        }

        string clientName = ReadRequiredText("Име на клиента: ");

        if (!clientAges.ContainsKey(clientName))
        {
            Console.WriteLine("Такъв клиент не съществува.");
            return;
        }

        string programName = ReadRequiredText("Име на тренировъчната програма: ");

        if (!trainingPrograms.ContainsKey(programName))
        {
            Console.WriteLine("Такава тренировъчна програма не съществува.");
            return;
        }

        clientPrograms[clientName] = programName;
        Console.WriteLine($"{clientName} е записан/а към програмата „{programName}“.");
    }

    private static void ShowClientPrograms()
    {
        Console.WriteLine("--- Клиенти и техните програми ---");

        if (clientAges.Count == 0)
        {
            Console.WriteLine("Няма регистрирани клиенти.");
            return;
        }

        foreach (var client in clientAges.OrderBy(c => c.Key))
        {
            if (clientPrograms.TryGetValue(client.Key, out string? programName))
            {
                Console.WriteLine($"{client.Key} -> {programName}");
            }
            else
            {
                Console.WriteLine($"{client.Key} -> Няма записана програма");
            }
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Полето не може да бъде празно.");
        }
    }

    private static int ReadInteger(string prompt, int minValue, int maxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int number) &&
                number >= minValue && number <= maxValue)
            {
                return number;
            }

            Console.WriteLine($"Въведете цяло число от {minValue} до {maxValue}.");
        }
    }

    private static string ReadSubscription()
    {
        while (true)
        {
            string subscription = (Console.ReadLine() ?? "").Trim();

            if (subscription.Equals("Месечен", StringComparison.OrdinalIgnoreCase))
                return "Месечен";

            if (subscription.Equals("Годишен", StringComparison.OrdinalIgnoreCase))
                return "Годишен";

            Console.Write("Моля, въведете „Месечен“ или „Годишен“: ");
        }
    }
}
