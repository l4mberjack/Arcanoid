using Arkanoid.Core;

namespace Arkanoid
{
    /// <summary>
    /// Игровая форма
    /// </summary>
    public partial class MainForm : Form
    {
        private System.Windows.Forms.Timer timer = null!;
        private GameEngine gameEngine;

        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;

            initTimer();

            gameEngine = new GameEngine(ClientSize.Width, ClientSize.Height);
            gameEngine.GameWon += GameEngine_GameWon;
        }

        private void GameEngine_GameWon()
        {
            MessageBox.Show("Поздравляем! Вы выиграли!", "Victory");
            gameEngine.Reset(ClientSize.Width, ClientSize.Height);
        }

        private void initTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 30;
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            gameEngine.Update(ClientSize.Width, ClientSize.Height);
            Invalidate();
        }

        private void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            gameEngine.MovePaddle(e.X);
            if (!gameEngine.isRunning)
            {
                gameEngine.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (var obj in gameEngine.Objects)
            {
                obj.Draw(e.Graphics);
            }
        }

        private void MainForm_Click(object sender, EventArgs e)
        {
            timer.Start();
        }
    }
}
