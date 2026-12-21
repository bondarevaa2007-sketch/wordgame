namespace game1;

public class WordGame
{
    private const int MinWordLength = 8;
    private const int MaxWordLength = 30;
    private const int TimeLimit = 20000;

    private readonly ConsoleIO _io;
    private readonly ScoreStorage _storage;
    private readonly Localization _loc;

    private Dictionary<string, PlayerStats> _allStats = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _enteredWords = new();

    private string _player1 = string.Empty;
    private string _player2 = string.Empty;
    private string _baseWord = string.Empty;
    
    private bool _isGameActive;
    private string _currentPlayer = string.Empty;
    private string _currentOpponent = string.Empty;
    private readonly object _saveLock = new();

    public WordGame(ConsoleIO io, ScoreStorage storage, Localization loc)
    {
        _io = io;
        _storage = storage;
        _loc = loc;
    }

    public void Start()
    {
        _loc.ChooseLanguage(_io);
        LoadStats();

        _player1 = GetPlayerName(_loc.Get("name1"), _loc.Get("pl1"));
        _player2 = GetPlayerName(_loc.Get("name2"), _loc.Get("pl2"), forbiddenName: _player1);
        _baseWord = GetBaseWord();

        _io.ShowMessage(_loc.Get("commands_hint"));
        Console.CancelKeyPress += (a, b) => HandlePrematureExit();
        AppDomain.CurrentDomain.ProcessExit += (a, b) => HandlePrematureExit();
        
        PlayLoop();
    }

    private void LoadStats()
    {
        try
        {
            _allStats = _storage.Load();
        }
        catch (Exception ex)
        {
            _io.ShowMessage(_loc.Get("load_error", ex.Message));
            _allStats = new Dictionary<string, PlayerStats>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private string GetPlayerName(string prompt, string defaultName, string? forbiddenName = null)
    {
        while (true)
        {
            _io.ShowMessage(prompt);
            string? input = _io.ReadInput(toLower: false);
            string name = string.IsNullOrEmpty(input) ? defaultName : input;
            
            if (forbiddenName != null && string.Equals(name, forbiddenName, StringComparison.OrdinalIgnoreCase))
            {
                _io.ShowMessage(_loc.Get("same_name"));
                continue;
            }
            return name;
        }
    }

    private string GetBaseWord()
    {
        while (true)
        {
            _io.ShowMessage(_loc.Get("vved", MinWordLength, MaxWordLength));
            string? baseWord = _io.ReadInput();

            if (IsValidBaseWord(baseWord))
            {
                _io.ShowMessage(_loc.Get("slv"));
                return baseWord!;
            }
            _io.ShowMessage(_loc.Get("osh"));
        }
    }

    private bool IsValidBaseWord(string? baseWord)
    {
        return !string.IsNullOrEmpty(baseWord)
               && baseWord.Length >= MinWordLength
               && baseWord.Length <= MaxWordLength
               && baseWord.All(char.IsLetter);
    }

    private bool CanFormWord(string baseWord, string? word)
    {
        if (string.IsNullOrEmpty(word) || word.Length > baseWord.Length)
        {
            return false;
        }
        return word.All(letter => word.Count(c => c == letter) <= baseWord.Count(c => c == letter));
    }

    private void PlayLoop()
    {
        _enteredWords.Clear();
        var usedWords = new HashSet<string> { _baseWord };
        bool isPlayer1Turn = true;
        _isGameActive = true;

        while (true)
        {
            _currentPlayer = isPlayer1Turn ? _player1 : _player2;
            _currentOpponent = isPlayer1Turn ? _player2 : _player1;
            _io.ShowMessage(_loc.Get("ish", _currentPlayer));

            bool isTimeUp = false;
            using var timer = new System.Timers.Timer(TimeLimit);
            timer.AutoReset = false;
            timer.Elapsed += (_, _) =>
            {
                isTimeUp = true;
                _io.ShowMessage(_loc.Get("time"));
            };
            timer.Start();

            while (true)
            {
                string? word = _io.ReadInput();

                if (isTimeUp || string.IsNullOrEmpty(word))
                {
                    timer.Stop();
                    FinishGameNormally();
                    return;
                }

                if (word.StartsWith('/'))
                {
                    HandleCommand(word);
                    continue;
                }

                if (!CanFormWord(_baseWord, word) || !word.All(char.IsLetter))
                {
                    _io.ShowMessage(_loc.Get("cht"));
                    continue;
                }

                if (!usedWords.Add(word))
                {
                    _io.ShowMessage(_loc.Get("tak"));
                    continue;
                }

                timer.Stop();
                _enteredWords.Add(word);
                _io.ShowMessage(_loc.Get("otv"));
                isPlayer1Turn = !isPlayer1Turn;
                break;
            }
        }
    }

    private void HandleCommand(string command)
    {
        switch (command)
        {
            case "/show-words":
                ShowEnteredWords();
                break;
            case "/score":
                ShowCurrentPlayersScore();
                break;
            case "/total-score":
                ShowTotalScore();
                break;
            default:
                _io.ShowMessage(_loc.Get("unknown_cmd"));
                break;
        }
    }

    private void ShowEnteredWords()
    {
        if (_enteredWords.Count == 0)
        {
            _io.ShowMessage(_loc.Get("no_words"));
            return;
        }
        _io.ShowMessage(_loc.Get("words_header", _enteredWords.Count));
        _io.ShowMessage(string.Join(", ", _enteredWords));
    }

    private void ShowCurrentPlayersScore()
    {
        var currentStats = new List<PlayerStats>
        {
            GetStatsOrDefault(_player1),
            GetStatsOrDefault(_player2)
        };
        PrintScoreTable(_loc.Get("score_header"), currentStats);
    }

    private void ShowTotalScore()
    {
        if (_allStats.Count == 0)
        {
            _io.ShowMessage(_loc.Get("no_stats"));
            return;
        }//от большего к меньшему. если победы равны то ставит выше того у кого побед больше
        var sortedStats = _allStats.Values
            .OrderByDescending(p => p.Wins)
            .ThenBy(p => p.Losses);
        PrintScoreTable(_loc.Get("total_score_header"), sortedStats);
    }

    private PlayerStats GetStatsOrDefault(string playerName)
    {
        return _allStats.TryGetValue(playerName, out var stats)
            ? stats
            : new PlayerStats { Name = playerName };
    }
    private void PrintScoreTable(string header, IEnumerable<PlayerStats> rows)
    {
        string separator = new string('-', 46);
        _io.ShowMessage(string.Empty);
        _io.ShowMessage(header);
        _io.ShowMessage(separator);
        _io.ShowMessage($"| {_loc.Get("col_player"),-18} | {_loc.Get("col_wins"),8} | {_loc.Get("col_losses"),10} |");
        _io.ShowMessage(separator);

        foreach (var stat in rows)
        {
            _io.ShowMessage($"| {stat.Name,-18} | {stat.Wins,8} | {stat.Losses,10} |");
        }
        _io.ShowMessage(separator);
        _io.ShowMessage(string.Empty);
    }
    
//норм конец
    private void FinishGameNormally()
    {
        lock (_saveLock)//это для того чтобы оба метода не сработали одновременно
        {
            if (!_isGameActive) return;
            _isGameActive = false;
            _io.ShowMessage(_loc.Get("sdl", _currentPlayer, _currentOpponent));
            SaveResult(_currentOpponent, _currentPlayer);
            ShowCurrentPlayersScore();
        }
    }
    //не норм конец
    private void HandlePrematureExit()
    {
        lock (_saveLock)
        {
            if (!_isGameActive) return;
            _isGameActive = false;
            SaveResult(_currentOpponent, _currentPlayer);
        }
    }

    private void SaveResult(string winnerName, string loserName)
    {
        if (!_allStats.ContainsKey(winnerName))
            _allStats[winnerName] = new PlayerStats { Name = winnerName };
        if (!_allStats.ContainsKey(loserName))
            _allStats[loserName] = new PlayerStats { Name = loserName };
        _allStats[winnerName].Wins++;
        _allStats[loserName].Losses++;

        try
        {
            _storage.Save(_allStats);
        }
        catch (Exception ex)
        {
            _io.ShowMessage(_loc.Get("save_error", ex.Message));
        }
    }
}