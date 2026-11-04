namespace FlappyBird;

public class Pipe
{
    private readonly PictureBox top;
    private readonly PictureBox bottom;

    public int Speed { get; set; } = 4;
    public int Gap { get; set; } = 150;
    public bool Passed { get; set; }

    public Pipe(PictureBox top, PictureBox bottom)
    {
        this.top = top;
        this.bottom = bottom;
    }

    public int Right
    {
        get { return top.Right; }
    }

    public bool Hits(Rectangle rect)
    {
        return top.Bounds.IntersectsWith(rect) || bottom.Bounds.IntersectsWith(rect);
    }

    public void Update()
    {
        top.Left -= Speed;
        bottom.Left -= Speed;
    }

    public void Reset(int left, int gapTop, int groundTop)
    {
        top.Left = left;
        top.Height = gapTop;

        bottom.Left = left;
        bottom.Top = gapTop + Gap;
        bottom.Height = groundTop - bottom.Top;
        Passed = false;
    }
}
