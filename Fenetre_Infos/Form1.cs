namespace Fenetre_Infos
{
    using Fenetre_Video;
    using WinFormsApp3;

    public partial class Fenetre_Infos : Form
    {
        public Fenetre_Infos()
        {
            InitializeComponent();
        }

        private void lancerLecture_Click(object sender, EventArgs e)
        {
            Lecteur fenetre = new Lecteur();
            fenetre.Show();
            this.Hide();
        }
    }
}
