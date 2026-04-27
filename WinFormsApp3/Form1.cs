namespace WinFormsApp3
{
    using LibVLCSharp.Shared;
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
            VideoLocation = videoView1.Location;

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.Value = 50;
            _mp.Volume = trackBar1.Value;
            button1.Anchor = AnchorStyles.Bottom;
            button1.BringToFront();
            string logoPath = Path.Combine(Application.StartupPath, "logo.png");
            button1.BackgroundImage = Image.FromFile(logoPath);
            trackBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBar1.BringToFront();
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

        private void fullscreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = false;
            videoView1.Size = this.Size;
            videoView1.Location = new Point(0, 0);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            FullScreen = true;
        }

        public void PlayFile(string file)
        {
            File = file;
            media = new Media(_libVLC, File);

            _mp.Play(media);
            Playing = true;
        }

        private void fullscreenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = false;
            videoView1.Size = this.Size;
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
    }
}
