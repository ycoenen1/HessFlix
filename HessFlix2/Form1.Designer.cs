namespace HessFlix2
{
    partial class Fenetre_Principale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fenetre_Principale));
            Bar_Recherche = new TextBox();
            BTN_Recherche = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Bar_Recherche
            // 
            Bar_Recherche.BackColor = Color.FromArgb(25, 25, 25);
            Bar_Recherche.BorderStyle = BorderStyle.FixedSingle;
            Bar_Recherche.Font = new Font("Segoe UI", 10F);
            Bar_Recherche.ForeColor = Color.White;
            Bar_Recherche.Location = new Point(441, 40);
            Bar_Recherche.Name = "Bar_Recherche";
            Bar_Recherche.PlaceholderText = "Rechercher un film, une série...";
            Bar_Recherche.Size = new Size(400, 25);
            Bar_Recherche.TabIndex = 0;
            Bar_Recherche.TextChanged += Bar_Recherche_TextChanged;
            // 
            // BTN_Recherche
            // 
            BTN_Recherche.BackColor = Color.Black;
            BTN_Recherche.FlatAppearance.BorderSize = 0;
            BTN_Recherche.FlatStyle = FlatStyle.Flat;
            BTN_Recherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BTN_Recherche.ForeColor = Color.White;
            BTN_Recherche.Location = new Point(847, 40);
            BTN_Recherche.Name = "BTN_Recherche";
            BTN_Recherche.Size = new Size(108, 24);
            BTN_Recherche.TabIndex = 1;
            BTN_Recherche.Text = "Rechercher";
            BTN_Recherche.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(358, 83);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1134, 39);
            label1.Name = "label1";
            label1.Size = new Size(133, 19);
            label1.TabIndex = 2;
            label1.Text = "🔥 11,1M visiteurs";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.White;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(31, 309);
            label2.Name = "label2";
            label2.Size = new Size(120, 25);
            label2.TabIndex = 3;
            label2.Text = "Nom du film";
            // 
            // Fenetre_Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1300, 750);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(BTN_Recherche);
            Controls.Add(Bar_Recherche);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Bar_Recherche;
        private Button BTN_Recherche;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
    }
}
