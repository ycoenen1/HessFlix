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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            Bar_Recherche = new TextBox();
            BTN_Recherche = new Button();
            Logo_App = new PictureBox();
            Liste_Films = new DataGridView();
            label1 = new Label();
            panelSuggestion = new Panel();
            ((System.ComponentModel.ISupportInitialize)Logo_App).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).BeginInit();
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
            BTN_Recherche.Click += BTN_Recherche_Click;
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
            // Liste_Films
            // 
            Liste_Films.BackgroundColor = Color.BlanchedAlmond;
            Liste_Films.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            Liste_Films.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            Liste_Films.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Black;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkRed;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            Liste_Films.DefaultCellStyle = dataGridViewCellStyle2;
            Liste_Films.EnableHeadersVisualStyles = false;
            Liste_Films.GridColor = Color.Gray;
            Liste_Films.Location = new Point(100, 300);
            Liste_Films.Name = "Liste_Films";
            Liste_Films.RowHeadersVisible = false;
            Liste_Films.Size = new Size(1112, 435);
            Liste_Films.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 113);
            label1.Name = "label1";
            label1.Size = new Size(133, 19);
            label1.TabIndex = 4;
            label1.Text = "🔥 11,1M visiteurs";
            // 
            // panelSuggestion
            // 
            panelSuggestion.BackColor = Color.FromArgb(20, 20, 20);
            panelSuggestion.BorderStyle = BorderStyle.FixedSingle;
            panelSuggestion.Location = new Point(1036, 12);
            panelSuggestion.Name = "panelSuggestion";
            panelSuggestion.Size = new Size(300, 150);
            panelSuggestion.TabIndex = 0;
            // 
            // Fenetre_Principale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1361, 786);
            Controls.Add(panelSuggestion);
            Controls.Add(label1);
            Controls.Add(Liste_Films);
            Controls.Add(Logo_App);
            Controls.Add(BTN_Recherche);
            Controls.Add(Bar_Recherche);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Principale";
            Text = "HessFlix";
            ((System.ComponentModel.ISupportInitialize)Logo_App).EndInit();
            ((System.ComponentModel.ISupportInitialize)Liste_Films).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Bar_Recherche;
        private Button BTN_Recherche;
        private PictureBox Logo_App;
        private DataGridView Liste_Films;
        private Label label1;
        private Panel panelSuggestion;
    }
}
