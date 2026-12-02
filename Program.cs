const int MinWordLength = 8;
const int MaxWordLength = 30;
const int TimeLimit = 20000;
const string LangRu = "рус";
const string LangEn = "en";

Dictionary<string, string> msg = GetLang();
string baseWord = GetBaseWord(msg);
PlayGame(baseWord, msg);

static void ShowMessage(string massage)
{
    Console.WriteLine(massage);
}

static string? ReadInput()
{
    return Console.ReadLine()?.Trim().ToLower();
}

static Dictionary<string, string> GetLang()
{
    var ru = new Dictionary<string, string>
    {
        ["pl1"] = "Игрок 1",
        ["pl2"] = "Игрок 2",
        ["ish"] = "{0},введите слово из букв исходного слова или нажмите Enter чтобы сдаться",
        ["sdl"] = "{0} сдался, победил {1}",
        ["cht"] = "что-то пошло не так, скорее всего это не слово",
        ["tak"] = "такое слово уже есть",
        ["otv"] = "Слово принято",
        ["vved"] = $"введите слово от {MinWordLength} до {MaxWordLength} букв",
        ["slv"] = "Слово подходит. Начинаем игру",
        ["osh"] = "Слово не подходит по размеру или это вообще не слово",
        ["time"] = "время вышло,нажмите enter для завершения"
    };
    var en = new Dictionary<string, string>
    {
        ["pl1"] = "Player 1",
        ["pl2"] = "Player 2",
        ["ish"] = "{0}, enter a word made from the letters of the base word or press Enter to surrender",
        ["sdl"] = "{0} surrendered, {1} wins",
        ["cht"] = "Something went wrong, most likely it's not a valid word",
        ["tak"] = "This word has already been used",
        ["otv"] = "Word accepted",
        ["vved"] = $"Enter a word from {MinWordLength} to {MaxWordLength} letters",
        ["slv"] = "The word is valid. Let's start the game",
        ["osh"] = "The word doesn't fit the length or isn't a valid word",
        ["time"] = "time is up, click enter to complete"
    };
    while (true)
    {
        ShowMessage($"{LangEn}/{LangRu}");
        string? choice = ReadInput();
        if (choice == LangEn) return en;
        if (choice == LangRu) return ru;
        ShowMessage($"Введите '{LangRu}' или '{LangEn}' / Enter '{LangRu}' or '{LangEn}'");
    }
}

//проверки букв исходного и нового слова
static bool CanFormWord(string baseWord, string word)
{
    if (string.IsNullOrEmpty(word) || word.Length > baseWord.Length)
    {
        return false;
    }

    return word.All(letter => word.Count(c => c == letter) <= baseWord.Count(c => c == letter));
}

static void PlayGame(string baseWord, Dictionary<string, string> msg)
{
//хранение
    HashSet<string> usedWords = new HashSet<string> { baseWord };
    bool isPlayer1Turn = true;
    while (true)
    {
        string currentPlayer = isPlayer1Turn ? msg["pl1"] : msg["pl2"];
        string winner = isPlayer1Turn ? msg["pl2"] : msg["pl1"];
        ShowMessage(string.Format(msg["ish"], currentPlayer));
        bool isTimeUp = false;
        using var timer = new System.Timers.Timer(TimeLimit);
        timer.AutoReset = false;
        timer.Elapsed += (a, b) =>
        {
            isTimeUp = true;
            ShowMessage(msg["time"]);
        };

        timer.Start();
        string? word = ReadInput();
        timer.Stop();

        if (isTimeUp)
        {
            ShowMessage(string.Format(msg["sdl"], currentPlayer, winner));
            break;
        }

        if (string.IsNullOrEmpty(word))
        {
            ShowMessage(string.Format(msg["sdl"], currentPlayer, winner));
            break;
        }

        if (!CanFormWord(baseWord, word) || !word.All(char.IsLetter))
        {
            ShowMessage(msg["cht"]);
            continue;
        }

        if (!usedWords.Add(word))
        {
            ShowMessage(msg["tak"]);
            continue;
        }

        ShowMessage(msg["otv"]);
        isPlayer1Turn = !isPlayer1Turn;
    }
}

static bool IsValidBaseWord(string? baseWord)
{
    return !string.IsNullOrEmpty(baseWord)
           && baseWord.Length <= MaxWordLength
           && baseWord.Length >= MinWordLength
           && baseWord.All(char.IsLetter);
}

static string GetBaseWord(Dictionary<string, string> msg)
{
    while (true)
    {
        ShowMessage(msg["vved"]);
        string? baseWord = ReadInput();

        if (IsValidBaseWord(baseWord))
        {
            ShowMessage(msg["slv"]);
            return baseWord;
        }

        ShowMessage(msg["osh"]);
    }
}
