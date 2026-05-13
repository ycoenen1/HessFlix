namespace Fenetre_Infos
{
    partial class Fenetre_Infos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fenetre_Infos));
            lancerLecture = new Button();
            btnRetourArriere = new Button();
            pictureBox1 = new PictureBox();
            labelNom = new Label();
            labelDate = new Label();
            labelAuteur = new Label();
            textBoxResume = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBoxGenres = new TextBox();
            label = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lancerLecture
            // 
            lancerLecture.BackColor = Color.Red;
            lancerLecture.ForeColor = Color.White;
            lancerLecture.Location = new Point(933, 85);
            lancerLecture.Name = "lancerLecture";
            lancerLecture.Size = new Size(151, 36);
            lancerLecture.TabIndex = 0;
            lancerLecture.Text = "Lancer le film";
            lancerLecture.UseVisualStyleBackColor = false;
            lancerLecture.Click += lancerLecture_Click;
            // 
            // btnRetourArriere
            // 
            btnRetourArriere.AutoSize = true;
            btnRetourArriere.BackColor = Color.Black;
            btnRetourArriere.BackgroundImageLayout = ImageLayout.Zoom;
            btnRetourArriere.CausesValidation = false;
            btnRetourArriere.ForeColor = Color.White;
            btnRetourArriere.ImageAlign = ContentAlignment.TopLeft;
            btnRetourArriere.Location = new Point(12, 12);
            btnRetourArriere.Name = "btnRetourArriere";
            btnRetourArriere.Size = new Size(49, 35);
            btnRetourArriere.TabIndex = 1;
            btnRetourArriere.Text = "retour";
            btnRetourArriere.UseVisualStyleBackColor = false;
            btnRetourArriere.Click += btnRetourArriere_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(8, 53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(254, 390);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // labelNom
            // 
            labelNom.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNom.ForeColor = Color.White;
            labelNom.Location = new Point(294, 53);
            labelNom.Name = "labelNom";
            labelNom.Size = new Size(232, 36);
            labelNom.TabIndex = 3;
            labelNom.Text = "nom du film";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.ForeColor = Color.White;
            labelDate.Location = new Point(294, 106);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(54, 15);
            labelDate.TabIndex = 4;
            labelDate.Text = "date film";
            // 
            // labelAuteur
            // 
            labelAuteur.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAuteur.ForeColor = Color.White;
            labelAuteur.Location = new Point(294, 85);
            labelAuteur.Name = "labelAuteur";
            labelAuteur.Size = new Size(232, 17);
            labelAuteur.TabIndex = 5;
            labelAuteur.Text = "real du film";
            // 
            // textBoxResume
            // 
            textBoxResume.BackColor = Color.Black;
            textBoxResume.ForeColor = Color.White;
            textBoxResume.Location = new Point(294, 234);
            textBoxResume.Multiline = true;
            textBoxResume.Name = "textBoxResume";
            textBoxResume.ReadOnly = true;
            textBoxResume.Size = new Size(585, 271);
            textBoxResume.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Black;
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(294, 151);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(301, 48);
            textBox1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(294, 133);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 8;
            label1.Text = "Acteurs";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(294, 216);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 9;
            label2.Text = "Resumé";
            // 
            // textBoxGenres
            // 
            textBoxGenres.BackColor = Color.Black;
            textBoxGenres.ForeColor = Color.White;
            textBoxGenres.Location = new Point(294, 527);
            textBoxGenres.Name = "textBoxGenres";
            textBoxGenres.Size = new Size(100, 23);
            textBoxGenres.TabIndex = 10;
            // 
            // label
            // 
            label.AutoSize = true;
            label.ForeColor = Color.White;
            label.Location = new Point(294, 509);
            label.Name = "label";
            label.Size = new Size(43, 15);
            label.TabIndex = 11;
            label.Text = "Genres";
            // 
            // Fenetre_Infos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1259, 658);
            Controls.Add(label);
            Controls.Add(textBoxGenres);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(textBoxResume);
            Controls.Add(labelAuteur);
            Controls.Add(labelDate);
            Controls.Add(labelNom);
            Controls.Add(btnRetourArriere);
            Controls.Add(lancerLecture);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Infos";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button lancerLecture;
        private Button btnRetourArriere;
        private PictureBox pictureBox1;
        private Label labelNom;
        private Label labelDate;
        private Label labelAuteur;
        private TextBox textBoxResume;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private TextBox textBoxGenres;
        private Label label;
    }
}
