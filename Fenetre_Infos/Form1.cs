using LibVLCSharp.Shared;
using WinFormsApp3;


namespace Fenetre_Infos
{
    public partial class Fenetre_Infos : Form
    {

        Form form_principale;
        Lecteur fenetre;
      


        public Fenetre_Infos(Form principale)
        {
            Core.Initialize();
            InitializeComponent();
            form_principale = principale;
        
            var media = new Media(new LibVLC(), "C:\\Temp\\video.webm");
            media.Parse(MediaParseOptions.ParseLocal);
            textBoxResume.Text = media.Meta(MetadataType.Description);
            labelNom.Text = media.Meta(MetadataType.Title); 
            labelDate.Text = media.Meta(MetadataType.Date);
            labelAuteur.Text = media.Meta(MetadataType.Artist);
            textBox1.Text = media.Meta(MetadataType.Actors);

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
