namespace FlappyBird;

public class GameState
{
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }
    public int BestScore { get; private set; }
    public int Speed { get; set; } = 4;

    public void AddPoint()
    {
        Score++;
    }

    public void EndGame()
    {
        IsGameOver = true;
        if (Score > BestScore)
        {
            BestScore = Score;
        }
    }

    public void LoadBestScore(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        int value;
        if (int.TryParse(File.ReadAllText(path), out value))
        {
            BestScore = value;
        }
    }

    public void SaveBestScore(string path)
    {
        File.WriteAllText(path, BestScore.ToString());
    }

    public void Reset()
    {
        Score = 0;
        IsGameOver = false;
    }
}
