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
            Label_Pub = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Logo_App).BeginInit();
            panelSuggestion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Label_Pub).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Logo_App
            // 
            Logo_App.Image = (Image)resources.GetObject("Logo_App.Image");
            Logo_App.Location = new Point(12, 22);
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
            Bar_Recherche.Location = new Point(424, 52);
            Bar_Recherche.Name = "Bar_Recherche";
            Bar_Recherche.PlaceholderText = "Choisir un Film, une Série,...";
            Bar_Recherche.Size = new Size(400, 27);
            Bar_Recherche.TabIndex = 1;
            // 
            // BTN_Recherche
            // 
            BTN_Recherche.Anchor = AnchorStyles.Top;
            BTN_Recherche.BackColor = Color.Black;
            BTN_Recherche.FlatStyle = FlatStyle.Flat;
            BTN_Recherche.ForeColor = Color.White;
            BTN_Recherche.Location = new Point(899, 49);
            BTN_Recherche.Name = "BTN_Recherche";
            BTN_Recherche.Size = new Size(120, 30);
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
            panelSuggestion.Location = new Point(1072, 22);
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
            Pseudo_Sugestion.Size = new Size(105, 27);
            Pseudo_Sugestion.TabIndex = 3;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(10, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(108, 20);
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
            txtSuggestion.Size = new Size(220, 27);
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
            label1.Location = new Point(1141, 145);
            label1.Name = "label1";
            label1.Size = new Size(131, 20);
            label1.TabIndex = 4;
            label1.Text = "🔥 11,1M visiteurs";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1141, 170);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 5;
            label2.Text = "🌐 +18 Langues";
            // 
            // Label_support
            // 
            Label_support.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label_support.AutoSize = true;
            Label_support.ForeColor = Color.White;
            Label_support.Location = new Point(1141, 195);
            Label_support.Name = "Label_support";
            Label_support.Size = new Size(129, 20);
            Label_support.TabIndex = 6;
            Label_support.Text = "🛠️ Support 24/24";
            // 
            // Liste_Films
            // 
            Liste_Films.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Liste_Films.ColumnHeadersHeight = 29;
            Liste_Films.Location = new Point(27, 159);
            Liste_Films.Name = "Liste_Films";
            Liste_Films.RowHeadersWidth = 51;
            Liste_Films.Size = new Size(1007, 504);
            Liste_Films.TabIndex = 7;
            // 
            // Label_Pub
            // 
            Label_Pub.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Label_Pub.ColumnHeadersHeight = 29;
            Label_Pub.Location = new Point(1049, 222);
            Label_Pub.Name = "Label_Pub";
            Label_Pub.RowHeadersWidth = 51;
            Label_Pub.Size = new Size(273, 441);
            Label_Pub.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(52, 174);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(119, 138);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Fenetre_Principale
            // 
            BackColor = Color.Black;
            ClientSize = new Size(1357, 674);
            Controls.Add(pictureBox1);
            Controls.Add(Logo_App);
            Controls.Add(Bar_Recherche);
            Controls.Add(BTN_Recherche);
            Controls.Add(panelSuggestion);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(Label_support);
            Controls.Add(Liste_Films);
            Controls.Add(Label_Pub);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)Logo_App).EndInit();
            panelSuggestion.ResumeLayout(false);
            panelSuggestion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).EndInit();
            ((System.ComponentModel.ISupportInitialize)Label_Pub).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private DataGridView Label_Pub;
        private PictureBox pictureBox1;
    }
}