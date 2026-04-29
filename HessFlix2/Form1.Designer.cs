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
            Logo_App = new PictureBox();
            Bar_Recherche = new TextBox();
            BTN_Recherche = new Button();
            ((System.ComponentModel.ISupportInitialize)Logo_App).BeginInit();
            SuspendLayout();
            // 
            // Logo_App
            // 
            Logo_App.Image = (Image)resources.GetObject("Logo_App.Image");
            Logo_App.Location = new Point(12, 12);
            Logo_App.Name = "Logo_App";
            Logo_App.Size = new Size(358, 83);
            Logo_App.TabIndex = 0;
            Logo_App.TabStop = false;
            // 
            // Bar_Recherche
            // 
            Bar_Recherche.BackColor = Color.FromArgb(25, 25, 25);
            Bar_Recherche.BorderStyle = BorderStyle.FixedSingle;
            Bar_Recherche.Font = new Font("Segoe UI", 10F);
            Bar_Recherche.ForeColor = Color.White;
            Bar_Recherche.Location = new Point(376, 37);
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
            BTN_Recherche.Location = new Point(799, 36);
            BTN_Recherche.Name = "BTN_Recherche";
            BTN_Recherche.Size = new Size(108, 24);
            BTN_Recherche.TabIndex = 1;
            BTN_Recherche.Text = "Rechercher";
            BTN_Recherche.UseVisualStyleBackColor = false;
            BTN_Recherche.Click += BTN_Recherche_Click;
            // 
            // Fenetre_Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1351, 746);
            Controls.Add(BTN_Recherche);
            Controls.Add(Bar_Recherche);
            Controls.Add(Logo_App);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)Logo_App).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Logo_App;
        private TextBox Bar_Recherche;
        private Button BTN_Recherche;
    }
}
