namespace FlappyBirdOdev
{
    partial class Flappy_Bird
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Flappy_Bird));
            pbBird = new PictureBox();
            pbPipeBottom = new PictureBox();
            pbPipeTop = new PictureBox();
            lb1Score = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop).BeginInit();
            SuspendLayout();
            // 
            // pbBird
            // 
            pbBird.BackColor = Color.Transparent;
            pbBird.Image = (Image)resources.GetObject("pbBird.Image");
            pbBird.Location = new Point(82, 256);
            pbBird.Name = "pbBird";
            pbBird.Size = new Size(60, 50);
            pbBird.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBird.TabIndex = 0;
            pbBird.TabStop = false;
            // 
            // pbPipeBottom
            // 
            pbPipeBottom.BackColor = Color.Transparent;
            pbPipeBottom.Image = (Image)resources.GetObject("pbPipeBottom.Image");
            pbPipeBottom.Location = new Point(277, 350);
            pbPipeBottom.Name = "pbPipeBottom";
            pbPipeBottom.Size = new Size(100, 250);
            pbPipeBottom.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPipeBottom.TabIndex = 1;
            pbPipeBottom.TabStop = false;
            pbPipeBottom.Click += pbPipeBottom_Click;
            // 
            // pbPipeTop
            // 
            pbPipeTop.BackColor = Color.Transparent;
            pbPipeTop.Image = (Image)resources.GetObject("pbPipeTop.Image");
            pbPipeTop.Location = new Point(277, 3);
            pbPipeTop.Name = "pbPipeTop";
            pbPipeTop.Size = new Size(100, 250);
            pbPipeTop.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPipeTop.TabIndex = 2;
            pbPipeTop.TabStop = false;
            // 
            // lb1Score
            // 
            lb1Score.AutoSize = true;
            lb1Score.BackColor = Color.Transparent;
            lb1Score.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lb1Score.ForeColor = Color.WhiteSmoke;
            lb1Score.Location = new Point(12, 9);
            lb1Score.Name = "lb1Score";
            lb1Score.Size = new Size(160, 54);
            lb1Score.TabIndex = 3;
            lb1Score.Text = "Skor: 0";
            lb1Score.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // Flappy_Bird
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(532, 603);
            Controls.Add(lb1Score);
            Controls.Add(pbPipeTop);
            Controls.Add(pbPipeBottom);
            Controls.Add(pbBird);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Flappy_Bird";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flappy Bird";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pbBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeBottom).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPipeTop).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbBird;
        private PictureBox pbPipeBottom;
        private PictureBox pbPipeTop;
        private Label lb1Score;
        private System.Windows.Forms.Timer gameTimer;
    }
}
