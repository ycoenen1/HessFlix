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
            SuspendLayout();
            // 
            // lancerLecture
            // 
            lancerLecture.Location = new Point(516, 244);
            lancerLecture.Name = "lancerLecture";
            lancerLecture.Size = new Size(75, 23);
            lancerLecture.TabIndex = 0;
            lancerLecture.Text = "Lancer";
            lancerLecture.UseVisualStyleBackColor = true;
            // 
            // btnRetourArriere
            // 
            btnRetourArriere.BackgroundImage = (Image)resources.GetObject("btnRetourArriere.BackgroundImage");
            btnRetourArriere.Location = new Point(12, 12);
            btnRetourArriere.Name = "btnRetourArriere";
            btnRetourArriere.Size = new Size(53, 37);
            btnRetourArriere.TabIndex = 1;
            btnRetourArriere.UseVisualStyleBackColor = true;
            // 
            // Fenetre_Infos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1259, 658);
            Controls.Add(btnRetourArriere);
            Controls.Add(lancerLecture);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Fenetre_Infos";
            Text = "HessFlix";
            ResumeLayout(false);
        }

        #endregion

        private Button lancerLecture;
        private Button btnRetourArriere;
    }
}
