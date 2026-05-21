namespace WinFormsApp3
{
    using LibVLCSharp.Shared;
    using System;
    using System.Diagnostics;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Windows.Forms;

    public partial class Lecteur : Form
    {
        public LibVLC _libVLC;
        public MediaPlayer _mp;
        public Media media;
        public bool FullScreen = false;
        public bool Playing = false;
        public Size VideoSize;
        public Size FormSize;
        public Point VideoLocation;
        public Timer _timer;
        private bool _isDragging = false;
        private Timer _hideTimer;
        private Point _lastMousePos;
        private Form Form_Info;
        private Action afficherPrincipale;
        private Action afficherInfos;
        private string cheminFilm;

        // ── Intro ──────────────────────────────────────────
        private string _introPath = @"D:\film\intro.mp4.mp4";
        private bool _introTerminee = false;
        // ───────────────────────────────────────────────────

        public Lecteur(Action afficherPrincipale, Action afficherInfos, string url)
        {
            InitializeComponent();
            Core.Initialize();
            cheminFilm = url;

            KeyPreview = true;
            KeyDown += new KeyEventHandler(ShortcutEvent);

            VideoSize = videoView1.Size;
            FormSize = this.Size;

            _libVLC = new LibVLC();
            _mp = new MediaPlayer(_libVLC);
            _mp.EndReached += OnMediaEndReached; // ← écouter la fin

            videoView1.MediaPlayer = _mp;
            videoView1.Dock = DockStyle.Fill;

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.Value = 50;
            trackBar2.Minimum = 0;
            trackBar2.Maximum = 100;

            _mp.Volume = trackBar1.Value;
            Button_pause.Width = 46;
            Button_pause.Height = 46;
            Button_pause.BringToFront();

            trackBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBar2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            trackBar2.BringToFront();
            trackBar2.Width = videoView1.Width - trackBar1.Width;
            trackBar1.BringToFront();
            CenterLabelUnderTrackBar();
            labelTime.BringToFront();

            _timer = new Timer();
            _timer.Interval = 500;
            _timer.Tick += Timer_Tick;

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

            this.afficherPrincipale = afficherPrincipale;
            this.afficherInfos = afficherInfos;

            // ── Lancer l'intro en premier ──
            LancerMedia(_introPath);

            // Masquer les contrôles pendant l'intro
            trackBar2.Enabled = false;
            Button_pause.Enabled = false;
        }

        // ── Lecture d'un média ─────────────────────────────
        private void LancerMedia(string chemin)
        {
            media = new Media(_libVLC, chemin);
            _mp.Media = media;
            _mp.Play();
        }

        // ── Fin d'un média → enchaîner sur le film ─────────
        private void OnMediaEndReached(object? sender, EventArgs e)
        {
            if (_introTerminee) return; // film terminé, rien à faire
            _introTerminee = true;

            // VLC appelle cet event depuis son propre thread → BeginInvoke obligatoire
            this.BeginInvoke(() =>
            {
                LancerMedia(cheminFilm);
                Timer timer = new Timer { Interval = 2000 };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    FillSubtitlesMenu(sousTitresToolStripMenuItem);
                    FillAudioMenu(pisteAudioToolStripMenuItem);
                };
                timer.Start();
                string titreEtExtension = media.Meta(MetadataType.Title);
                string titreSansExtension = titreEtExtension.Split('.')[0];
                if (File.Exists("C:\\Users\\sdevilliers\\Videos\\" + titreSansExtension + ".txt"))
                {
                    StreamReader sr = new StreamReader("C:\\Users\\sdevilliers\\Videos\\" + titreSansExtension +".txt");
                    string positionStr = sr.ReadLine();
                    if (long.TryParse(positionStr, out long position))
                    {
                        _mp.Time = position;
                    }
                    sr.Close();
                }
                Playing = true;
                Button_pause.BackgroundImage = Fenetre_Video.Properties.Resources.pause;
                Button_pause.Enabled = true;
                trackBar2.Enabled = true;
                _timer.Start();
            });
        }
        // ───────────────────────────────────────────────────

        private void FillSubtitlesMenu(ToolStripMenuItem subtitlesMenu)
        {
            subtitlesMenu.DropDownItems.Clear();
            media.AddOption(":freetype-rel-fontsize=10");

            var tracks = _mp.SpuDescription;
            foreach (var track in tracks)
            {
                var item = new ToolStripMenuItem(track.Name)
                {
                    Tag = track.Id
                };
                item.Click += ChangeSubtitle;
                subtitlesMenu.DropDownItems.Add(item);
            }

        }
        private void FillAudioMenu(ToolStripMenuItem AudioMenu)
        {
            AudioMenu.DropDownItems.Clear();

            var tracks = _mp.AudioTrackDescription;
            Debug.WriteLine(tracks);
            foreach (var track in tracks)
            {
                var item = new ToolStripMenuItem(track.Name)
                {
                    Tag = track.Id
                };
                item.Click += ChangeAudio;
                AudioMenu.DropDownItems.Add(item);
            }
        }
        private void HideTimer_Tick(object? sender, EventArgs e)
        {
            trackBar1.Visible = false;
            menuStrip1.Visible = false;
            trackBar2.Visible = false;
            labelTime.Visible = false;
            Button_pause.Visible = false;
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
            if (t.Hours > 0)
                return $"{t.Hours:D2}:{t.Minutes:D2}:{t.Seconds:D2}";
            else
                return $"{t.Minutes:D2}:{t.Seconds:D2}";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string titreEtExtension = media.Meta(MetadataType.Title);
            string titreSansExtension = titreEtExtension.Split('.')[0];
            StreamWriter sw = new StreamWriter("C:\\Users\\sdevilliers\\Videos\\" + titreSansExtension + ".txt");
            sw.WriteLine(_mp.Time.ToString());
            sw.Close();
            this.Close();
            _mp.Stop();
        }

        public void ShortcutEvent(object sender, KeyEventArgs e)
        {
            // Bloquer les raccourcis pendant l'intro (sauf Echap pour le plein écran)
            if (!_introTerminee && e.KeyCode != Keys.Escape)
            {
                e.Handled = true;
                return;
            }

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
                        _mp.Pause();
                    else
                        _mp.Play();
                }
                if (e.KeyCode == Keys.J) _mp.Position -= 0.01f;
                if (e.KeyCode == Keys.L) _mp.Position += 0.01f;
            }
        }

        private void ChangeSubtitle(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.Tag is int trackId)
            {
                bool test = _mp.SetSpu(trackId);
                Debug.WriteLine(test);
            }
        }

        private void ChangeAudio(object? sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.Tag is int trackId)
            {
                bool test = _mp.SetAudioTrack(trackId);
                Debug.WriteLine(test);
            }
        }

        private void fullscreenToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!FullScreen)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                videoView1.Dock = DockStyle.Fill;
                FullScreen = true;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = FormSize;
                videoView1.Size = VideoSize;
                videoView1.Location = VideoLocation;
                FullScreen = false;
            }
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_mp == null) return;
            if (_mp.IsPlaying)
            {
                _mp.Pause();
                Playing = false;
                Button_pause.BackgroundImage = Fenetre_Video.Properties.Resources.play2;
            }
            else
            {
                _mp.Play();
                Playing = true;
                Button_pause.BackgroundImage = Fenetre_Video.Properties.Resources.pause;
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _mp.Volume = trackBar1.Value;
        }

        private void trackBar2_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
            if (_mp.Length > 0)
                _mp.Position = (float)trackBar2.Value / trackBar2.Maximum;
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
            labelTime.Left = trackBar2.Left + (trackBar2.Width - labelTime.Width) / 2;
            labelTime.Top = trackBar2.Bottom - 15;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            trackBar2.Width = videoView1.Width - trackBar1.Width;
            CenterLabelUnderTrackBar();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            menuStrip1.Visible = true;
            trackBar1.Visible = true;
            trackBar2.Visible = true;
            labelTime.Visible = true;
            Button_pause.Visible = true;
            _hideTimer.Stop();
            _hideTimer.Start();
        }

        private void Lecteur_FormClosing(object sender, FormClosingEventArgs e)
        {
            string titreEtExtension = media.Meta(MetadataType.Title);
            string titreSansExtension = titreEtExtension.Split('.')[0];
            StreamWriter sw = new StreamWriter("C:\\Users\\sdevilliers\\Videos\\" + titreSansExtension + ".txt");
            sw.WriteLine(_mp.Time.ToString());
            sw.Close();
        }
    }
}