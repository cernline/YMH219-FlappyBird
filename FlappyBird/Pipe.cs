namespace FlappyBird;

public class Pipe
{
    private readonly PictureBox top;
    private readonly PictureBox bottom;

    public int Speed { get; set; } = 4;

    public Pipe(PictureBox top, PictureBox bottom)
    {
        this.top = top;
        this.bottom = bottom;
    }

    public void Update()
    {
        top.Left -= Speed;
        bottom.Left -= Speed;
    }
}
