using LibVLCSharp.Shared;
using System.Text.Json;

using WinFormsApp3;



namespace Fenetre_Infos
{
    public partial class Fenetre_Infos : Form
    {

        Form form_principale;
        Lecteur fenetre;
        private object value;

        public Fenetre_Infos(Form principale, string? titreFilm)
        {

            InitializeComponent();
            form_principale = principale;

    



            FilmInfos lesFilms = JsonSerializer.Deserialize<FilmInfos>(File.ReadAllText("C:\\Temp\\Films.json"));

       

            labelNom.Text = lesFilms.films[0].titre;
            labelAuteur.Text = lesFilms.films[0].realisateur;
            labelDate.Text = lesFilms.films[0].date_de_sortie;
            textBoxResume.Text = lesFilms.films[0].resume;
            textBox1.Text = string.Join(", ", lesFilms.films[0].acteurs);


            pictureBox1.Load(lesFilms.films[0].image);



        }

        public Fenetre_Infos(object value)
        {
            this.value = value;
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
