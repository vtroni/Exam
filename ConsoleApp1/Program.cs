using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;
// Власні інтерфейси
interface IPaymentCalculator
{
    decimal CalculatePayment(IEnumerable<SportsSection> sections);
}

interface IPrintable
{
    string GetInfo();
}

// Клас спортивної секції
class SportsSection : IEquatable<SportsSection>
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public SportsSection()
    {
        Name = "";
        Price = 0;
    }

    public SportsSection(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public bool Equals(SportsSection other)
    {
        if (other == null)
            return false;

        return Name.Equals(other.Name,
            StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return $"{Name} - {Price} грн";
    }
}

// Клас учня
class Student : IPaymentCalculator, IPrintable
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public List<string> SelectedSections { get; set; }

    public Student()
    {
        FirstName = "";
        LastName = "";
        SelectedSections = new List<string>();
    }

    public Student(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        SelectedSections = new List<string>();
    }

    public void AddSection(string sectionName)
    {
        if (!SelectedSections.Contains(sectionName))
            SelectedSections.Add(sectionName);
    }

    public decimal CalculatePayment(IEnumerable<SportsSection> sections)
    {
        return sections
            .Where(s => SelectedSections.Contains(s.Name))
            .Sum(s => s.Price);
    }

    public string GetInfo()
    {
        return $"{LastName} {FirstName}";
    }
}

// Клас спортивної школи
class SportsSchool : IPrintable
{
    public List<SportsSection> Sections { get; set; }
    public List<Student> Students { get; set; }

    public SportsSchool()
    {
        Sections = new List<SportsSection>();
        Students = new List<Student>();
    }

    public SportsSchool(List<SportsSection> sections,
                        List<Student> students)
    {
        Sections = sections;
        Students = students;
    }

    public void AddSection(SportsSection section)
    {
        if (!Sections.Contains(section))
            Sections.Add(section);
    }

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public List<Student> FindStudents(string surname)
    {
        return Students
            .Where(s => s.LastName.Equals(
                surname, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public decimal CalculateTotalIncome()
    {
        return Students.Sum(s => s.CalculatePayment(Sections));
    }

    public string GetInfo()
    {
        return $"Кількість секцій: {Sections.Count}\n" +
               $"Кількість учнів: {Students.Count}";
    }
}

// Головний клас програми
class Program
{
    static string sectionsFile = "sections.json";
    static string studentsFile = "students.json";

    static JsonSerializerOptions options =
        new JsonSerializerOptions { WriteIndented = true };

    static SportsSchool school = new SportsSchool();

    static void LoadData()
    {
        if (File.Exists(sectionsFile))
        {
            try
            {
                school.Sections =
                    JsonSerializer.Deserialize<List<SportsSection>>(
                        File.ReadAllText(sectionsFile))
                    ?? new List<SportsSection>();
            }
            catch
            {
                Console.WriteLine("Помилка завантаження секцій.");
            }
        }

        if (File.Exists(studentsFile))
        {
            try
            {
                school.Students =
                    JsonSerializer.Deserialize<List<Student>>(
                        File.ReadAllText(studentsFile))
                    ?? new List<Student>();
            }
            catch
            {
                Console.WriteLine("Помилка завантаження учнів.");
            }
        }
    }

    static void SaveData()
    {
        File.WriteAllText(sectionsFile,
            JsonSerializer.Serialize(school.Sections, options));

        File.WriteAllText(studentsFile,
            JsonSerializer.Serialize(school.Students, options));
    }

    static string ReadText(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine() ?? "";
        }
        while (string.IsNullOrWhiteSpace(value));

        return value.Trim();
    }

    static decimal ReadPrice()
    {
        decimal price;

        while (true)
        {
            Console.Write("Введіть вартість секції: ");

            if (decimal.TryParse(Console.ReadLine(), out price)
                && price > 0)
                return price;

            Console.WriteLine("Некоректна вартість!");
        }
    }

    static void AddSection()
    {
        string name = ReadText("Назва секції: ");

        if (school.Sections.Any(s =>
            s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Така секція вже існує!");
            return;
        }

        decimal price = ReadPrice();

        school.AddSection(new SportsSection(name, price));

        SaveData();

        Console.WriteLine("Секцію успішно додано!");
    }

    static void ShowSections()
    {
        Console.WriteLine("\n--- СПОРТИВНІ СЕКЦІЇ ---");

        if (school.Sections.Count == 0)
        {
            Console.WriteLine("Секцій поки немає.");
            return;
        }

        for (int i = 0; i < school.Sections.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {school.Sections[i]}");
        }
    }

    static void RegisterStudent()
    {
        if (school.Sections.Count == 0)
        {
            Console.WriteLine("Спочатку додайте спортивні секції!");
            return;
        }

        string firstName = ReadText("Ім'я учня: ");
        string lastName = ReadText("Прізвище учня: ");

        Student student = new Student(firstName, lastName);

        ShowSections();

        Console.WriteLine("\nОберіть секції за номерами.");
        Console.WriteLine("Введіть 0 для завершення вибору.");

        while (true)
        {
            Console.Write("Номер секції: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Введіть число!");
                continue;
            }

            if (choice == 0)
                break;

            if (choice < 1 || choice > school.Sections.Count)
            {
                Console.WriteLine("Неправильний номер секції!");
                continue;
            }

            student.AddSection(
                school.Sections[choice - 1].Name);

            Console.WriteLine("Секцію додано!");
        }

        if (student.SelectedSections.Count == 0)
        {
            Console.WriteLine("Учень не обрав жодної секції.");
            return;
        }

        school.AddStudent(student);

        SaveData();

        Console.WriteLine("Учня успішно зареєстровано!");
    }

    static void ShowStudents()
    {
        Console.WriteLine("\n--- СПИСОК УЧНІВ ---");

        if (school.Students.Count == 0)
        {
            Console.WriteLine("Учнів поки немає.");
            return;
        }

        foreach (Student student in school.Students)
        {
            Console.WriteLine("\n" + student.GetInfo());

            Console.WriteLine("Секції: " +
                string.Join(", ", student.SelectedSections));
        }
    }

    static void ShowPayment()
    {
        string surname = ReadText("Введіть прізвище учня: ");

        List<Student> found = school.FindStudents(surname);

        if (found.Count == 0)
        {
            Console.WriteLine("Учня не знайдено.");
            return;
        }

        foreach (Student student in found)
        {
            decimal payment =
                student.CalculatePayment(school.Sections);

            Console.WriteLine($"\nУчень: {student.GetInfo()}");
            Console.WriteLine($"Сума оплати: {payment} грн");
        }
    }

    static void ShowIncome()
    {
        decimal income = school.CalculateTotalIncome();

        Console.WriteLine(
            $"\nЗагальний дохід школи: {income} грн");
    }

    static void Main()
    {
        LoadData();

        while (true)
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       СПОРТИВНА ШКОЛА");
            Console.WriteLine("================================");
            Console.WriteLine("1. Додати спортивну секцію");
            Console.WriteLine("2. Переглянути список секцій");
            Console.WriteLine("3. Зареєструвати учня");
            Console.WriteLine("4. Переглянути список учнів");
            Console.WriteLine("5. Розрахувати оплату учня");
            Console.WriteLine("6. Загальний дохід школи");
            Console.WriteLine("7. Інформація про школу");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("================================");

            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddSection();
                    break;

                case "2":
                    ShowSections();
                    break;

                case "3":
                    RegisterStudent();
                    break;

                case "4":
                    ShowStudents();
                    break;

                case "5":
                    ShowPayment();
                    break;

                case "6":
                    ShowIncome();
                    break;

                case "7":
                    Console.WriteLine(school.GetInfo());
                    break;

                case "0":
                    SaveData();
                    Console.WriteLine("Дані збережено. До побачення!");
                    return;

                default:
                    Console.WriteLine("Невірний пункт меню!");
                    break;
            }
        }
    }
}