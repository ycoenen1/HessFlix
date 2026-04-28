namespace WinFormsApp3
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            videoView1 = new LibVLCSharp.WinForms.VideoView();
            menuStrip1 = new MenuStrip();
            exitToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            fullscreenToolStripMenuItem1 = new ToolStripMenuItem();
            pisteAudioToolStripMenuItem = new ToolStripMenuItem();
            sousTitresToolStripMenuItem = new ToolStripMenuItem();
            pauseToolStripMenuItem = new ToolStripMenuItem();
            trackBar1 = new TrackBar();
            button1 = new Button();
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
            videoView1.Location = new Point(0, 27);
            videoView1.MediaPlayer = null;
            videoView1.Name = "videoView1";
            videoView1.Size = new Size(800, 373);
            videoView1.TabIndex = 0;
            videoView1.Text = "videoView1";
            videoView1.MouseMove += Form1_MouseMove;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { exitToolStripMenuItem, openToolStripMenuItem, fullscreenToolStripMenuItem1, pisteAudioToolStripMenuItem, sousTitresToolStripMenuItem, pauseToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(37, 20);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(48, 20);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // fullscreenToolStripMenuItem1
            // 
            fullscreenToolStripMenuItem1.Name = "fullscreenToolStripMenuItem1";
            fullscreenToolStripMenuItem1.Size = new Size(72, 20);
            fullscreenToolStripMenuItem1.Text = "Fullscreen";
            fullscreenToolStripMenuItem1.Click += fullscreenToolStripMenuItem1_Click;
            // 
            // pisteAudioToolStripMenuItem
            // 
            pisteAudioToolStripMenuItem.Name = "pisteAudioToolStripMenuItem";
            pisteAudioToolStripMenuItem.Size = new Size(79, 20);
            pisteAudioToolStripMenuItem.Text = "Piste Audio";
            pisteAudioToolStripMenuItem.Click += pisteAudioToolStripMenuItem_Click;
            // 
            // sousTitresToolStripMenuItem
            // 
            sousTitresToolStripMenuItem.Name = "sousTitresToolStripMenuItem";
            sousTitresToolStripMenuItem.Size = new Size(64, 20);
            sousTitresToolStripMenuItem.Text = "Subtitles";
            sousTitresToolStripMenuItem.Click += sousTitresToolStripMenuItem_Click;
            // 
            // pauseToolStripMenuItem
            // 
            pauseToolStripMenuItem.Name = "pauseToolStripMenuItem";
            pauseToolStripMenuItem.Size = new Size(50, 20);
            pauseToolStripMenuItem.Text = "Pause";
            pauseToolStripMenuItem.Click += pauseToolStripMenuItem_Click;
            // 
            // trackBar1
            // 
            trackBar1.BackColor = SystemColors.Control;
            trackBar1.Location = new Point(683, 406);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(117, 45);
            trackBar1.TabIndex = 2;
            trackBar1.Scroll += trackBar1_Scroll;
            trackBar1.MouseMove += trackBar2_MouseDown;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(371, 207);
            button1.Name = "button1";
            button1.Size = new Size(47, 46);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = true;
            button1.Click += pauseToolStripMenuItem_Click;
            button1.MouseMove += Form1_MouseMove;
            // 
            // trackBar2
            // 
            trackBar2.Location = new Point(0, 406);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(690, 45);
            trackBar2.TabIndex = 4;
            trackBar2.Scroll += trackBar2_Scroll;
            trackBar2.MouseDown += trackBar2_MouseDown;
            trackBar2.MouseMove += Form1_MouseMove;
            trackBar2.MouseUp += trackBar2_MouseUp;
            // 
            // labelTime
            // 
            labelTime.Anchor = AnchorStyles.None;
            labelTime.AutoSize = true;
            labelTime.Location = new Point(351, 424);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(0, 15);
            labelTime.TabIndex = 5;
            // 
            trackBar2.Location = new Point(0, 406);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(690, 45);
            trackBar2.TabIndex = 4;
            trackBar2.Scroll += trackBar2_Scroll;
            trackBar2.MouseDown += trackBar2_MouseDown;
            trackBar2.MouseMove += Form1_MouseMove;
            trackBar2.MouseUp += trackBar2_MouseUp;
            // 
            // labelTime
            // 
            labelTime.Anchor = AnchorStyles.None;
            labelTime.AutoSize = true;
            labelTime.Location = new Point(351, 424);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(0, 15);
            labelTime.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelTime);
            Controls.Add(trackBar2);
            Controls.Add(button1);
            Controls.Add(trackBar1);
            Controls.Add(videoView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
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
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem fullscreenToolStripMenuItem1;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem pisteAudioToolStripMenuItem;
        private ToolStripMenuItem sousTitresToolStripMenuItem;
        private ToolStripMenuItem pauseToolStripMenuItem;
        private TrackBar trackBar1;
        private Button button1;
        private TrackBar trackBar2;
        private Label labelTime;
    }
}
