namespace WinFormsApp3
{
    using LibVLCSharp.Shared;
    using LibVLCSharp.WinForms;
    using System;
    using System.Diagnostics;
    using System.Drawing;
    using System.Windows.Forms;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement;

    public partial class Form1 : Form
    {
        public LibVLC _libVLC;
        public MediaPlayer _mp;
        public Media media;
        public bool FullScreen = false;
        public bool Playing = false;
        public Size VideoSize;
        public Size FormSize;
        public Point VideoLocation;
        public string File;
        public Timer _timer;
        private bool _isDragging = false;
        private Timer _hideTimer;
        private bool _controlsVisible = true;
        private Point _lastMousePos;
        private DateTime _lastMouseMoveTime;

        public Form1()
        {
            InitializeComponent();
            Core.Initialize();

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(ShortcutEvent);

            VideoSize = videoView1.Size;
            FormSize = this.Size;

            _libVLC = new LibVLC();
            _mp = new MediaPlayer(_libVLC);
            videoView1.MediaPlayer = _mp;
            videoView1.Dock = DockStyle.Fill;

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.Value = 50;
            trackBar2.Minimum = 0;
            trackBar2.Maximum = 1000;
            _mp.Volume = trackBar1.Value;
            button1.Width = 46;
            button1.Height = 46;
            button1.BringToFront();
            string logoPath = Path.Combine(Application.StartupPath, "logo.png");
            //button1.BackgroundImage = Image.FromFile(logoPath);
            trackBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBar2.Anchor = AnchorStyles.Bottom;
            trackBar2.BringToFront();
            trackBar1.BringToFront();
            CenterLabelUnderTrackBar();
            labelTime.BringToFront();


            _timer = new Timer();
            _timer.Interval = 500;
            _timer.Tick += Timer_Tick;

            _lastMousePos = Cursor.Position;
            _lastMouseMoveTime = DateTime.Now;

            _hideTimer = new Timer { Interval = 2000 };
            _hideTimer.Tick += HideTimer_Tick;

            var mousePollTimer = new Timer { Interval = 100 };
            mousePollTimer.Tick += (s, ev) =>
            {
                var pos = Cursor.Position;
                if (pos != _lastMousePos)
                {
                    Form1_MouseMove(this, new MouseEventArgs(MouseButtons.None, 0, pos.X, pos.Y, 0));
                    _lastMousePos = pos;
                }
            };
            mousePollTimer.Start();
        }

        private void HideTimer_Tick(object? sender, EventArgs e)
        {
            trackBar1.Visible = false;
            menuStrip1.Visible = false;
            trackBar2.Visible = false;
            labelTime.Visible = false;
            button1.Visible = false;
            _hideTimer.Stop();

        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (!_isDragging && _mp.Length > 0)
            {

                trackBar2.Value = (int)(_mp.Position * trackBar2.Maximum);
                labelTime.Text = FormatTime(_mp.Time) + " / " + FormatTime(_mp.Length);

            }
        }

        private string FormatTime(long time)
        {
            TimeSpan t = TimeSpan.FromMilliseconds(time);
            return $"{t.Minutes:D2}:{t.Seconds:D2}";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void ShortcutEvent(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && FullScreen)
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Normal;
                this.Size = FormSize;
                menuStrip1.Visible = true;
                videoView1.Size = VideoSize;
                videoView1.Location = VideoLocation;
                FullScreen = false;
            }
            if (Playing)
            {
                if (e.KeyCode == Keys.Space)
                {
                    if (_mp.State == VLCState.Playing)
                    {
                        _mp.Pause();
                    }
                    else
                    {
                        _mp.Play();
                    }
                }
                if (e.KeyCode == Keys.J)
                {
                    _mp.Position -= 0.01f;
                }
                if (e.KeyCode == Keys.L)
                {
                    _mp.Position += 0.01f;
                }
            }
        }

        
        public void PlayFile(string file)
        {
            File = file;
            media = new Media(_libVLC, File);

            _mp.Play(media);
            _timer.Start();
            _hideTimer.Start();
            Playing = true;

        }

        private void fullscreenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = false;
            videoView1.Location = new Point(0, 0);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            FullScreen = true;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                PlayFile(ofd.FileName);
            }
        }

        private void sousTitresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _mp.AddSlave(MediaSlaveType.Subtitle, File, true);
            media.AddOption(":freetype-rel-fontsize=10");
        }

        private void pisteAudioToolStripMenuItem_Click(object sender, EventArgs e)
        {

            foreach (var track in media.Tracks)
            {
                switch (track.TrackType)
                {
                    case TrackType.Audio:
                        Debug.WriteLine("Audio track");
                        Debug.WriteLine($"{nameof(track.Data.Audio.Channels)}: {track.Data.Audio.Channels}");
                        Debug.WriteLine($"{nameof(track.Data.Audio.Rate)}: {track.Data.Audio.Rate}");
                        break;
                    case TrackType.Video:
                        Debug.WriteLine("Video track");
                        Debug.WriteLine($"{nameof(track.Data.Video.FrameRateNum)}: {track.Data.Video.FrameRateNum}");
                        Debug.WriteLine($"{nameof(track.Data.Video.FrameRateDen)}: {track.Data.Video.FrameRateDen}");
                        Debug.WriteLine($"{nameof(track.Data.Video.Height)}: {track.Data.Video.Height}");
                        Debug.WriteLine($"{nameof(track.Data.Video.Width)}: {track.Data.Video.Width}");
                        break;
                }
            }
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Playing)
            {
                _mp.Pause();
            }
            else
            {
                _mp.Play();
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _mp.Volume = trackBar1.Value;
        }

        private void trackBar2_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
        }

        private void trackBar2_MouseDown(object sender, MouseEventArgs e)
        {
            _isDragging = true;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            if (_mp.Length > 0)
            {
                float newPos = (float)trackBar2.Value / trackBar2.Maximum;
                _mp.Position = newPos;
                labelTime.Text = FormatTime(_mp.Time) + " / " + FormatTime(_mp.Length);
            }
        }

        private void CenterLabelUnderTrackBar()
        {
            // Centre horizontalement sous la TrackBar
            labelTime.Left = trackBar2.Left + (trackBar2.Width - labelTime.Width) / 2;
            labelTime.Top = trackBar2.Bottom - 15; // 5px en dessous
        }


        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterLabelUnderTrackBar();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            menuStrip1.Visible = true;
            trackBar1.Visible = true;
            trackBar2.Visible = true;
            labelTime.Visible = true;
            button1.Visible = true;
            _hideTimer.Stop();
            _hideTimer.Start();
        }

       
    }
}
