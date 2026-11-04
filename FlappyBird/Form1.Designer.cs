namespace FlappyBird;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pbBird = new PictureBox();
        pbGround = new PictureBox();
        lblScore = new Label();
        lblBest = new Label();
        gameTimer = new System.Windows.Forms.Timer(components);
        pbPipeTop1 = new PictureBox();
        pbPipeBottom1 = new PictureBox();
        pbPipeTop2 = new PictureBox();
        pbPipeBottom2 = new PictureBox();
        lblGameOver = new Label();
        btnRestart = new Button();
        ((System.ComponentModel.ISupportInitialize)pbBird).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbGround).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).BeginInit();
        SuspendLayout();
        //
        // pbBird
        //
        pbBird.BackColor = Color.Gold;
        pbBird.Location = new Point(80, 250);
        pbBird.Name = "pbBird";
        pbBird.Size = new Size(34, 26);
        pbBird.TabIndex = 0;
        pbBird.TabStop = false;
        //
        // pbGround
        //
        pbGround.BackColor = Color.SaddleBrown;
        pbGround.Location = new Point(0, 540);
        pbGround.Name = "pbGround";
        pbGround.Size = new Size(400, 60);
        pbGround.TabIndex = 1;
        pbGround.TabStop = false;
        //
        // lblScore
        //
        lblScore.AutoSize = true;
        lblScore.BackColor = Color.Transparent;
        lblScore.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblScore.ForeColor = Color.White;
        lblScore.Location = new Point(12, 9);
        lblScore.Name = "lblScore";
        lblScore.Size = new Size(84, 25);
        lblScore.TabIndex = 2;
        lblScore.Text = "Skor: 0";
        //
        // lblBest
        //
        lblBest.AutoSize = true;
        lblBest.BackColor = Color.Transparent;
        lblBest.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBest.ForeColor = Color.White;
        lblBest.Location = new Point(270, 9);
        lblBest.Name = "lblBest";
        lblBest.Size = new Size(94, 25);
        lblBest.TabIndex = 9;
        lblBest.Text = "Rekor: 0";
        //
        // gameTimer
        //
        gameTimer.Interval = 20;
        gameTimer.Tick += gameTimer_Tick;
        //
        // pbPipeTop1
        //
        pbPipeTop1.BackColor = Color.ForestGreen;
        pbPipeTop1.Location = new Point(400, 0);
        pbPipeTop1.Name = "pbPipeTop1";
        pbPipeTop1.Size = new Size(60, 180);
        pbPipeTop1.TabIndex = 3;
        pbPipeTop1.TabStop = false;
        //
        // pbPipeBottom1
        //
        pbPipeBottom1.BackColor = Color.ForestGreen;
        pbPipeBottom1.Location = new Point(400, 330);
        pbPipeBottom1.Name = "pbPipeBottom1";
        pbPipeBottom1.Size = new Size(60, 210);
        pbPipeBottom1.TabIndex = 4;
        pbPipeBottom1.TabStop = false;
        //
        // pbPipeTop2
        //
        pbPipeTop2.BackColor = Color.ForestGreen;
        pbPipeTop2.Location = new Point(630, 0);
        pbPipeTop2.Name = "pbPipeTop2";
        pbPipeTop2.Size = new Size(60, 250);
        pbPipeTop2.TabIndex = 5;
        pbPipeTop2.TabStop = false;
        //
        // pbPipeBottom2
        //
        pbPipeBottom2.BackColor = Color.ForestGreen;
        pbPipeBottom2.Location = new Point(630, 400);
        pbPipeBottom2.Name = "pbPipeBottom2";
        pbPipeBottom2.Size = new Size(60, 140);
        pbPipeBottom2.TabIndex = 6;
        pbPipeBottom2.TabStop = false;
        //
        // lblGameOver
        //
        lblGameOver.BackColor = Color.Transparent;
        lblGameOver.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblGameOver.ForeColor = Color.DarkRed;
        lblGameOver.Location = new Point(0, 200);
        lblGameOver.Name = "lblGameOver";
        lblGameOver.Size = new Size(400, 50);
        lblGameOver.TabIndex = 7;
        lblGameOver.Text = "Oyun Bitti";
        lblGameOver.TextAlign = ContentAlignment.MiddleCenter;
        lblGameOver.Visible = false;
        //
        // btnRestart
        //
        btnRestart.Font = new Font("Segoe UI", 11F);
        btnRestart.Location = new Point(130, 260);
        btnRestart.Name = "btnRestart";
        btnRestart.Size = new Size(140, 36);
        btnRestart.TabIndex = 8;
        btnRestart.Text = "Yeniden Başlat";
        btnRestart.UseVisualStyleBackColor = true;
        btnRestart.Visible = false;
        btnRestart.Click += btnRestart_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.SkyBlue;
        ClientSize = new Size(400, 600);
        Controls.Add(btnRestart);
        Controls.Add(lblGameOver);
        Controls.Add(lblScore);
        Controls.Add(lblBest);
        Controls.Add(pbGround);
        Controls.Add(pbBird);
        Controls.Add(pbPipeTop1);
        Controls.Add(pbPipeBottom1);
        Controls.Add(pbPipeTop2);
        Controls.Add(pbPipeBottom2);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Flappy Bird";
        KeyDown += Form1_KeyDown;
        ((System.ComponentModel.ISupportInitialize)pbBird).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbGround).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox pbBird;
    private PictureBox pbGround;
    private Label lblScore;
    private Label lblBest;
    private System.Windows.Forms.Timer gameTimer;
    private PictureBox pbPipeTop1;
    private PictureBox pbPipeBottom1;
    private PictureBox pbPipeTop2;
    private PictureBox pbPipeBottom2;
    private Label lblGameOver;
    private Button btnRestart;
}
