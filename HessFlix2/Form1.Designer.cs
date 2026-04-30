namespace HessFlix2
{
    partial class Fenetre_Principale
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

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
            Pseudo_Sugestion = new TextBox();
            lblTitre = new Label();
            txtSuggestion = new TextBox();
            btnEnvoyer = new Button();
            label1 = new Label();
            label2 = new Label();
            Label_support = new Label();
            Liste_Films = new DataGridView();
            Suggestion_Films_Top_3 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)Logo_App).BeginInit();
            panelSuggestion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Suggestion_Films_Top_3).BeginInit();
            SuspendLayout();
            // 
            // Logo_App
            // 
            Logo_App.Image = (Image)resources.GetObject("Logo_App.Image");
            Logo_App.Location = new Point(12, 12);
            Logo_App.Name = "Logo_App";
            Logo_App.Size = new Size(361, 97);
            Logo_App.SizeMode = PictureBoxSizeMode.AutoSize;
            Logo_App.TabIndex = 0;
            Logo_App.TabStop = false;
            // 
            // Bar_Recherche
            // 
            Bar_Recherche.Anchor = AnchorStyles.Top;
            Bar_Recherche.BackColor = Color.FromArgb(25, 25, 25);
            Bar_Recherche.BorderStyle = BorderStyle.FixedSingle;
            Bar_Recherche.ForeColor = Color.White;
            Bar_Recherche.Location = new Point(419, 38);
            Bar_Recherche.Name = "Bar_Recherche";
            Bar_Recherche.PlaceholderText = "Choisir un Film, une Série,...";
            Bar_Recherche.Size = new Size(400, 23);
            Bar_Recherche.TabIndex = 1;
            // 
            // BTN_Recherche
            // 
            BTN_Recherche.Anchor = AnchorStyles.Top;
            BTN_Recherche.BackColor = Color.Black;
            BTN_Recherche.FlatStyle = FlatStyle.Flat;
            BTN_Recherche.ForeColor = Color.White;
            BTN_Recherche.Location = new Point(892, 35);
            BTN_Recherche.Name = "BTN_Recherche";
            BTN_Recherche.Size = new Size(120, 25);
            BTN_Recherche.TabIndex = 2;
            BTN_Recherche.Text = "Rechercher";
            BTN_Recherche.UseVisualStyleBackColor = false;
            // 
            // panelSuggestion
            // 
            panelSuggestion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelSuggestion.BackColor = Color.FromArgb(20, 20, 20);
            panelSuggestion.Controls.Add(Pseudo_Sugestion);
            panelSuggestion.Controls.Add(lblTitre);
            panelSuggestion.Controls.Add(txtSuggestion);
            panelSuggestion.Controls.Add(btnEnvoyer);
            panelSuggestion.Location = new Point(1080, 12);
            panelSuggestion.Name = "panelSuggestion";
            panelSuggestion.Size = new Size(250, 120);
            panelSuggestion.TabIndex = 3;
            // 
            // Pseudo_Sugestion
            // 
            Pseudo_Sugestion.BackColor = Color.Black;
            Pseudo_Sugestion.BorderStyle = BorderStyle.FixedSingle;
            Pseudo_Sugestion.ForeColor = Color.White;
            Pseudo_Sugestion.Location = new Point(10, 72);
            Pseudo_Sugestion.Name = "Pseudo_Sugestion";
            Pseudo_Sugestion.PlaceholderText = "Pseudo";
            Pseudo_Sugestion.Size = new Size(105, 23);
            Pseudo_Sugestion.TabIndex = 3;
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
            txtSuggestion.PlaceholderText = "Films / Serie / Vidéo";
            txtSuggestion.Size = new Size(220, 23);
            txtSuggestion.TabIndex = 1;
            // 
            // btnEnvoyer
            // 
            btnEnvoyer.BackColor = Color.Red;
            btnEnvoyer.FlatStyle = FlatStyle.Flat;
            btnEnvoyer.ForeColor = Color.White;
            btnEnvoyer.Location = new Point(130, 72);
            btnEnvoyer.Name = "btnEnvoyer";
            btnEnvoyer.Size = new Size(100, 25);
            btnEnvoyer.TabIndex = 2;
            btnEnvoyer.Text = "Envoyer";
            btnEnvoyer.UseVisualStyleBackColor = false;
            btnEnvoyer.Click += btnEnvoyer_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(1150, 140);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 4;
            label1.Text = "🔥 11,1M visiteurs";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1150, 165);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 5;
            label2.Text = "🌐 +18 Langues";
            // 
            // Label_support
            // 
            Label_support.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label_support.AutoSize = true;
            Label_support.ForeColor = Color.White;
            Label_support.Location = new Point(1150, 190);
            Label_support.Name = "Label_support";
            Label_support.Size = new Size(96, 15);
            Label_support.TabIndex = 6;
            Label_support.Text = "🛠️ Support 24/24";
            // 
            // Liste_Films
            // 
            Liste_Films.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Liste_Films.Location = new Point(12, 120);
            Liste_Films.Name = "Liste_Films";
            Liste_Films.Size = new Size(1000, 580);
            Liste_Films.TabIndex = 7;
            // 
            // Suggestion_Films_Top_3
            // 
            Suggestion_Films_Top_3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Suggestion_Films_Top_3.Location = new Point(1080, 220);
            Suggestion_Films_Top_3.Name = "Suggestion_Films_Top_3";
            Suggestion_Films_Top_3.Size = new Size(250, 480);
            Suggestion_Films_Top_3.TabIndex = 8;
            // 
            // Fenetre_Principale
            // 
            BackColor = Color.Black;
            ClientSize = new Size(1350, 750);
            Controls.Add(Logo_App);
            Controls.Add(Bar_Recherche);
            Controls.Add(BTN_Recherche);
            Controls.Add(panelSuggestion);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(Label_support);
            Controls.Add(Liste_Films);
            Controls.Add(Suggestion_Films_Top_3);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)Logo_App).EndInit();
            panelSuggestion.ResumeLayout(false);
            panelSuggestion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).EndInit();
            ((System.ComponentModel.ISupportInitialize)Suggestion_Films_Top_3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // ================= VARIABLES =================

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

        private DataGridView Liste_Films;
        private DataGridView Suggestion_Films_Top_3;
        private TextBox Pseudo_Sugestion;
    }
}