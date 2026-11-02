namespace FlappyBird;

public class Bird
{
    private readonly PictureBox box;
    private int velocity;

    public int Gravity { get; set; } = 1;
    public int JumpForce { get; set; } = -9;
    public int MaxFallSpeed { get; set; } = 10;

    public Bird(PictureBox box)
    {
        this.box = box;
    }

    public Rectangle Bounds
    {
        get { return box.Bounds; }
    }

    public void Update()
    {
        velocity += Gravity;
        if (velocity > MaxFallSpeed)
        {
            velocity = MaxFallSpeed;
        }

        box.Top += velocity;

        if (box.Top < 0)
        {
            box.Top = 0;
            velocity = 0;
        }
    }

    public void Jump()
    {
        velocity = JumpForce;
    }

    public void Reset(int top)
    {
        box.Top = top;
        velocity = 0;
    }
}
