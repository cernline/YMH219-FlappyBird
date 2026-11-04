namespace FlappyBird;

public partial class Form1 : Form
{
    private readonly Bird bird;
    private readonly Pipe[] pipes;
    private readonly Random random = new Random();
    private readonly GameState state = new GameState();
    private readonly string bestScorePath = Path.Combine(Application.StartupPath, "rekor.txt");

    public Form1()
    {
        InitializeComponent();
        bird = new Bird(pbBird);
        pipes = new Pipe[]
        {
            new Pipe(pbPipeTop1, pbPipeBottom1),
            new Pipe(pbPipeTop2, pbPipeBottom2)
        };

        try
        {
            state.LoadBestScore(bestScorePath);
        }
        catch (IOException)
        {
        }
        lblBest.Text = "Rekor: " + state.BestScore;

        StartGame();
    }

    private void StartGame()
    {
        state.Reset();
        bird.Reset(250);
        pipes[0].Reset(ClientSize.Width, random.Next(60, 330), pbGround.Top);
        pipes[1].Reset(ClientSize.Width + 230, random.Next(60, 330), pbGround.Top);

        lblScore.Text = "Skor: 0";
        lblGameOver.Visible = false;
        btnRestart.Visible = false;
        gameTimer.Start();
    }

    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        bird.Update();

        foreach (Pipe pipe in pipes)
        {
            pipe.Speed = state.Speed;
            pipe.Update();

            if (pipe.Right < 0)
            {
                int gapTop = random.Next(60, 330);
                pipe.Reset(ClientSize.Width, gapTop, pbGround.Top);
            }

            if (!pipe.Passed && pipe.Right < bird.Bounds.Left)
            {
                pipe.Passed = true;
                state.AddPoint();
                lblScore.Text = "Skor: " + state.Score;
            }

            if (pipe.Hits(bird.Bounds))
            {
                GameOver();
                return;
            }
        }

        if (bird.Bounds.IntersectsWith(pbGround.Bounds))
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        gameTimer.Stop();
        state.EndGame();
        lblBest.Text = "Rekor: " + state.BestScore;

        try
        {
            state.SaveBestScore(bestScorePath);
        }
        catch (IOException ex)
        {
            MessageBox.Show("Rekor kaydedilemedi: " + ex.Message);
        }

        lblGameOver.Visible = true;
        lblGameOver.BringToFront();
        btnRestart.Visible = true;
        btnRestart.BringToFront();
    }

    private void btnRestart_Click(object? sender, EventArgs e)
    {
        StartGame();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && !state.IsGameOver)
        {
            bird.Jump();
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Enter && state.IsGameOver)
        {
            StartGame();
            e.SuppressKeyPress = true;
        }
    }
}
