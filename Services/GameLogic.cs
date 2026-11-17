namespace DigitDetective.Services;

public enum GameStatus { Idle, Playing, Paused, Finished }

public enum GuessError { None, WrongLength, InvalidDigit, DuplicateDigit }

public readonly record struct GuessResult(int Hits, int Matches)
{
    public bool IsWin => Hits == GameLogic.CodeLength;
}

public static class GameLogic
{
    public const int CodeLength = 3;

    // A hint reveals one digit. If you could take CodeLength hints the game would
    // hand you the whole code, so one digit must always stay hidden.
    public const int MaxHints = CodeLength - 1;

    /// <summary>Secret with unique digits; the first digit is never 0.</summary>
    public static int[] GenerateSecret()
    {
        var secret = new int[CodeLength];
        var pool = Enumerable.Range(0, 10).ToList();

        int first = Random.Shared.Next(1, 10);
        secret[0] = first;
        pool.Remove(first);

        for (int i = 1; i < CodeLength; i++)
        {
            int idx = Random.Shared.Next(pool.Count);
            secret[i] = pool[idx];
            pool.RemoveAt(idx);
        }
        return secret;
    }

    public static GuessError Validate(IReadOnlyList<int> guess)
    {
        if (guess.Count != CodeLength) return GuessError.WrongLength;
        if (guess.Any(d => d < 0 || d > 9)) return GuessError.InvalidDigit;
        if (guess.Distinct().Count() != guess.Count) return GuessError.DuplicateDigit;
        return GuessError.None;
    }

    public static string Describe(GuessError error) => error switch
    {
        GuessError.WrongLength => $"Enter all {CodeLength} digits to submit.",
        GuessError.InvalidDigit => "Digits must be between 0 and 9.",
        GuessError.DuplicateDigit => "Each digit must be different — like the secret code!",
        _ => ""
    };

    /// <summary>
    /// Hit = right digit, right place. Match = right digit, wrong place.
    /// Both secret and guess have unique digits, so a simple pass is exact.
    /// </summary>
    public static GuessResult Evaluate(int[] secret, int[] guess)
    {
        if (secret.Length != CodeLength) throw new ArgumentException("Invalid secret.", nameof(secret));
        var error = Validate(guess);
        if (error != GuessError.None) throw new ArgumentException(Describe(error), nameof(guess));

        int hits = 0, matches = 0;
        for (int i = 0; i < CodeLength; i++)
        {
            if (guess[i] == secret[i]) hits++;
            else if (secret.Contains(guess[i])) matches++;
        }
        return new GuessResult(hits, matches);
    }

    /// <summary>Feedback text such as "1 hit, 2 matches". Empty string when nothing matched.</summary>
    public static string DescribeResult(GuessResult r)
    {
        var parts = new List<string>();
        if (r.Hits > 0) parts.Add($"{r.Hits} hit{(r.Hits == 1 ? "" : "s")}");
        if (r.Matches > 0) parts.Add($"{r.Matches} match{(r.Matches == 1 ? "" : "es")}");
        return string.Join(", ", parts);
    }

    /// <summary>Random position that has not been revealed yet, or null if none is left.</summary>
    public static int? PickHintPosition(IReadOnlyCollection<int> alreadyRevealed)
    {
        if (alreadyRevealed.Count >= MaxHints) return null;
        var available = Enumerable.Range(0, CodeLength).Where(i => !alreadyRevealed.Contains(i)).ToList();
        return available.Count == 0 ? null : available[Random.Shared.Next(available.Count)];
    }

    public static string FormatTime(int totalSeconds)
    {
        if (totalSeconds < 0) totalSeconds = 0;
        int m = totalSeconds / 60;
        int s = totalSeconds % 60;
        return $"{m:D2}:{s:D2}";
    }
}
