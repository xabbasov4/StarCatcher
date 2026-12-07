namespace StarCatcher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        int xal = 0;
        int qalanVaxt = 30;
        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 800;
            timer2.Interval = 1000;
            pictureBox.Visible = false;
        }
        private void button_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;
            label1.Text = "Xal: " + xal;
            label2.Text = "Vaxt: " + qalanVaxt;
            button.Enabled = false;
            pictureBox.Visible = true;
            UlduzuDeyis();
            timer1.Start();
            timer2.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            UlduzuDeyis();
        }
        private void pictureBox_Click(object sender, EventArgs e)
        {
            if (!pictureBox.Visible) return;
            xal++;
            label1.Text = "Xal: " + xal;
            UlduzuDeyis();
            timer1.Stop();
            timer1.Start();
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            label2.Text = "Vaxt: " + qalanVaxt;
            if (qalanVaxt <= 0)
            {
                timer2.Stop();
                timer1.Stop();
                pictureBox.Visible = false;
                button.Enabled = true;
                MessageBox.Show("Oyun bitdi!\nYekun xalınız: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void UlduzuDeyis()
        {
            int ustHedd = 65;
            int maxX = Math.Max(0, this.ClientSize.Width - pictureBox.Width);
            int maxY = Math.Max(ustHedd, this.ClientSize.Height - pictureBox.Height);
            int yeniX = rnd.Next(0, maxX + 1);
            int yeniY = rnd.Next(ustHedd, maxY + 1);
            pictureBox.Location = new Point(yeniX, yeniY);
        }
    }
}