namespace game1;

public class Localization
{
    private const string LangRu = "рус";
    private const string LangEn = "en";

    private readonly Dictionary<string, string> _ru = new()
    {
        ["pl1"] = "Игрок 1",
        ["pl2"] = "Игрок 2",
        ["name1"] = "ведите имя первого игрока:",
        ["name2"] = "введите имя второго игрока:",
        ["ish"] = "{0},введите слово из букв исходного слова или нажмите Enter чтобы сдаться",
        ["sdl"] = "{0} сдался, победил {1}",
        ["cht"] = "что-то пошло не так, скорее всего это не слово",
        ["tak"] = "такое слово уже есть",
        ["otv"] = "Слово принято",
        ["vved"] = "введите слово от {0} до {1} букв",
        ["slv"] = "Слово подходит. Начинаем игру",
        ["osh"] = "Слово не подходит по размеру или это вообще не слово",
        ["time"] = "время вышло,нажмите enter для завершения",
        ["stats"] = "{0}: побед — {1}, поражений — {2}",
        ["load_error"] = "Не удалось загрузить статистику ({0}). Начинаем с пустой таблицы.",
        ["save_error"] = "Ошибка при сохранении файла: {0}",
        ["same_name"] = "Имена игроков не должны совпадать. Введите другое имя:",
        ["commands_hint"] = "Команды в игре: /show-words (слова), /score (счёт игроков), /total-score (общий рейтинг)",
        ["no_words"] = "Пока что ни одного слова не ввели",
        ["words_header"] = "Введённые слова ({0}):",
        ["score_header"] = "Счёт текущих игроков:",
        ["total_score_header"] = "Общий рейтинг всех игроков:",
        ["no_stats"] = "Статистика пока пуста.",
        ["col_player"] = "Игрок",
        ["col_wins"] = "Победы",
        ["col_losses"] = "Поражения",
        ["unknown_cmd"] = "такой команды нет"
    };

    private readonly Dictionary<string, string> _en = new()
    {
        ["pl1"] = "Player 1",
        ["pl2"] = "Player 2",
        ["name1"] = "Enter Player 1 name:",
        ["name2"] = "Enter Player 2 name:",
        ["ish"] = "{0}, enter a word made from the letters of the base word or press Enter to surrender:",
        ["sdl"] = "{0} surrendered, {1} wins",
        ["cht"] = "Something went wrong, most likely it's not a valid word",
        ["tak"] = "This word has already been used",
        ["otv"] = "Word accepted",
        ["vved"] = "Enter a base word from {0} to {1} letters:",
        ["slv"] = "The word is valid. Let's start the game!",
        ["osh"] = "The word doesn't fit the length or isn't a valid word",
        ["time"] = "Time is up! Press Enter to finish",
        ["stats"] = "{0}: wins — {1}, losses — {2}",
        ["load_error"] = "Failed to load statistics ({0}). Starting with an empty table.",
        ["save_error"] = "Error saving file: {0}",
        ["same_name"] = "Player names must be different. Enter another name:",
        ["commands_hint"] = "In-game commands: /show-words (words), /score (current score), /total-score (leaderboard)",
        ["no_words"] = "No words have been entered yet.",
        ["words_header"] = "Entered words ({0}):",
        ["score_header"] = "Current players score:",
        ["total_score_header"] = "All players leaderboard:",
        ["no_stats"] = "Statistics are empty yet.",
        ["col_player"] = "Player",
        ["col_wins"] = "Wins",
        ["col_losses"] = "Losses",
        ["unknown_cmd"] = "Unknown command"
    };

    private Dictionary<string, string> _currentMessages;

    public Localization()
    {
        _currentMessages = _ru;
    }

    public void ChooseLanguage(ConsoleIO io)
    {
        while (true)
        {
            io.ShowMessage($"{LangEn}/{LangRu}");
            string? choice = io.ReadInput();

            if (choice == LangEn)
            {
                _currentMessages = _en;
                return;
            }

            if (choice == LangRu)
            {
                _currentMessages = _ru;
                return;
            }

            io.ShowMessage($"Введите '{LangRu}' или '{LangEn}' / Enter '{LangRu}' or '{LangEn}'");
        }
    }

    public string Get(string key, params object[] args)
    {
        string template = _currentMessages[key];
        return args.Length == 0 ? template : string.Format(template, args);
    }
}