namespace FlappyBird;

public partial class Form1 : Form
{
    private readonly Bird bird;

    public Form1()
    {
        InitializeComponent();
        bird = new Bird(pbBird);
    }
}
