using Arkanoid.GameObjects;

namespace Arkanoid
{
    public partial class MainForm : Form
    {
        private System.Windows.Forms.Timer timer = null!;
        private List<Brick> listOfBricks = new();
        public MainForm()
        {
            InitializeComponent();
            initTimer();
        }

        private void initTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 80;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {

        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
