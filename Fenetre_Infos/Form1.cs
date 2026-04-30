using WinFormsApp3;
namespace Fenetre_Infos
{
    public partial class Fenetre_Infos : Form
    {
        Form form_principale;
        Lecteur fenetre;
        public Fenetre_Infos(Form principale)
        {
            InitializeComponent();
            form_principale = principale;
        }

        private void lancerLecture_Click(object sender, EventArgs e)
        {
            fenetre = new Lecteur(afficherPrincipale, this.Show);
            fenetre.Show();
            form_principale.Hide();
            this.Hide();
        }

        private void afficherPrincipale()
        {
            form_principale.Show();
        }

        private void btnRetourArriere_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
