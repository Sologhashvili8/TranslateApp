using System.Text;


Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding  = Encoding.UTF8;

var app = new TranslatorApp();
app.Run();


// კლასები 

class WordEntry
{
    public string Source      { get; }
    public string Translation { get; }

    public WordEntry(string source, string translation)
    {
        Source      = source.Trim();
        Translation = translation.Trim();
    }


    public override string ToString() => $"{Source}={Translation}";
}



class WordDictionary
{
    private readonly string        _filePath;
    private readonly List<WordEntry> _entries = new();

    public int Count => _entries.Count;

    public WordDictionary(string filePath)
    {
        _filePath = filePath;
        Load();
    }


    private void Load()
    {
        _entries.Clear();
        if (!File.Exists(_filePath)) return;

        foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            
            int sep = line.IndexOf('=');
            if (sep < 1) continue;

            string src  = line[..sep].Trim();
            string trns = line[(sep + 1)..].Trim();
            if (src.Length > 0 && trns.Length > 0)
                _entries.Add(new WordEntry(src, trns));
        }
    }


    private void Save()
    {
        File.WriteAllLines(_filePath,
            _entries.Select(e => e.ToString()),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }


    public string? FindTranslation(string source) =>
        _entries.FirstOrDefault(e =>
            e.Source.Equals(source, StringComparison.OrdinalIgnoreCase))
        ?.Translation;


    public string? FindSource(string translation) =>
        _entries.FirstOrDefault(e =>
            e.Translation.Equals(translation, StringComparison.OrdinalIgnoreCase))
        ?.Source;

    public void AddEntry(string source, string translation)
    {
        _entries.Add(new WordEntry(source, translation));
        Save();
    }
}

 

class Translator
{
    private readonly string _dictDir;

    
    private static readonly (string file, bool reverse, string label)[] Pairs =
    {
        ("dict_ka_en.txt", false, "ქართული  →  ინგლისური"),
        ("dict_ka_ru.txt", false, "ქართული  →  რუსული"),
        ("dict_ka_en.txt", true,  "ინგლისური →  ქართული"),
        ("dict_ka_ru.txt", true,  "რუსული    →  ქართული"),
    };

    public Translator(string dictDir)
    {
        _dictDir = dictDir;
        Directory.CreateDirectory(dictDir);
        SeedDefaultDictionaries();
    }


    private void SeedDefaultDictionaries()
    {
        var kaEn = Path.Combine(_dictDir, "dict_ka_en.txt");
        if (!File.Exists(kaEn))
            WriteLines(kaEn, new[]
            {
                "გამარჯობა=hello",        "ნახვამდის=goodbye",
                "მადლობა=thank you",      "კი=yes",
                "არა=no",                 "სახლი=house",
                "წყალი=water",            "პური=bread",
                "კარგი=good",             "ცუდი=bad",
                "სიყვარული=love",         "მეგობარი=friend",
                "სკოლა=school",           "წიგნი=book",
                "კომპიუტერი=computer",    "ენა=language",
                "თარგმანი=translation",   "სიტყვა=word",
            });

        var kaRu = Path.Combine(_dictDir, "dict_ka_ru.txt");
        if (!File.Exists(kaRu))
            WriteLines(kaRu, new[]
            {
                "გამარჯობა=привет",       "ნახვამდის=до свидания",
                "მადლობა=спасибо",        "კი=да",
                "არა=нет",                "სახლი=дом",
                "წყალი=вода",             "პური=хлеб",
                "კარგი=хорошо",           "ცუდი=плохо",
                "სიყვარული=любовь",       "მეგობარი=друг",
                "სკოლა=школа",            "წიგნი=книга",
                "კომპიუტერი=компьютер",   "ენა=язык",
                "თარგმანი=перевод",       "სიტყვა=слово",
            });
    }

 
    private static void WriteLines(string path, string[] lines) =>
        File.WriteAllLines(path, lines,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));


    public string[] PairLabels() =>
        Pairs.Select(p => p.label).ToArray();


    public (string? result, WordDictionary dict, bool isReverse)
        Translate(int pairIndex, string word)
    {
        var (file, reverse, _) = Pairs[pairIndex];
        var dict   = new WordDictionary(Path.Combine(_dictDir, file));
        var result = reverse ? dict.FindSource(word) : dict.FindTranslation(word);
        return (result, dict, reverse);
    }
}



class TranslatorApp
{
    private readonly Translator _translator;

    public TranslatorApp()
    {
        
        string dir = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "dictionaries");
        _translator = new Translator(dir);
    }

 
    public void Run()
    {
        PrintBanner();

        while (true)
        {
            PrintDivider();
            Console.WriteLine("  ᲛᲗᲐᲕᲐᲠᲘ ᲛᲔᲜᲘᲣ");
            PrintDivider();

            string[] labels = _translator.PairLabels();
            for (int i = 0; i < labels.Length; i++)
                Console.WriteLine($"  {i + 1}. {labels[i]}");
            Console.WriteLine("  0. გასვლა");
            Console.WriteLine();

            int choice = ReadInt("არჩევანი: ", 0, labels.Length);
            if (choice == 0) break;

            TranslationSession(choice - 1, labels[choice - 1]);
        }

        SetColor(ConsoleColor.Cyan);
        Console.WriteLine("\n  ნახვამდის! გმადლობთ გამოყენებისთვის.");
        Console.ResetColor();
    }

   
    private void TranslationSession(int pairIndex, string pairLabel)
    {
        Console.WriteLine($"\n  [{pairLabel}]");
        Console.WriteLine("  (დასაბრუნებლად ჩაწერეთ 'უკან')\n");

        while (true)
        {
            Console.Write("  სიტყვა/ფრაზა: ");
            string? input = Console.ReadLine()?.Trim();

            
            if (string.IsNullOrWhiteSpace(input)) continue;

            
            if (input.Equals("უკან", StringComparison.OrdinalIgnoreCase)) break;

            var (result, dict, isReverse) = _translator.Translate(pairIndex, input);

            if (result is not null)
            {
                SetColor(ConsoleColor.Green);
                Console.WriteLine($"  ➜  {result}");
                Console.ResetColor();
            }
            else
            {
                PrintError($"  '{input}' ლექსიკონში ვერ მოიძებნა.");
                OfferToAdd(input, dict, isReverse);
            }

            Console.WriteLine();
        }
    }

    
    private void OfferToAdd(string word, WordDictionary dict, bool isReverse)
    {
        Console.Write("  გსურთ თარგმანის დამატება ლექსიკონში? (კი / არა): ");
        string? ans = Console.ReadLine()?.Trim();

        
        if (!IsYes(ans)) return;

        Console.Write("  შეიყვანეთ თარგმანი: ");
        string? translation = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(translation))
        {
            PrintError("  თარგმანი ვერ იქნა შეყვანილი.");
            return;
        }

        
        if (isReverse)
            dict.AddEntry(translation, word);
        else
            dict.AddEntry(word, translation);

        SetColor(ConsoleColor.Cyan);
        Console.WriteLine("  სიტყვა წარმატებით დაემატა ლექსიკონს!");
        Console.ResetColor();
    }

    
    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"  {prompt}");
            string? raw = Console.ReadLine()?.Trim();
            if (int.TryParse(raw, out int val) && val >= min && val <= max)
                return val;
            PrintError($"  გთხოვთ შეიყვანოთ {min}–{max} შორის რიცხვი!");
        }
    }

    
    private static bool IsYes(string? input) =>
        input is not null &&
        (input.Equals("კი",  StringComparison.OrdinalIgnoreCase) ||
         input.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
         input.Equals("y",   StringComparison.OrdinalIgnoreCase));

    private static void SetColor(ConsoleColor color) =>
        Console.ForegroundColor = color;

    private static void PrintError(string msg)
    {
        SetColor(ConsoleColor.Red);
        Console.WriteLine(msg);
        Console.ResetColor();
    }

    private static void PrintDivider() =>
        Console.WriteLine("  ==============================");

    private static void PrintBanner()
    {
        SetColor(ConsoleColor.Cyan);
        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════╗");
        Console.WriteLine("  ║        t r a n s l a t e     ║");
        Console.WriteLine("  ║    C# Console Translator     ║");
        Console.WriteLine("  ╚══════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }
}
