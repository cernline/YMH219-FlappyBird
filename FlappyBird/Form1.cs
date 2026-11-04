namespace FlappyBird;

public partial class Form1 : Form
{
    private readonly Bird bird;
    private readonly Pipe[] pipes;
    private readonly Random random = new Random();
    private bool isGameOver;
    private int score;

    public Form1()
    {
        InitializeComponent();
        bird = new Bird(pbBird);
        pipes = new Pipe[]
        {
            new Pipe(pbPipeTop1, pbPipeBottom1),
            new Pipe(pbPipeTop2, pbPipeBottom2)
        };
        gameTimer.Start();
    }

    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        bird.Update();

        foreach (Pipe pipe in pipes)
        {
            pipe.Update();

            if (pipe.Right < 0)
            {
                int gapTop = random.Next(60, 330);
                pipe.Reset(ClientSize.Width, gapTop, pbGround.Top);
            }

            if (!pipe.Passed && pipe.Right < bird.Bounds.Left)
            {
                pipe.Passed = true;
                score++;
                lblScore.Text = "Skor: " + score;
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
        isGameOver = true;
        lblGameOver.Visible = true;
        lblGameOver.BringToFront();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && !isGameOver)
        {
            bird.Jump();
            e.SuppressKeyPress = true;
        }
    }
}
