using Arkanoid.Core;
using Arkanoid.GameObjects;

namespace Arkanoid
{
    public partial class MainForm : Form
    {
        private System.Windows.Forms.Timer timer = null!;
        private GameEngine gameEngine;
        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            initTimer();

            gameEngine = new GameEngine();
        }

        private void initTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 30;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            gameEngine.Update();
            Invalidate();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
