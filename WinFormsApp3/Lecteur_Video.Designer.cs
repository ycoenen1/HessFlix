namespace WinFormsApp3
{
    partial class Lecteur
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Lecteur));
            videoView1 = new LibVLCSharp.WinForms.VideoView();
            menuStrip1 = new MenuStrip();
            exitToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            fullscreenToolStripMenuItem1 = new ToolStripMenuItem();
            pisteAudioToolStripMenuItem = new ToolStripMenuItem();
            sousTitresToolStripMenuItem = new ToolStripMenuItem();
            trackBar1 = new TrackBar();
            Button_pause = new Button();
            trackBar2 = new TrackBar();
            labelTime = new Label();
            ((System.ComponentModel.ISupportInitialize)videoView1).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // videoView1
            // 
            videoView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            videoView1.BackColor = Color.Black;
            videoView1.Location = new Point(0, 36);
            videoView1.Margin = new Padding(3, 4, 3, 4);
            videoView1.MediaPlayer = null;
            videoView1.Name = "videoView1";
            videoView1.Size = new Size(914, 445);
            videoView1.TabIndex = 0;
            videoView1.Text = "videoView1";
            videoView1.MouseMove += Form1_MouseMove;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Transparent;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem, openToolStripMenuItem, fullscreenToolStripMenuItem1, pisteAudioToolStripMenuItem, sousTitresToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(914, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.BackColor = Color.DarkRed;
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(67, 24);
            exitToolStripMenuItem.Text = "Retour";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.BackColor = Color.DarkRed;
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(59, 24);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // fullscreenToolStripMenuItem1
            // 
            fullscreenToolStripMenuItem1.BackColor = Color.DarkRed;
            fullscreenToolStripMenuItem1.Name = "fullscreenToolStripMenuItem1";
            fullscreenToolStripMenuItem1.Size = new Size(88, 24);
            fullscreenToolStripMenuItem1.Text = "Fullscreen";
            fullscreenToolStripMenuItem1.Click += fullscreenToolStripMenuItem1_Click;
            // 
            // pisteAudioToolStripMenuItem
            // 
            pisteAudioToolStripMenuItem.BackColor = Color.DarkRed;
            pisteAudioToolStripMenuItem.Name = "pisteAudioToolStripMenuItem";
            pisteAudioToolStripMenuItem.Size = new Size(98, 24);
            pisteAudioToolStripMenuItem.Text = "Piste Audio";
            // 
            // sousTitresToolStripMenuItem
            // 
            sousTitresToolStripMenuItem.BackColor = Color.DarkRed;
            sousTitresToolStripMenuItem.Name = "sousTitresToolStripMenuItem";
            sousTitresToolStripMenuItem.Size = new Size(80, 24);
            sousTitresToolStripMenuItem.Text = "Subtitles";
            // 
            // trackBar1
            // 
            trackBar1.BackColor = Color.DarkRed;
            trackBar1.Location = new Point(863, 445);
            trackBar1.Margin = new Padding(3, 4, 3, 4);
            trackBar1.Name = "trackBar1";
            trackBar1.Orientation = Orientation.Vertical;
            trackBar1.Size = new Size(56, 156);
            trackBar1.TabIndex = 2;
            trackBar1.TickStyle = TickStyle.Both;
            trackBar1.Scroll += trackBar1_Scroll;
            trackBar1.MouseMove += trackBar2_MouseDown;
            // 
            // Button_pause
            // 
            Button_pause.Anchor = AnchorStyles.None;
            Button_pause.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Button_pause.BackColor = Color.Transparent;
            Button_pause.BackgroundImage = (Image)resources.GetObject("Button_pause.BackgroundImage");
            Button_pause.BackgroundImageLayout = ImageLayout.Zoom;
            Button_pause.ForeColor = Color.Transparent;
            Button_pause.Location = new Point(424, 276);
            Button_pause.Margin = new Padding(3, 4, 3, 4);
            Button_pause.Name = "Button_pause";
            Button_pause.Size = new Size(54, 61);
            Button_pause.TabIndex = 3;
            Button_pause.UseVisualStyleBackColor = false;
            Button_pause.Click += pauseToolStripMenuItem_Click;
            Button_pause.MouseMove += Form1_MouseMove;
            // 
            // trackBar2
            // 
            trackBar2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            trackBar2.BackColor = Color.DarkRed;
            trackBar2.Location = new Point(0, 541);
            trackBar2.Margin = new Padding(3, 4, 3, 4);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(863, 56);
            trackBar2.TabIndex = 4;
            trackBar2.TickStyle = TickStyle.Both;
            trackBar2.Scroll += trackBar2_Scroll;
            trackBar2.MouseDown += trackBar2_MouseDown;
            trackBar2.MouseMove += Form1_MouseMove;
            trackBar2.MouseUp += trackBar2_MouseUp;
            // 
            // labelTime
            // 
            labelTime.Anchor = AnchorStyles.None;
            labelTime.AutoSize = true;
            labelTime.BackColor = Color.DarkRed;
            labelTime.ForeColor = SystemColors.ControlLightLight;
            labelTime.Location = new Point(401, 565);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(0, 20);
            labelTime.TabIndex = 5;
            // 
            // Lecteur
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(914, 600);
            Controls.Add(labelTime);
            Controls.Add(trackBar2);
            Controls.Add(Button_pause);
            Controls.Add(trackBar1);
            Controls.Add(videoView1);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.ControlLightLight;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Lecteur";
            Text = "Lecteur Vidéo";
            TopMost = true;
            MouseMove += Form1_MouseMove;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)videoView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LibVLCSharp.WinForms.VideoView videoView1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fullscreenToolStripMenuItem1;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem pisteAudioToolStripMenuItem;
        private ToolStripMenuItem sousTitresToolStripMenuItem;
        private TrackBar trackBar1;
        private Button Button_pause;
        private TrackBar trackBar2;
        private Label labelTime;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}
