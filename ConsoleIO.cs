namespace game1;

public class ConsoleIO
{
    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
    public string? ReadInput(bool toLower =true)
    {
        string? input = Console.ReadLine()?.Trim().ToLower();
        return toLower ? input?.ToLower() : input;
    }
}