namespace HessFlix2
{
    partial class Fenetre_Principale
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fenetre_Principale));
            Logo_App = new PictureBox();
            Bar_Recherche = new TextBox();
            BTN_Recherche = new Button();
            panelSuggestion = new Panel();
            lblTitre = new Label();
            txtSuggestion = new TextBox();
            btnEnvoyer = new Button();
            label1 = new Label();
            label2 = new Label();
            Label_support = new Label();
            ((System.ComponentModel.ISupportInitialize)Logo_App).BeginInit();
            panelSuggestion.SuspendLayout();
            SuspendLayout();
            // 
            // Logo_App
            // 
            Logo_App.Image = (Image)resources.GetObject("Logo_App.Image");
            Logo_App.Location = new Point(12, 12);
            Logo_App.Name = "Logo_App";
            Logo_App.Size = new Size(358, 83);
            Logo_App.TabIndex = 3;
            Logo_App.TabStop = false;
            // 
            // Bar_Recherche
            // 
            Bar_Recherche.BackColor = Color.FromArgb(25, 25, 25);
            Bar_Recherche.BorderStyle = BorderStyle.FixedSingle;
            Bar_Recherche.Font = new Font("Segoe UI", 10F);
            Bar_Recherche.ForeColor = Color.White;
            Bar_Recherche.Location = new Point(429, 35);
            Bar_Recherche.Name = "Bar_Recherche";
            Bar_Recherche.PlaceholderText = "Rechercher un film, une série...";
            Bar_Recherche.Size = new Size(400, 25);
            Bar_Recherche.TabIndex = 2;
            // 
            // BTN_Recherche
            // 
            BTN_Recherche.BackColor = Color.Black;
            BTN_Recherche.FlatStyle = FlatStyle.Flat;
            BTN_Recherche.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BTN_Recherche.ForeColor = Color.White;
            BTN_Recherche.Location = new Point(835, 36);
            BTN_Recherche.Name = "BTN_Recherche";
            BTN_Recherche.Size = new Size(108, 24);
            BTN_Recherche.TabIndex = 1;
            BTN_Recherche.Text = "Rechercher";
            BTN_Recherche.UseVisualStyleBackColor = false;
            // 
            // panelSuggestion
            // 
            panelSuggestion.BackColor = Color.FromArgb(20, 20, 20);
            panelSuggestion.Controls.Add(lblTitre);
            panelSuggestion.Controls.Add(txtSuggestion);
            panelSuggestion.Controls.Add(btnEnvoyer);
            panelSuggestion.Location = new Point(1089, 12);
            panelSuggestion.Name = "panelSuggestion";
            panelSuggestion.Size = new Size(250, 120);
            panelSuggestion.TabIndex = 0;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(10, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(81, 15);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "💡 Suggestion";
            // 
            // txtSuggestion
            // 
            txtSuggestion.BackColor = Color.Black;
            txtSuggestion.BorderStyle = BorderStyle.FixedSingle;
            txtSuggestion.ForeColor = Color.White;
            txtSuggestion.Location = new Point(10, 40);
            txtSuggestion.Name = "txtSuggestion";
            txtSuggestion.Size = new Size(220, 23);
            txtSuggestion.TabIndex = 1;
            // 
            // btnEnvoyer
            // 
            btnEnvoyer.BackColor = Color.Red;
            btnEnvoyer.FlatStyle = FlatStyle.Flat;
            btnEnvoyer.ForeColor = Color.White;
            btnEnvoyer.Location = new Point(10, 75);
            btnEnvoyer.Name = "btnEnvoyer";
            btnEnvoyer.Size = new Size(100, 25);
            btnEnvoyer.TabIndex = 2;
            btnEnvoyer.Text = "Envoyer";
            btnEnvoyer.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1190, 156);
            label1.Name = "label1";
            label1.Size = new Size(133, 19);
            label1.TabIndex = 4;
            label1.Text = "🔥 11,1M visiteurs";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1190, 185);
            label2.Name = "label2";
            label2.Size = new Size(149, 19);
            label2.TabIndex = 5;
            label2.Text = "🌐+18 Langue Dispo";
            // 
            // Label_support
            // 
            Label_support.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label_support.AutoSize = true;
            Label_support.BackColor = Color.Transparent;
            Label_support.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Label_support.ForeColor = Color.White;
            Label_support.Location = new Point(1194, 214);
            Label_support.Name = "Label_support";
            Label_support.Size = new Size(129, 19);
            Label_support.TabIndex = 6;
            Label_support.Text = "🛠️ Support 24/24";
            // 
            // Fenetre_Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1351, 746);
            Controls.Add(Label_support);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panelSuggestion);
            Controls.Add(BTN_Recherche);
            Controls.Add(Bar_Recherche);
            Controls.Add(Logo_App);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)Logo_App).EndInit();
            panelSuggestion.ResumeLayout(false);
            panelSuggestion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Logo_App;
        private TextBox Bar_Recherche;
        private Button BTN_Recherche;

        private Panel panelSuggestion;
        private Label lblTitre;
        private TextBox txtSuggestion;
        private Button btnEnvoyer;
        private Label label1;
        private Label label2;
        private Label Label_support;
    }
}