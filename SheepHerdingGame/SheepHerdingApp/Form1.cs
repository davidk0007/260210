using System;
using System.Drawing;
using System.Windows.Forms;
using SheepHerdingLib;
using System.Numerics;

namespace SheepHerdingApp
{
    public partial class Form1 : Form
    {
        private GameManager _gameManager;
        private System.Windows.Forms.Timer _gameTimer;

        // UI Controls
        private Label _lblLevel;
        private Label _lblTarget;
        private Label _lblLive;
        private Label _lblDeath;
        private GamePanel _gamePanel; // Custom double buffered panel

        public Form1()
        {
            InitializeComponent();

            // Configure Form
            this.Text = "Sheep Herding Game";
            this.Size = new Size(1024, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Stats Panel (Top)
            Panel statsPanel = new Panel();
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Height = 50;
            statsPanel.BackColor = Color.LightGray;
            this.Controls.Add(statsPanel);

            _lblLevel = CreateLabel("Level: 1", 10, statsPanel);
            _lblTarget = CreateLabel("Target: 0", 150, statsPanel);
            _lblLive = CreateLabel("Live: 0", 300, statsPanel);
            _lblDeath = CreateLabel("Death: 0", 450, statsPanel);

            Button btnRetry = new Button { Text = "Retry", Location = new Point(600, 10), Size = new Size(80, 30) };
            btnRetry.Click += (s, e) => {
                _gameManager?.RetryLevel();
                _gameTimer?.Start(); // Ensure timer restarts if stopped
            };
            statsPanel.Controls.Add(btnRetry);

            // Game Panel
            _gamePanel = new GamePanel();
            _gamePanel.Dock = DockStyle.Fill;
            _gamePanel.BackColor = Color.ForestGreen;
            _gamePanel.MouseClick += GamePanel_MouseClick;
            _gamePanel.Paint += GamePanel_Paint;
            this.Controls.Add(_gamePanel);

            // Bring panel to front to ensure it fills correctly below top panel?
            // Dock order matters. Added stats first (Top), then Game (Fill). Should be fine.
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Initialize Logic
            Vector2 bounds = new Vector2(_gamePanel.ClientSize.Width, _gamePanel.ClientSize.Height);
            _gameManager = new GameManager(bounds);

            _gameManager.OnStateChanged += UpdateStats;
            _gameManager.OnLevelClear += HandleLevelClear;
            _gameManager.OnGameOver += HandleGameOver;

            _gameManager.StartGame();
            UpdateStats();

            // Timer
            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 16; // ~60 FPS
            _gameTimer.Tick += GameLoop;
            _gameTimer.Start();
        }

        private Label CreateLabel(string text, int x, Control parent)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, 15);
            l.AutoSize = true;
            l.Font = new Font("Arial", 12, FontStyle.Bold);
            parent.Controls.Add(l);
            return l;
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (_gameManager == null) return;
            _gameManager.Update(0.016f);
            _gamePanel.Invalidate();
        }

        private void UpdateStats()
        {
             if (_gameManager == null) return;
             // Must invoke on UI thread if called from non-UI thread (Timer is UI thread, Logic is UI thread here)
             _lblLevel.Text = $"Level: {_gameManager.CurrentLevel}";
             _lblTarget.Text = $"Target: {_gameManager.TargetCount}";
             _lblLive.Text = $"Live: {_gameManager.LiveCount}";
             _lblDeath.Text = $"Death: {_gameManager.DeathCount}";
        }

        private void HandleLevelClear()
        {
            _gameTimer.Stop();
            _gamePanel.Invalidate(); // Draw one last time
            MessageBox.Show($"Level {_gameManager.CurrentLevel} Cleared!", "Victory");
            _gameManager.NextLevel();
            _gameTimer.Start();
        }

        private void HandleGameOver()
        {
            _gameTimer.Stop();
            _gamePanel.Invalidate();
            DialogResult res = MessageBox.Show($"Game Over! Replay Level {_gameManager.CurrentLevel}?", "Game Over", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                _gameManager.RetryLevel();
                _gameTimer.Start();
            }
            else
            {
                Application.Exit();
            }
        }

        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
             if (_gameManager == null) return;

             Graphics g = e.Graphics;
             g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

             // Draw Zone
             if (_gameManager.Zone != null)
             {
                 var z = _gameManager.Zone;
                 g.FillRectangle(Brushes.LightYellow, z.Position.X, z.Position.Y, z.Size.X, z.Size.Y);
                 g.DrawRectangle(Pens.Gold, z.Position.X, z.Position.Y, z.Size.X, z.Size.Y);
                 g.DrawString("Target Zone", this.Font, Brushes.DarkGoldenrod, z.Position.X + 5, z.Position.Y + 5);
             }

             // Draw Sheep
             foreach (var s in _gameManager.SheepList)
             {
                 Brush b = s.IsCaptured ? Brushes.LightBlue : Brushes.White;
                 g.FillEllipse(b, s.Position.X, s.Position.Y, s.Size, s.Size);
                 g.DrawEllipse(Pens.Black, s.Position.X, s.Position.Y, s.Size, s.Size);
             }

             // Draw Wolves
             foreach (var w in _gameManager.WolfList)
             {
                 g.FillEllipse(Brushes.Red, w.Position.X, w.Position.Y, w.Size, w.Size);
                 g.DrawEllipse(Pens.DarkRed, w.Position.X, w.Position.Y, w.Size, w.Size);
             }
        }

        private void GamePanel_MouseClick(object? sender, MouseEventArgs e)
        {
             if (_gameManager == null) return;
             _gameManager.HandleInput(new Vector2(e.X, e.Y));
        }
    }

    // Custom Double Buffered Panel
    public class GamePanel : Panel
    {
        public GamePanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
    }
}
