using System.Xml.Serialization;

namespace appTestPOO20Feb2026
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private int velocidad = 2;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1 = new PictureBox();
            pictureBox1.Image = Image.FromFile("sonic.gif");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Size = new Size(200, 200);
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;
            Point centerPoint = new Point((formWidth - pictureBox1.Width) / 2, (formHeight - pictureBox1.Height) / 2);
            pictureBox1.Location = centerPoint;
            this.Controls.Add(pictureBox1);

            pictureBox2 = new PictureBox();
            pictureBox2.Image = Image.FromFile("anillo.gif");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Size = new Size(100, 100);
            pictureBox2.Location = new Point(formWidth - 150, (formHeight - 100) / 2);
            this.Controls.Add(pictureBox2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Start a timer to move the picture box
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1; // Set the interval to 30 milliseconds
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (pictureBox1 != null)
            {
                // Move the picture box to the left
                pictureBox1.Left += velocidad;
                // If the picture box goes beyond the form's width, reset its position
                if (pictureBox1.Left >= this.ClientSize.Width)
                {
                    pictureBox1.Left = -pictureBox1.Width;
                }

                if (pictureBox2 != null && pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
                {
                    velocidad += 5;
                    this.Controls.Remove(pictureBox2);
                    pictureBox2.Dispose();
                    pictureBox2 = null;
                }
            }
        }
    }
}

