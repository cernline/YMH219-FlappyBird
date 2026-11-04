namespace FlappyBird;

public class GameState
{
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }
    public int Speed { get; set; } = 4;

    public void AddPoint()
    {
        Score++;
    }

    public void EndGame()
    {
        IsGameOver = true;
    }

    public void Reset()
    {
        Score = 0;
        IsGameOver = false;
    }
}
