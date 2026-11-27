Dictionary<string, string> msg = getlang();
string baseWord = GetBaseWord(msg);
PlayGame(baseWord, msg);

static Dictionary<string, string> getlang()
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
        ["vved"]= "введите слово от 8 до 30 букв",
        ["slv"] = "Слово подходит. Начинаем игру",
        ["osh"] ="Слово не подходит по размеру или это вообще не слово",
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
        ["vved"] = "Enter a word from 8 to 30 letters",
        ["slv"] = "The word is valid. Let's start the game",
        ["osh"] = "The word doesn't fit the length or isn't a valid word",
        ["time"] = "time is up, click enter to complete"
    };
    while (true)
    {
        Console.Write("en/рус\n");
        string? choice = Console.ReadLine()?.Trim().ToLower();
        if (choice == "en") return en;
        if (choice == "рус") return ru;
        Console.WriteLine("Введите 'рус' или 'en' / Enter 'рус' or 'en' ");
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
HashSet<string> usewords = new HashSet<string>{baseWord};
bool isPlayer1Turn = true; 
    while (true)
    {
        string currentPlayer = isPlayer1Turn ? msg["pl1"] : msg["pl2"];
        string winner = isPlayer1Turn ?  msg["pl2"] : msg["pl1"];
        Console.WriteLine(string.Format(msg["ish"], currentPlayer));
        bool isTimeUp=false;
        using var timer = new System.Timers.Timer(20000);
        timer.AutoReset = false;
        timer.Elapsed += (a, b) =>
        {
            isTimeUp = true;
            Console.WriteLine(msg["time"]);
        };
        
        timer.Start();
        string? word = Console.ReadLine()?.Trim().ToLower();
        timer.Stop();

        if (isTimeUp)
        {
            Console.WriteLine(string.Format(msg["sdl"],currentPlayer, winner));
            break;
        }

        if (string.IsNullOrEmpty(word))
        {
            Console.WriteLine(string.Format(msg["sdl"],currentPlayer,winner));
            break;
        }
        
        if (!CanFormWord(baseWord, word) || !word.All(char.IsLetter)) 
        {
            Console.WriteLine(msg["cht"]);
            continue;
        }
        if (!usewords.Add(word))
        {
            Console.WriteLine(msg["tak"]);
            continue;
        }
        Console.WriteLine(msg["otv"]);
        isPlayer1Turn= !isPlayer1Turn;
    }
}

static bool IsValidBaseWord(string? baseWord)
{
    return !string.IsNullOrEmpty(baseWord)
           && baseWord.Length <=30
           && baseWord.Length >= 8
           && baseWord.All(char.IsLetter);
}

static string GetBaseWord(Dictionary<string, string> msg)
{
    while (true) 
    { 
        Console.WriteLine(msg["vved"]);
        string? baseWord = Console.ReadLine()?.Trim().ToLower();
        
        if (IsValidBaseWord(baseWord))
        {
            Console.WriteLine(msg["slv"]);
            return baseWord;
        }
        Console.WriteLine(msg["osh"]);

    } 
}

