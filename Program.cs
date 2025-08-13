using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class DictionaryEntry
{
    public string Word { get; set; }
    public List<string> Translations { get; set; } = new List<string>();
}

public class LanguageDictionary
{
    public string Name { get; set; }
    public List<DictionaryEntry> Entries { get; set; } = new List<DictionaryEntry>();

    public void AddWord(string word, List<string> translations)
    {
        if (Entries.Exists(e => e.Word == word))
        {
            Console.WriteLine("Слово вже існує.");
            return;
        }
        Entries.Add(new DictionaryEntry { Word = word, Translations = translations });
        Console.WriteLine("Слово додано!");
    }

    public void ReplaceWord(string oldWord, string newWord)
    {
        var entry = Entries.Find(e => e.Word == oldWord);
        if (entry != null)
        {
            entry.Word = newWord;
            Console.WriteLine("Слово замінено!");
        }
        else Console.WriteLine("Слово не знайдено.");
    }

    public void ReplaceTranslation(string word, string oldTranslation, string newTranslation)
    {
        var entry = Entries.Find(e => e.Word == word);
        if (entry != null && entry.Translations.Contains(oldTranslation))
        {
            int index = entry.Translations.IndexOf(oldTranslation);
            entry.Translations[index] = newTranslation;
            Console.WriteLine("Переклад замінено!");
        }
        else Console.WriteLine("Переклад не знайдено.");
    }

    public void DeleteWord(string word)
    {
        var entry = Entries.Find(e => e.Word == word);
        if (entry != null)
        {
            Entries.Remove(entry);
            Console.WriteLine("Слово видалено!");
        }
        else Console.WriteLine("Слово не знайдено.");
    }

    public void DeleteTranslation(string word, string translation)
    {
        var entry = Entries.Find(e => e.Word == word);
        if (entry != null && entry.Translations.Contains(translation))
        {
            if (entry.Translations.Count > 1)
            {
                entry.Translations.Remove(translation);
                Console.WriteLine("Переклад видалено!");
            }
            else
            {
                Console.WriteLine("Не можна видалити останній переклад.");
            }
        }
        else Console.WriteLine("Переклад не знайдено.");
    }

    public void FindTranslation(string word)
    {
        var entry = Entries.Find(e => e.Word == word);
        if (entry != null)
        {
            Console.WriteLine($"Переклади слова '{word}': {string.Join(", ", entry.Translations)}");
        }
        else Console.WriteLine("Слово не знайдено.");
    }

    public void ExportWord(string word, string filePath)
    {
        var entry = Entries.Find(e => e.Word == word);
        if (entry != null)
        {
            File.WriteAllText(filePath, $"Слово: {entry.Word}\nПереклади: {string.Join(", ", entry.Translations)}");
            Console.WriteLine($"Слово експортовано у файл {filePath}");
        }
        else Console.WriteLine("Слово не знайдено.");
    }
}

public class DictionaryManager
{
    private const string DataFolder = "Dictionaries";

    public DictionaryManager()
    {
        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);
    }

    public void Save(LanguageDictionary dict)
    {
        string path = Path.Combine(DataFolder, dict.Name + ".json");
        string json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public LanguageDictionary Load(string name)
    {
        string path = Path.Combine(DataFolder, name + ".json");
        if (!File.Exists(path)) return null;
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<LanguageDictionary>(json);
    }

    public List<string> GetAllDictionaries()
    {
        var files = Directory.GetFiles(DataFolder, "*.json");
        var names = new List<string>();
        foreach (var file in files)
            names.Add(Path.GetFileNameWithoutExtension(file));
        return names;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        var manager = new DictionaryManager();

        while (true)
        {
            Console.WriteLine("\n=== Головне меню ===");
            Console.WriteLine("1. Створити новий словник");
            Console.WriteLine("2. Вибрати існуючий словник");
            Console.WriteLine("3. Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введіть назву словника (наприклад: Англо-українській): ");
                string name = Console.ReadLine();
                var dict = new LanguageDictionary { Name = name };
                manager.Save(dict);
                Console.WriteLine("Словник створено!");
            }
            else if (choice == "2")
            {
                var dicts = manager.GetAllDictionaries();
                if (dicts.Count == 0)
                {
                    Console.WriteLine("Немає словників.");
                    continue;
                }

                Console.WriteLine("Доступні словники:");
                for (int i = 0; i < dicts.Count; i++)
                    Console.WriteLine($"{i + 1}. {dicts[i]}");

                Console.Write("Виберіть словник: ");
                if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= dicts.Count)
                {
                    var dict = manager.Load(dicts[index - 1]);
                    SubMenu(dict, manager);
                }
            }
            else if (choice == "3") break;
        }
    }

    static void SubMenu(LanguageDictionary dict, DictionaryManager manager)
    {
        while (true)
        {
            Console.WriteLine($"\n=== Меню словника: {dict.Name} ===");
            Console.WriteLine("1. Додати слово");
            Console.WriteLine("2. Замінити слово");
            Console.WriteLine("3. Замінити переклад");
            Console.WriteLine("4. Видалити слово");
            Console.WriteLine("5. Видалити переклад");
            Console.WriteLine("6. Знайти переклад");
            Console.WriteLine("7. Експортувати слово");
            Console.WriteLine("8. Повернутись до головного меню");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введіть слово: ");
                string word = Console.ReadLine();
                Console.Write("Введіть переклади через кому: ");
                var translations = new List<string>(Console.ReadLine().Split(','));
                dict.AddWord(word, translations);
            }
            else if (choice == "2")
            {
                Console.Write("Старе слово: ");
                string oldWord = Console.ReadLine();
                Console.Write("Нове слово: ");
                string newWord = Console.ReadLine();
                dict.ReplaceWord(oldWord, newWord);
            }
            else if (choice == "3")
            {
                Console.Write("Слово: ");
                string word = Console.ReadLine();
                Console.Write("Старий переклад: ");
                string oldTr = Console.ReadLine();
                Console.Write("Новий переклад: ");
                string newTr = Console.ReadLine();
                dict.ReplaceTranslation(word, oldTr, newTr);
            }
            else if (choice == "4")
            {
                Console.Write("Слово для видалення: ");
                string word = Console.ReadLine();
                dict.DeleteWord(word);
            }
            else if (choice == "5")
            {
                Console.Write("Слово: ");
                string word = Console.ReadLine();
                Console.Write("Переклад для видалення: ");
                string tr = Console.ReadLine();
                dict.DeleteTranslation(word, tr);
            }
            else if (choice == "6")
            {
                Console.Write("Слово: ");
                string word = Console.ReadLine();
                dict.FindTranslation(word);
            }
            else if (choice == "7")
            {
                Console.Write("Слово: ");
                string word = Console.ReadLine();
                Console.Write("Файл для експорту (наприклад word.txt): ");
                string file = Console.ReadLine();
                dict.ExportWord(word, file);
            }
            else if (choice == "8") break;

            manager.Save(dict);
        }
    }
}

