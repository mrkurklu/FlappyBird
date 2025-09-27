namespace FlappyBirdOdev { 
using System;
using System.Drawing;
using System.Windows.Forms;

    public partial class Flappy_Bird : Form
    {
        // Oyun deðiþkenleri
        int gravity = 8;        // Kuþun düþüþ hýzý (yerçekimi)
        int pipeSpeed = 10;     // Borularýn sola kayma hýzý
        int score = 0;          // Oyuncunun skoru

        // Oyun bitirme deðiþkeni.
        bool isGameOver = false;
       
        public Flappy_Bird()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // pbPipeTop'daki resmin 180 derece dönmüþ halini ata.
            pbPipeTop.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);

        }

        private void pbPipeBottom_Click(object sender, EventArgs e)
        {

        }

        private void pbGround_Click(object sender, EventArgs e)
        {

        }
        // Oyunu tekrar baþlatacak kodlar.
        private void restartGame()
        {
            // Oyun bitti durumunu false yap.
            isGameOver = false;

            // Deðiþkenleri sýfýrla.
            score = 0;
            gravity = 8;
            pipeSpeed = 10; // Hýzý da isterseniz sýfýrlayabilirsiniz.

            // Görsel nesneleri baþlangýç konumlarýna taþý.
            pbBird.Location = new Point(70, 250); // Kuþu baþlangýç noktasýna koy.
            pbPipeTop.Left = 800;                 // Borularý ekranýn dýþýna, saðýna gönder.
            pbPipeBottom.Left = 800;

            // Skor etiketini güncelle.
            lb1Score.Text = "Skor: 0";

            // Zamanlayýcýyý durdur (oyuncu Space'e basýnca baþlayacak).
            gameTimer.Stop();
        }


        // Oyun bitirme metodu.
        private void endGame()
        {
            gameTimer.Stop(); // Zamanlayýcýyý durdurarak oyunu dondur.
            isGameOver = true;
            lb1Score.Text += " - Oyun Bitti!\nYeniden baþlamak için 'R' tuþuna basýn "; // Skorun yanýna "Oyun Bitti!" yaz.
           
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Kuþun aþaðý düþmesini saðla
            pbBird.Top += gravity;

            // Borularý sola doðru hareket ettir
            pbPipeBottom.Left -= pipeSpeed;
            pbPipeTop.Left -= pipeSpeed;

            // Skoru ekranda göster
            lb1Score.Text = "Skor: " + score;

            // Borular ekranýn solundan tamamen çýktýðýnda
            if (pbPipeBottom.Left < -150)
            {
                // Borularý ekranýn saðýna geri getir
                pbPipeBottom.Left = 600;
                // Skoru bir artýr
                score++;
            }
            if (pbPipeTop.Left < -180)
            {
                pbPipeTop.Left = 700;
            }

            // Çarpýþma kontrolleri
            // Kuþ borulara, zemine veya tavanýn dýþýna çarparsa oyunu bitir.
            if (pbBird.Bounds.IntersectsWith(pbPipeBottom.Bounds) ||

                pbBird.Bounds.IntersectsWith(pbPipeTop.Bounds) ||

                (pbBird.Top + pbBird.Height >= this.ClientSize.Height) ||

                pbBird.Top < -25) // Tavan kontrolü
            {
                endGame(); // Oyun bitirme fonksiyonunu çaðýr
            }
        }

             // Tuþa basýldýðýnda çalýþacak kodlar.
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Eðer oyun bittiyse:
            if (isGameOver == true)
            {
                // ve basýlan tuþ 'R' ise:
                if (e.KeyCode == Keys.R)
                {
                    // Oyunu yeniden baþlat.
                    restartGame();
                }
            }
            // Eðer oyun devam ediyorsa:
            else
            {
                // ve basýlan tuþ Boþluk (Space) ise:
                if (e.KeyCode == Keys.Space)
                {
                    // Zýplama iþlemini yap ve oyunu baþlat.
                    gravity = -8;
                    gameTimer.Start();

              
                }
            }
        }
            // Basýlan tuþ býrakýldýðýnda çalýþacak kodlar.
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            // Eðer býrakýlan tuþ Boþluk (Space) tuþu ise:
            if (e.KeyCode == Keys.Space)
            {
                // Yerçekimini tekrar pozitife çevir. Bu, kuþun tekrar düþmeye baþlamasýný saðlar.
                gravity = 8;
            }
        }


    }
    }

